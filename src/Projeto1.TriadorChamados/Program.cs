using System.Runtime.CompilerServices;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("Gemini", client =>
{
    var baseUrl = builder.Configuration["Gemini:BaseUrl"]
        ?? throw new InvalidOperationException("Gemini:BaseUrl não configurado.");

    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
});

var app = builder.Build();

app.MapGet("/health", (IConfiguration config) =>
{
    var hasApiKey = !string.IsNullOrWhiteSpace(config["Gemini:ApiKey"]);
    var model = config["Gemini:Model"] ?? "não definido";

    return Results.Ok(new
    {
        Status = "ok",
        Provider = "Gemini API",
        Model = model,
        ApiKeyConfigured = hasApiKey
    });
});

// Semana 1 - Passo 1: Chamada HTTP pura para a Gemini API (sem SDK / sem Structured Outputs ainda)
app.MapPost("/api/tickets/analyze", async (
    AnalyzeTicketRequest request,
    IHttpClientFactory httpClientFactory,
    IConfiguration config,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
        return Results.BadRequest(new { Error = "O campo 'text' é obrigatório." });

    var apiKey = config["Gemini:ApiKey"];
    if (string.IsNullOrWhiteSpace(apiKey))
        return Results.Problem("Gemini:ApiKey não configurada. Use 'dotnet user-secrets set'.", statusCode: 500);

    var model = config["Gemini:Model"] ?? "gemini-3.5-flash-lite";
    var temperature = config.GetValue("Gemini:Temperature", 0.2);
    var maxOutputTokens = config.GetValue("Gemini:MaxOutputTokens", 512);

    // 1. Lê o System Prompt de arquivo externo (versionado no Git, nunca hardcoded no C#)
    var promptPath = Path.Combine(AppContext.BaseDirectory, "prompts", "triador-system.md");
    var systemPrompt = await File.ReadAllTextAsync(promptPath, cancellationToken);

    // 2. Monta o payload HTTP exato esperado pelo endpoint generateContent da Gemini API
    var payload = new
    {
        system_instruction = new
        {
            parts = new[] { new { text = systemPrompt } }
        },
        contents = new[]
        {
            new
            {
                role = "user",
                parts = new[] { new { text = request.Text } }
            }
        },
        generationConfig = new
        {
            temperature,
            maxOutputTokens
        }
    };

    var client = httpClientFactory.CreateClient("Gemini");
    using var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"models/{model}:generateContent")
    {
        Content = JsonContent.Create(payload)
    };

    // Chave enviada via header (evita expor a chave em logs de URL/query string)
    httpRequest.Headers.Add("x-goog-api-key", apiKey);

    using var response = await client.SendAsync(httpRequest, cancellationToken);
    var rawJson = await response.Content.ReadAsStringAsync(cancellationToken);

    if (!response.IsSuccessStatusCode)
    {
        logger.LogWarning("Falha na Gemini API: {StatusCode} | {Body}", (int)response.StatusCode, rawJson);
        return Results.Problem(
            title: "Erro ao chamar a Gemini API",
            detail: $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}",
            statusCode: (int)response.StatusCode);
    }

    // 3. Inspeciona manualmente a resposta para enxergar estrutura, motivo de parada e consumo de tokens
    using var doc = JsonDocument.Parse(rawJson);
    var root = doc.RootElement;

    string? text = null;
    string? finishReason = null;

    if (root.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
    {
        var first = candidates[0];
        if (first.TryGetProperty("finishReason", out var reasonEl))
            finishReason = reasonEl.GetString();

        if (first.TryGetProperty("content", out var content) &&
            content.TryGetProperty("parts", out var parts) &&
            parts.GetArrayLength() > 0 &&
            parts[0].TryGetProperty("text", out var textEl))
        {
            text = textEl.GetString();
        }
    }

    int inputTokens = 0;
    int outputTokens = 0;

    if (root.TryGetProperty("usageMetadata", out var usage))
    {
        if (usage.TryGetProperty("promptTokenCount", out var inEl)) inputTokens = inEl.GetInt32();
        if (usage.TryGetProperty("candidatesTokenCount", out var outEl)) outputTokens = outEl.GetInt32();
    }

    logger.LogInformation(
        "Gemini {Model} | InputTokens={InputTokens} | OutputTokens={OutputTokens} | FinishReason={FinishReason}",
        model, inputTokens, outputTokens, finishReason ?? "desconhecido");

    return Results.Ok(new
    {
        Model = model,
        FinishReason = finishReason,
        Usage = new { InputTokens = inputTokens, OutputTokens = outputTokens },
        Response = text
    });
});

// Semana 1 - Passo 2: Streaming (IAsyncEnumerable<string>) via SSE com CancellationToken propagado
app.MapPost("/api/tickets/suggest-stream", (
    AnalyzeTicketRequest request,
    IHttpClientFactory httpClientFactory,
    IConfiguration config,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
        return Results.BadRequest(new { Error = "O campo 'text' é obrigatório." });

    var apiKey = config["Gemini:ApiKey"];
    if (string.IsNullOrWhiteSpace(apiKey))
        return Results.Problem("Gemini:ApiKey não configurada. Use 'dotnet user-secrets set'.", statusCode: 500);

    var model = config["Gemini:Model"] ?? "gemini-3.5-flash-lite";
    var temperature = config.GetValue("Gemini:Temperature", 0.4);
    var maxOutputTokens = config.GetValue("Gemini:MaxOutputTokens", 512);

    return Results.Ok(StreamSuggestionAsync(
        request.Text,
        httpClientFactory,
        model,
        apiKey,
        temperature,
        maxOutputTokens,
        logger,
        cancellationToken));
});

app.Run();

static async IAsyncEnumerable<string> StreamSuggestionAsync(
    string ticketText,
    IHttpClientFactory httpClientFactory,
    string model,
    string apiKey,
    double temperature,
    int maxOutputTokens,
    ILogger logger,
    [EnumeratorCancellation] CancellationToken cancellationToken)
{
    var promptPath = Path.Combine(AppContext.BaseDirectory, "prompts", "resposta-atendente-system.md");
    var systemPrompt = await File.ReadAllTextAsync(promptPath, cancellationToken);

    var payload = new
    {
        system_instruction = new
        {
            parts = new[] { new { text = systemPrompt } }
        },
        contents = new[]
        {
            new
            {
                role = "user",
                parts = new[] { new { text = ticketText } }
            }
        },
        generationConfig = new
        {
            temperature,
            maxOutputTokens
        }
    };

    var client = httpClientFactory.CreateClient("Gemini");
    using var httpRequest = new HttpRequestMessage(
        HttpMethod.Post,
        $"models/{model}:streamGenerateContent?alt=sse")
    {
        Content = JsonContent.Create(payload)
    };
    httpRequest.Headers.Add("x-goog-api-key", apiKey);

    // ResponseHeadersRead evita bufferizar a resposta inteira na memória antes de começar o streaming
    using var response = await client.SendAsync(
        httpRequest,
        HttpCompletionOption.ResponseHeadersRead,
        cancellationToken);

    response.EnsureSuccessStatusCode();

    await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
    using var reader = new StreamReader(stream);

    while (await reader.ReadLineAsync(cancellationToken) is { } line)
    {
        if (string.IsNullOrWhiteSpace(line) || !line.StartsWith("data:", StringComparison.Ordinal))
            continue;

        var json = line["data:".Length..].Trim();
        if (json == "[DONE]")
            yield break;

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (root.TryGetProperty("usageMetadata", out var usage))
        {
            var inTok = usage.TryGetProperty("promptTokenCount", out var inEl) ? inEl.GetInt32() : 0;
            var outTok = usage.TryGetProperty("candidatesTokenCount", out var outEl) ? outEl.GetInt32() : 0;
            if (outTok > 0)
            {
                logger.LogInformation(
                    "Stream Gemini {Model} | InputTokens={InputTokens} | OutputTokens={OutputTokens}",
                    model, inTok, outTok);
            }
        }

        if (root.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
        {
            var first = candidates[0];
            if (first.TryGetProperty("content", out var content) &&
                content.TryGetProperty("parts", out var parts) &&
                parts.GetArrayLength() > 0 &&
                parts[0].TryGetProperty("text", out var textEl))
            {
                var chunk = textEl.GetString();
                if (!string.IsNullOrEmpty(chunk))
                    yield return chunk;
            }
        }
    }
}

record AnalyzeTicketRequest(string Text);
