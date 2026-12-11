namespace ExternalAntiFraud.Api.Docs;

public static class DocsPage
{
    public const string Html = """
<!DOCTYPE html>
<html lang="pt-BR" data-theme="light">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>ExternalAntiFraud API</title>
<style>
  :root { --bg:#fff; --fg:#1f2328; --muted:#656d76; --card:#f6f8fa; --border:#d0d7de; --accent:#0969da; }
  [data-theme="dark"] { --bg:#0d1117; --fg:#e6edf3; --muted:#8b949e; --card:#161b22; --border:#30363d; --accent:#58a6ff; }
  body { margin:0; font:15px/1.6 system-ui,sans-serif; background:var(--bg); color:var(--fg); }
  main { max-width:860px; margin:0 auto; padding:24px 16px 64px; }
  header { display:flex; justify-content:space-between; align-items:center; }
  button { background:var(--card); color:var(--fg); border:1px solid var(--border); border-radius:6px; padding:6px 12px; cursor:pointer; }
  h1 { margin:.2em 0; } h2 { margin-top:2em; border-bottom:1px solid var(--border); padding-bottom:.3em; }
  p.sub { color:var(--muted); margin-top:0; }
  pre { background:var(--card); border:1px solid var(--border); border-radius:6px; padding:12px; overflow-x:auto; font-size:13px; }
  code { font-family:ui-monospace,monospace; }
  table { border-collapse:collapse; width:100%; margin:8px 0; }
  th,td { border:1px solid var(--border); padding:6px 10px; text-align:left; }
  th { background:var(--card); }
  .m { display:inline-block; padding:1px 8px; border-radius:4px; color:#fff; font-weight:600; font-size:13px; }
  .post { background:#1a7f37; } .get { background:#0969da; }
</style>
</head>
<body>
<main>
<header>
  <div><h1>ExternalAntiFraud API</h1><p class="sub">Simulador de bureau externo de antifraude/KYC (legado, assíncrono).</p></div>
  <button id="toggle" type="button">Tema escuro</button>
</header>

<h2>Fluxo</h2>
<p>Envie uma análise em <code>submit</code>. O processamento ocorre em background (2s a 8s). O resultado chega por <strong>webhook</strong> e também pode ser consultado por <strong>polling</strong> em <code>status</code>.</p>

<h2><span class="m post">POST</span> /v1/risk-eval/submit</h2>
<p>Retorna <code>202 Accepted</code> com o protocolo. Headers opcionais: <code>X-Mock-Scenario</code>.</p>
<pre><code>{
  "cd_doc_fed": "12345678901",
  "nm_cliente": "Maria Silva",
  "vl_renda_bruta_centavos": 850000,
  "dt_nasc_iso": "1990-05-20",
  "url_retorno_hook": "https://meu-servico/webhooks/antifraud",
  "id_correlacao_parceiro": "abc-123"
}</code></pre>
<p>Resposta:</p>
<pre><code>{ "nr_protocolo": "PRT20261211120000123456", "cd_situacao": 1 }</code></pre>
<p><code>cd_doc_fed</code> e <code>url_retorno_hook</code> são obrigatórios (senão <code>400</code>). <code>id_correlacao_parceiro</code> é opcional.</p>

<h2><span class="m get">GET</span> /v1/risk-eval/status/{nr_protocolo}</h2>
<p>Enquanto não concluída, retorna apenas protocolo e situação. Protocolo inexistente retorna <code>404</code>. Se concluída, retorna o mesmo payload do webhook:</p>
<pre><code>{
  "nr_protocolo": "PRT20261211120000123456",
  "cd_situacao": 3,
  "id_correlacao_parceiro": "abc-123",
  "cd_doc_fed": "12345678901",
  "nr_score_risco": 812,
  "fl_restricao_bacen": false,
  "tp_decisao_final": 100,
  "metadados": {
    "rastreio": { "lote_proc": "LT-20261211-07" },
    "ts_processamento": 1797000000,
    "dh_conclusao": "11/12/2026 12:00:05"
  },
  "detalhes_motor": { "regras_disparadas": ["R-042"] }
}</code></pre>

<h2>Webhook</h2>
<p><code>POST</code> em <code>url_retorno_hook</code> com o payload acima e o header <code>X-ExternalAntiFraud-Signature</code> (HMAC-SHA256 hex do corpo, chave <code>WebhookSecret</code>).</p>

<h2>Dicionário de códigos</h2>
<table>
<tr><th>Campo</th><th>Valor</th><th>Significado</th></tr>
<tr><td rowspan="4"><code>cd_situacao</code></td><td>1</td><td>EM_FILA</td></tr>
<tr><td>2</td><td>PROCESSANDO</td></tr>
<tr><td>3</td><td>CONCLUIDA</td></tr>
<tr><td>9</td><td>ERRO_INTERNO</td></tr>
<tr><td rowspan="4"><code>tp_decisao_final</code></td><td>100</td><td>Aprovado</td></tr>
<tr><td>200</td><td>Reprovado por score</td></tr>
<tr><td>201</td><td>Reprovado por lista restritiva</td></tr>
<tr><td>999</td><td>Inconclusivo</td></tr>
</table>

<h2>Gatilhos determinísticos</h2>
<p>Prioridade: header <code>X-Mock-Scenario</code> &gt; último dígito do CPF. Sem gatilho, o resultado é aleatório (40% aprova, 30% reprova, 30% falhas).</p>
<table>
<tr><th>Header</th><th>Final CPF</th><th>Comportamento</th></tr>
<tr><td><code>APPROVE</code></td><td>1</td><td>Aprovado (100)</td></tr>
<tr><td><code>REJECT_SCORE</code></td><td>2</td><td>Reprovado por score (200)</td></tr>
<tr><td><code>REJECT_RESTRICTED</code></td><td>3</td><td>Reprovado por lista restritiva (201)</td></tr>
<tr><td><code>ERROR_500</code></td><td>5</td><td>HTTP 500 no POST</td></tr>
<tr><td><code>ERROR_502</code></td><td>6</td><td>HTTP 502 no POST</td></tr>
<tr><td><code>TIMEOUT_PRE</code></td><td>7</td><td>POST trava (35s) antes de salvar</td></tr>
<tr><td><code>TIMEOUT_POST_SAVE</code></td><td>8</td><td>Salva e processa, mas a resposta do POST trava (35s)</td></tr>
<tr><td><code>WEBHOOK_DROP</code></td><td>9</td><td>202 normal, conclui no GET, nunca dispara o webhook</td></tr>
</table>

<h2>Exemplo</h2>
<pre><code>curl -X POST http://localhost:8080/v1/risk-eval/submit \
  -H "Content-Type: application/json" \
  -H "X-Mock-Scenario: APPROVE" \
  -d '{"cd_doc_fed":"12345678901","vl_renda_bruta_centavos":850000,"dt_nasc_iso":"1990-05-20","url_retorno_hook":"http://localhost:9000/hook"}'</code></pre>
</main>
<script>
  const root = document.documentElement, btn = document.getElementById('toggle');
  const saved = localStorage.getItem('theme') ||
    (matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
  function apply(t) { root.dataset.theme = t; btn.textContent = t === 'dark' ? 'Tema claro' : 'Tema escuro'; localStorage.setItem('theme', t); }
  apply(saved);
  btn.onclick = () => apply(root.dataset.theme === 'dark' ? 'light' : 'dark');
</script>
</body>
</html>
""";
}
