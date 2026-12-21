# Projeto 1 — Triador Inteligente de Chamados

API Minimal em **.NET 10** para a **Semana 1–2** da trilha de Engenharia de IA Aplicada (LLMs e RAG), utilizando **Gemini API** diretamente via HTTP antes de adotar abstrações.

## 1. Configurar sua chave da Gemini API (User Secrets)

Nunca coloque a chave no `appsettings.json` ou no código. Gere uma chave gratuita em https://aistudio.google.com/ e execute dentro desta pasta:

```powershell
dotnet user-secrets set "Gemini:ApiKey" "SUA_CHAVE_AQUI"
```

## 2. Executar o projeto

```powershell
dotnet run
```

## 3. O que vamos construir na Semana 1

- [ ] Ler os prompts externos em `prompts/triador-system.md` e `prompts/resposta-atendente-system.md`.
- [ ] Enviar uma requisição HTTP `POST` para a Gemini API (`generateContent`) entendendo o payload (`system_instruction`, `contents`, `generationConfig`).
- [ ] Implementar o endpoint de **streaming** (`IAsyncEnumerable<string>`) usando `streamGenerateContent?alt=sse` e propagando `CancellationToken`.
- [ ] Logar tokens de entrada e saída (`usageMetadata`).

## 4. O que evoluiremos na Semana 2

- [ ] `POST /api/tickets/analyze` com **Structured Outputs** (JSON Schema estrito) e DTO C# tipado.
- [ ] Política de *retry* com *exponential backoff* para HTTP 429 / 503.
- [ ] Primeiro exemplo de *Function Calling* (Tool Use).
