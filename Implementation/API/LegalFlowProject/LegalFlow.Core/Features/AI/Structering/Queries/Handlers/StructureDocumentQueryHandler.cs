using LegalFlow.Core.Features.AI.Structering.Queries.Models;
using LegalFlow.Infrastructure.AI.ExtractFile.Structuring;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;

namespace LegalFlow.Core.Features.AI.Structering.Queries.Handlers;

public class StructureDocumentQueryHandler : ResponseHandler,
    IRequestHandler<StructureDocumentQuery, Response<DocumentJsonResult>>
{
    #region Fileds
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenAiDocumentStructuringService> _logger;
    private readonly string _model;
    #endregion

    #region Constructors
    public StructureDocumentQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
          IConfiguration configuration,
          HttpClient httpClient,
          ILogger<OpenAiDocumentStructuringService> logger) : base(stringLocalizer)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.Authorization =
             new AuthenticationHeaderValue("Bearer", configuration["OpenAI:ApiKey"]);

        _logger = logger;
        _model = configuration["OpenAI:CompletionModel"] ?? "gpt-4o-mini";
    }
    #endregion

    #region Handle Functions
    public async Task<Response<DocumentJsonResult>> Handle(StructureDocumentQuery request, CancellationToken cancellationToken)
    {
        var rawText = request.RawText;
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
        //using var response = await _httpClient.PostAsync("v1/chat/completions", content);
        using var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("OpenAI API call failed: {Status} - {Body}", response.StatusCode, responseBody);
            return BadRequest<DocumentJsonResult>("فشل في هيكلة النص");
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

            return Success(result, "تم هيكلة النص بنجاح");
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse OpenAI response as DocumentJsonResult. Raw: {Raw}", extractedJson);
            return BadRequest<DocumentJsonResult>("فشل في هيكلة النص");
        }
    }

    #endregion

    #region Helpers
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
    #endregion
}