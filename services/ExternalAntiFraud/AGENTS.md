# Contexto do Projeto: ExternalAntiFraud

Este projeto é um **simulador de provedor externo legado de Antifraude/KYC** usado para testes de integração, resiliência e Anti-Corruption Layer (ACL) de um sistema bancário.

## Regras de Arquitetura e Código

- **Simplicidade acima de tudo:** NÃO use DDD, Clean Architecture, MediatR ou múltiplas camadas desnecessárias. Este é um mock/simulador.
- **Stack:** .NET (ASP.NET Core Minimal API), armazenamento em memória (`ConcurrentDictionary`), `HttpClientFactory` para disparo de webhooks.
- **Idioma:** Código e comentários em inglês; payloads JSON do contrato devem seguir exatamente a nomenclatura mista/legada definida em `docs/spec.md`.
- **Containerização:** Manter um `Dockerfile` multi-stage funcional na raiz.

## Fluxo de Trabalho (SDD)

1. Sempre leia `docs/spec.md` antes de propor ou alterar qualquer código.
2. Antes de implementar, apresente um plano curto listando os arquivos que serão criados/alterados.
3. Após implementar cada tarefa, execute `dotnet build` para garantir zero erros de compilação.
