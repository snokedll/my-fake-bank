using ExternalAntiFraud.Api.Models;

namespace ExternalAntiFraud.Api.Services;

public class DecisionEngine
{
    /// <summary>Priority: X-Mock-Scenario header > last CPF digit > random.</summary>
    public Scenario ResolveScenario(string? header, string? cpf)
    {
        if (!string.IsNullOrWhiteSpace(header) && TryParseHeader(header.Trim(), out var fromHeader))
            return fromHeader;

        var last = cpf?.LastOrDefault(char.IsDigit);
        return last switch
        {
            '1' => Scenario.Approve,
            '2' => Scenario.RejectScore,
            '3' => Scenario.RejectRestricted,
            '5' => Scenario.Error500,
            '6' => Scenario.Error502,
            '7' => Scenario.TimeoutPre,
            '8' => Scenario.TimeoutPostSave,
            '9' => Scenario.WebhookDrop,
            _ => RandomScenario()
        };
    }

    private static bool TryParseHeader(string value, out Scenario scenario)
    {
        switch (value.ToUpperInvariant())
        {
            case "APPROVE": scenario = Scenario.Approve; return true;
            case "REJECT_SCORE": scenario = Scenario.RejectScore; return true;
            case "REJECT_RESTRICTED": scenario = Scenario.RejectRestricted; return true;
            case "ERROR_500": scenario = Scenario.Error500; return true;
            case "ERROR_502": scenario = Scenario.Error502; return true;
            case "TIMEOUT_PRE": scenario = Scenario.TimeoutPre; return true;
            case "TIMEOUT_POST_SAVE": scenario = Scenario.TimeoutPostSave; return true;
            case "WEBHOOK_DROP": scenario = Scenario.WebhookDrop; return true;
            default: scenario = default; return false;
        }
    }

    /// <summary>40% approve, 30% reject, 30% failures (split evenly across 5 failure types).</summary>
    public Scenario RandomScenario()
    {
        var roll = Random.Shared.Next(100);
        if (roll < 40) return Scenario.Approve;
        if (roll < 70) return Random.Shared.Next(2) == 0 ? Scenario.RejectScore : Scenario.RejectRestricted;

        return Random.Shared.Next(5) switch
        {
            0 => Scenario.Error500,
            1 => Scenario.Error502,
            2 => Scenario.TimeoutPre,
            3 => Scenario.TimeoutPostSave,
            _ => Scenario.WebhookDrop
        };
    }

    /// <summary>Builds the final result payload for a record (used by webhook and status).</summary>
    public RiskResult BuildResult(RiskRecord record)
    {
        var (decision, score, restricted, rules) = record.Scenario switch
        {
            Scenario.RejectScore => (Decisao.ReprovadoScore, Random.Shared.Next(100, 400), false, new[] { "R-109" }),
            Scenario.RejectRestricted => (Decisao.ReprovadoListaRestritiva, Random.Shared.Next(300, 600), true, new[] { "R-042", "R-109" }),
            _ => (Decisao.Aprovado, Random.Shared.Next(700, 1000), false, new[] { "R-042" })
        };

        var now = DateTimeOffset.UtcNow;
        return new RiskResult(
            record.NrProtocolo,
            Situacao.Concluida,
            record.Request.IdCorrelacaoParceiro,
            record.Request.CdDocFed,
            score,
            restricted,
            decision,
            new Metadados(
                new Rastreio($"LT-{now:yyyyMMdd}-{Random.Shared.Next(1, 99):D2}"),
                now.ToUnixTimeSeconds(),
                now.ToString("dd/MM/yyyy HH:mm:ss")),
            new DetalhesMotor(rules));
    }
}
