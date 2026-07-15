using LegalFlow.Infrastructure.AI.Results;
using System.Net.Http.Json;

namespace LegalFlow.Infrastructure.AI.LLM;

public class LLModel : ILLModel
{
    private readonly HttpClient _httpClient;
    private const string Model = "gpt-4o-mini";

    public LLModel(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // ------------------- Suggest Section Improvement For Document
    public async Task<string> SuggestSectionImprovementAsync(string sectionTitle, string originalText, List<string> context)
    {
        var contextText = context.Any()
            ? string.Join("\n---\n", context)
            : "لا يوجد سياق مرجعي إضافي.";

        var prompt = $@"
            أنت محامٍ خبير في صياغة المذكرات القانونية باللغة العربية.

            هذا جزء بعنوان: ""{sectionTitle}"" من مذكرة قانونية.

            النص الحالي لهذا الجزء:
            ""{originalText}""

            نصوص مرجعية من مستندات قانونية ذات صلة:
            {contextText}

            المطلوب:
            - حسّن صياغة هذا الجزء بالذات فقط دون التطرق لأجزاء أخرى من المذكرة.
            - حافظ على المعنى القانوني والوقائع كما هي، فقط حسّن الصياغة والدقة القانونية.
            - إذا كان الجزء عبارة عن أسس قانونية (مواد)، تأكد من دقة الاستشهاد.
            - أعد النص المحسّن فقط دون أي شرح أو مقدمات.
            ";

        var response = await _httpClient.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", new
        {
            model = Model,
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        });

        var result = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>();

        return result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? originalText;
    }
}