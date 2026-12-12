using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using ExternalAntiFraud.Api.Models;

namespace ExternalAntiFraud.Api.Services;

/// <summary>Background worker: simulates processing delay, stores result and fires the webhook.</summary>
public class RiskProcessor(
    RiskStore store,
    DecisionEngine engine,
    IHttpClientFactory httpFactory,
    IConfiguration config,
    ILogger<RiskProcessor> logger) : BackgroundService
{
    private readonly Channel<string> _queue = Channel.CreateUnbounded<string>();

    public void Enqueue(string nrProtocolo) => _queue.Writer.TryWrite(nrProtocolo);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var protocolo in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            // Process each item independently so one delay does not block the queue.
            _ = Task.Run(() => ProcessAsync(protocolo, stoppingToken), stoppingToken);
        }
    }

    private async Task ProcessAsync(string protocolo, CancellationToken ct)
    {
        var record = store.Get(protocolo);
        if (record is null) return;

        try
        {
            record.CdSituacao = Situacao.Processando;
            await Task.Delay(Random.Shared.Next(2000, 8001), ct);

            var result = engine.BuildResult(record);
            record.Result = result;
            record.CdSituacao = Situacao.Concluida;

            if (record.Scenario == Scenario.WebhookDrop) return; // never fires the webhook

            await SendWebhookAsync(record, result, ct);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            record.CdSituacao = Situacao.ErroInterno;
            logger.LogError(ex, "Processing failed for {Protocolo}", protocolo);
        }
    }

    private async Task SendWebhookAsync(RiskRecord record, RiskResult result, CancellationToken ct)
    {
        var body = JsonSerializer.Serialize(result);
        var secret = config["WebhookSecret"] ?? "external-antifraud-secret";
        var signature = Convert.ToHexString(
            HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body))).ToLowerInvariant();

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, record.Request.UrlRetornoHook)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
            request.Headers.Add("X-ExternalAntiFraud-Signature", signature);

            var client = httpFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(10);
            var response = await client.SendAsync(request, ct);
            logger.LogInformation("Webhook for {Protocolo} -> {Status}", record.NrProtocolo, (int)response.StatusCode);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Webhook delivery failed for {Protocolo}", record.NrProtocolo);
        }
    }
}
