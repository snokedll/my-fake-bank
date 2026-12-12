using ExternalAntiFraud.Api.Models;
using ExternalAntiFraud.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExternalAntiFraud.Api.Controllers;

[ApiController]
[Route("v1/risk-eval")]
public class RiskEvalController(RiskStore store, DecisionEngine engine, RiskProcessor processor) : ControllerBase
{
    private static readonly TimeSpan HangTime = TimeSpan.FromSeconds(35);

    [HttpPost("submit")]
    public async Task<IActionResult> Submit([FromBody] SubmitRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.CdDocFed) || string.IsNullOrWhiteSpace(request.UrlRetornoHook))
            return BadRequest(new { cd_erro = 400, ds_erro = "cd_doc_fed e url_retorno_hook sao obrigatorios" });

        var scenario = engine.ResolveScenario(Request.Headers["X-Mock-Scenario"].FirstOrDefault(), request.CdDocFed);

        switch (scenario)
        {
            case Scenario.Error500:
                return StatusCode(500, new { cd_erro = 500, ds_erro = "ERRO INTERNO NO MOTOR DE RISCO" });
            case Scenario.Error502:
                return StatusCode(502, new { cd_erro = 502, ds_erro = "GATEWAY INDISPONIVEL" });
            case Scenario.TimeoutPre:
                // Hangs before saving anything.
                await HangAsync(ct);
                return StatusCode(504, new { cd_erro = 504, ds_erro = "TIMEOUT" });
        }

        var record = store.Add(request, scenario);
        processor.Enqueue(record.NrProtocolo);

        if (scenario == Scenario.TimeoutPostSave)
            await HangAsync(ct); // saved and processing, but the response is delayed

        return Accepted(new SubmitResponse(record.NrProtocolo, Situacao.EmFila));
    }

    [HttpGet("status/{nrProtocolo}")]
    public IActionResult Status(string nrProtocolo)
    {
        var record = store.Get(nrProtocolo);
        if (record is null)
            return NotFound(new { cd_erro = 404, ds_erro = "PROTOCOLO NAO ENCONTRADO" });

        if (record.CdSituacao == Situacao.Concluida && record.Result is not null)
            return Ok(record.Result);

        return Ok(new SubmitResponse(record.NrProtocolo, record.CdSituacao));
    }

    private static async Task HangAsync(CancellationToken ct)
    {
        try { await Task.Delay(HangTime, ct); }
        catch (OperationCanceledException) { }
    }
}
