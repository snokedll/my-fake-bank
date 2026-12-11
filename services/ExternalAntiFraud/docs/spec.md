# Spec: ExternalAntiFraud API

## 1. Objetivo

Simular um bureau externo de análise de risco de clientes com comunicação assíncrona (Webhook + Polling), contrato JSON legado/verboso e falhas realistas de sistemas distribuídos.

## 2. Endpoints

- `POST /v1/risk-eval/submit`
  - Recebe dados do cliente, `url_retorno_hook` e `id_correlacao_parceiro` (opcional).
  - Retorna `202 Accepted` com `nr_protocolo` e `cd_situacao: 1` (EM_FILA).
  - Processa em background (delay aleatório de 2s a 8s) e dispara webhook (`POST`) na `url_retorno_hook` com o header `X-ExternalAntiFraud-Signature`.
- `GET /v1/risk-eval/status/{nr_protocolo}`
  - Retorna o status atual (`1=EM_FILA`, `2=PROCESSANDO`, `3=CONCLUIDA`, `9=ERRO_INTERNO`).
  - Se concluída, retorna o payload completo do resultado (mesmo formato do webhook).
- `GET /docs`
  - Página HTML limpa e moderna documentando endpoints, exemplos de JSON, dicionário de códigos e tabela de gatilhos determinísticos.

## 3. Contrato JSON (Estilo Legado/Bureau)

- Nomenclatura `snake_case` abreviada: `cd_doc_fed`, `vl_renda_bruta_centavos`, `dt_nasc_iso`, `nr_score_risco`, `fl_restricao_bacen`, `tp_decisao_final`.
- Códigos numéricos para decisão: `100` (Aprovado), `200` (Reprovado por Score), `201` (Reprovado por Lista Restritiva), `999` (Inconclusivo).
- Objetos aninhados: `metadados.rastreio.lote_proc` e `detalhes_motor.regras_disparadas[]` (ex: `R-042`, `R-109`).
- Datas em formatos mistos: Unix timestamp em um campo e `dd/MM/yyyy HH:mm:ss` em outro.

## 4. Comportamento e Probabilidades (Modo Aleatório)

- **40% Aprovação:** `tp_decisao_final: 100`.
- **30% Reprovação:** `tp_decisao_final: 200` ou `201`.
- **30% Falhas:** dividido entre HTTP `500`, HTTP `502` e 3 tipos de timeout (30s+ ou queda):
  1. `TIMEOUT_PRE`: trava no `POST` antes de salvar.
  2. `TIMEOUT_POST_SAVE`: salva e processa em background, mas trava a resposta do `POST`.
  3. `WEBHOOK_DROP`: retorna `202` e conclui no `GET`, mas nunca dispara o webhook.

## 5. Gatilhos Determinísticos

Prioridade: Header `X-Mock-Scenario` > último dígito do CPF (`cd_doc_fed`).

- `APPROVE` / final `1`
- `REJECT_SCORE` / final `2`
- `REJECT_RESTRICTED` / final `3`
- `ERROR_500` / final `5`
- `ERROR_502` / final `6`
- `TIMEOUT_PRE` / final `7`
- `TIMEOUT_POST_SAVE` / final `8`
- `WEBHOOK_DROP` / final `9`

## 6. Tarefas de Implementação

- [x] **T1:** Adicionar/converter projeto `ExternalAntiFraud.Api` (`Microsoft.NET.Sdk.Web`) na solução existente.
- [x] **T2:** Criar modelos de contrato legado, armazenamento em memória (`ConcurrentDictionary`) e motor de decisão (aleatório + determinístico).
- [x] **T3:** Implementar endpoints `POST /v1/risk-eval/submit`, `GET /v1/risk-eval/status/{nr_protocolo}` e worker em background com disparo de webhook.
- [x] **T4:** Criar página de documentação em `GET /docs`.
- [x] **T5:** Adicionar `Dockerfile` na raiz e validar `dotnet build`.
