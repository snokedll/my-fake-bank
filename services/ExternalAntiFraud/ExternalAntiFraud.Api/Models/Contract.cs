using System.Text.Json.Serialization;

namespace ExternalAntiFraud.Api.Models;

// Legacy-style contract: abbreviated snake_case, numeric codes, mixed date formats.

public record SubmitRequest(
    [property: JsonPropertyName("cd_doc_fed")] string CdDocFed,
    [property: JsonPropertyName("nm_cliente")] string? NmCliente,
    [property: JsonPropertyName("vl_renda_bruta_centavos")] long VlRendaBrutaCentavos,
    [property: JsonPropertyName("dt_nasc_iso")] string? DtNascIso,
    [property: JsonPropertyName("url_retorno_hook")] string UrlRetornoHook,
    [property: JsonPropertyName("id_correlacao_parceiro")] string? IdCorrelacaoParceiro);

public record SubmitResponse(
    [property: JsonPropertyName("nr_protocolo")] string NrProtocolo,
    [property: JsonPropertyName("cd_situacao")] int CdSituacao);

public record Rastreio(
    [property: JsonPropertyName("lote_proc")] string LoteProc);

public record Metadados(
    [property: JsonPropertyName("rastreio")] Rastreio Rastreio,
    [property: JsonPropertyName("ts_processamento")] long TsProcessamento,          // Unix timestamp
    [property: JsonPropertyName("dh_conclusao")] string DhConclusao);               // dd/MM/yyyy HH:mm:ss

public record DetalhesMotor(
    [property: JsonPropertyName("regras_disparadas")] string[] RegrasDisparadas);

public record RiskResult(
    [property: JsonPropertyName("nr_protocolo")] string NrProtocolo,
    [property: JsonPropertyName("cd_situacao")] int CdSituacao,
    [property: JsonPropertyName("id_correlacao_parceiro")] string? IdCorrelacaoParceiro,
    [property: JsonPropertyName("cd_doc_fed")] string CdDocFed,
    [property: JsonPropertyName("nr_score_risco")] int NrScoreRisco,
    [property: JsonPropertyName("fl_restricao_bacen")] bool FlRestricaoBacen,
    [property: JsonPropertyName("tp_decisao_final")] int TpDecisaoFinal,
    [property: JsonPropertyName("metadados")] Metadados Metadados,
    [property: JsonPropertyName("detalhes_motor")] DetalhesMotor DetalhesMotor);

/// <summary>Status response: full result when completed, otherwise only protocol + status.</summary>
public record StatusResponse(
    [property: JsonPropertyName("nr_protocolo")] string NrProtocolo,
    [property: JsonPropertyName("cd_situacao")] int CdSituacao,
    [property: JsonPropertyName("resultado")] RiskResult? Resultado);
