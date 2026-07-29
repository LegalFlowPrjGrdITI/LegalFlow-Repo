namespace LegalFlow.Infrastructure.AI.Structuring;

using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

public class OpenAiDocumentStructuringService : IDocumentStructuringService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenAiDocumentStructuringService> _logger;
    private readonly string _model;

    public OpenAiDocumentStructuringService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<OpenAiDocumentStructuringService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _model = configuration["OpenAI:CompletionModel"] ?? "gpt-4o-mini";
    }

    public async Task<DocumentJsonResult> StructureAsync(string rawText, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rawText))
            throw new ArgumentException("Raw text cannot be empty.", nameof(rawText));

        var requestBody = new
        {
            model = _model,
            temperature = 0,
            response_format = new { type = "json_object" }, // forces valid JSON output
            messages = new object[]
            {
                new { role = "system", content = BuildSystemPrompt() },
                new { role = "user", content = $"Extract structured data from this document text:\n\n{rawText}" }
            }
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        // Uses the client's configured BaseAddress ("https://api.openai.com/") — path must be relative, no leading slash issue either way.
        using var response = await _httpClient.PostAsync("v1/chat/completions", content, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("OpenAI API call failed: {Status} - {Body}", response.StatusCode, responseBody);
            throw new InvalidOperationException($"OpenAI API call failed with status {response.StatusCode}.");
        }

        var extractedJson = ExtractTextFromOpenAiResponse(responseBody);

        try
        {
            var result = JsonSerializer.Deserialize<DocumentJsonResult>(extractedJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (result is null)
                throw new InvalidOperationException("Deserialization returned null.");

            return result;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse OpenAI response as DocumentJsonResult. Raw: {Raw}", extractedJson);
            throw new InvalidOperationException("Model did not return valid structured JSON.", ex);
        }
    }

    private static string BuildSystemPrompt()
    {
        return """
        You are a document structuring assistant. You receive raw OCR-extracted text
        (which may contain minor OCR errors) from a scanned document, and you must
        convert it into a structured JSON object.

        Return ONLY a valid JSON object matching this exact shape (no markdown, no extra keys):
        {
          "documentTitle": "string",
          "sections": [
            {
              "title": "string",
              "fields": [
                { "label": "string", "values": ["string", "string"] }
              ]
            }
          ]
        }

        Rules:
        - Group related information under logical section titles based on the document's structure.
        - Each distinct piece of information (a labeled field, a data point) becomes an ExportField.
        - If a field has multiple values (e.g. a list of items, multiple phone numbers), put them all in the "values" array.
        - If a field has a single value, still put it as a single-element array.
        - Fix obvious OCR typos where the intended word is unambiguous, but do not invent data that isn't present.
        - documentTitle should be the main heading/title of the document, or a reasonable title if none is explicit.
        - Do not include empty sections or empty fields.
        """;
    }

    private static string ExtractTextFromOpenAiResponse(string responseBody)
    {
        using var doc = JsonDocument.Parse(responseBody);
        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }
}