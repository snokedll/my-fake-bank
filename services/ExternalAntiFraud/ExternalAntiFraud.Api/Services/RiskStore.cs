using System.Collections.Concurrent;
using ExternalAntiFraud.Api.Models;

namespace ExternalAntiFraud.Api.Services;

public class RiskRecord
{
    public required string NrProtocolo { get; init; }
    public required SubmitRequest Request { get; init; }
    public required Scenario Scenario { get; init; }
    public int CdSituacao { get; set; } = Situacao.EmFila;
    public RiskResult? Result { get; set; }
}

public class RiskStore
{
    private readonly ConcurrentDictionary<string, RiskRecord> _records = new();

    public RiskRecord Add(SubmitRequest request, Scenario scenario)
    {
        var record = new RiskRecord
        {
            NrProtocolo = $"PRT{DateTimeOffset.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(100000, 999999)}",
            Request = request,
            Scenario = scenario
        };
        _records[record.NrProtocolo] = record;
        return record;
    }

    public RiskRecord? Get(string nrProtocolo) =>
        _records.TryGetValue(nrProtocolo, out var r) ? r : null;
}
