namespace ExternalAntiFraud.Api.Models;

public static class Situacao
{
    public const int EmFila = 1;
    public const int Processando = 2;
    public const int Concluida = 3;
    public const int ErroInterno = 9;
}

public static class Decisao
{
    public const int Aprovado = 100;
    public const int ReprovadoScore = 200;
    public const int ReprovadoListaRestritiva = 201;
    public const int Inconclusivo = 999;
}

public enum Scenario
{
    Approve,
    RejectScore,
    RejectRestricted,
    Error500,
    Error502,
    TimeoutPre,
    TimeoutPostSave,
    WebhookDrop
}
