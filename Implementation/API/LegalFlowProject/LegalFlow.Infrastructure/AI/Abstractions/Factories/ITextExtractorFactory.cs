namespace LegalFlow.Infrastructure.AI.Abstractions.Factories;

//public interface ITextExtractorFactory
//{
//    ITextExtractor GetExtractor(string extension);
//}


//public interface IDocumentStructuringService
//{
//    Task<DocumentJsonResult> StructureAsync(string rawText, CancellationToken cancellationToken = default);
//}

//public class ClaudeDocumentStructuringService : IDocumentStructuringService
//{
//    private readonly HttpClient _httpClient;
//    private readonly ILogger<ClaudeDocumentStructuringService> _logger;
//    private const string Model = "claude-sonnet-4-6";

//    public ClaudeDocumentStructuringService(HttpClient httpClient, ILogger<ClaudeDocumentStructuringService> logger)
//    {
//        _httpClient = httpClient;
//        _logger = logger;
//        // Base address + x-api-key header should be configured where this is registered (see DI setup below)
//    }

//    public async Task<DocumentJsonResult> StructureAsync(string rawText, CancellationToken cancellationToken = default)
//    {
//        if (string.IsNullOrWhiteSpace(rawText))
//            throw new ArgumentException("Raw text cannot be empty.", nameof(rawText));

//        var systemPrompt = BuildSystemPrompt();

//        var requestBody = new
//        {
//            model = Model,
//            max_tokens = 4000,
//            system = systemPrompt,
//            messages = new[]
//            {
//                new { role = "user", content = $"Extract structured data from this document text:\n\n{rawText}" }
//            }
//        };

//        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

//        using var response = await _httpClient.PostAsync("/v1/messages", content, cancellationToken);
//        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

//        if (!response.IsSuccessStatusCode)
//        {
//            _logger.LogError("Claude API call failed: {Status} - {Body}", response.StatusCode, responseBody);
//            throw new InvalidOperationException($"Claude API call failed with status {response.StatusCode}.");
//        }

//        var extractedJson = ExtractTextFromClaudeResponse(responseBody);
//        var cleanedJson = CleanJsonFences(extractedJson);

//        try
//        {
//            var result = JsonSerializer.Deserialize<DocumentJsonResult>(cleanedJson, new JsonSerializerOptions
//            {
//                PropertyNameCaseInsensitive = true
//            });

//            if (result is null)
//                throw new InvalidOperationException("Deserialization returned null.");

//            return result;
//        }
//        catch (JsonException ex)
//        {
//            _logger.LogError(ex, "Failed to parse Claude response as GenerateDocumentRequest. Raw: {Raw}", cleanedJson);
//            throw new InvalidOperationException("Model did not return valid structured JSON.", ex);
//        }
//    }

//    private static string BuildSystemPrompt()
//    {
//        return """
//        You are a document structuring assistant. You receive raw OCR-extracted text
//        (which may contain minor OCR errors) from a scanned document, and you must
//        convert it into a structured JSON object.

//        Return ONLY valid JSON — no markdown fences, no preamble, no explanation.

//        The JSON must match this exact shape:
//        {
//          "documentTitle": "string",
//          "sections": [
//            {
//              "title": "string",
//              "fields": [
//                { "label": "string", "values": ["string", "string"] }
//              ]
//            }
//          ]
//        }

//        Rules:
//        - Group related information under logical section titles based on the document's structure.
//        - Each distinct piece of information (a labeled field, a data point) becomes an ExportField.
//        - If a field has multiple values (e.g. a list of items, multiple phone numbers), put them all in the "values" array.
//        - If a field has a single value, still put it as a single-element array.
//        - Fix obvious OCR typos where the intended word is unambiguous, but do not invent data that isn't present.
//        - documentTitle should be the main heading/title of the document, or a reasonable title if none is explicit.
//        - Do not include empty sections or empty fields.
//        """;
//    }

//    private static string ExtractTextFromClaudeResponse(string responseBody)
//    {
//        using var doc = JsonDocument.Parse(responseBody);
//        var contentArray = doc.RootElement.GetProperty("content");

//        var sb = new StringBuilder();
//        foreach (var block in contentArray.EnumerateArray())
//        {
//            if (block.TryGetProperty("type", out var type) && type.GetString() == "text")
//            {
//                sb.Append(block.GetProperty("text").GetString());
//            }
//        }

//        return sb.ToString();
//    }

//    private static string CleanJsonFences(string text)
//    {
//        return text
//            .Replace("```json", "")
//            .Replace("```", "")
//            .Trim();
//    }
//}