using System.Text.Json.Serialization;

namespace LegalFlow.Infrastructure.AI.Results;

// عنصر واحد من الفلتر (Key/Value)
public class FilterItemDTO
{
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
}


// كل جزء من المذكرة
public class DocumentSectionDTO
{
    public string Key { get; set; } = default!;   // مثال: "المقدمة", "الوقائع"
    public string Value { get; set; } = default!;  // النص بتاع الجزء ده
}

//// الطلب الكامل من الفرونت
public class MemoImprovementRequestDTO
{
    public List<DocumentSectionDTO> Sections { get; set; } = new();

    // الفلاتر بتاعة الـ Qdrant search (فيها documentId غالبًا)
    public List<FilterItemDTO> Filters { get; set; } = new();

    public int TopKPerSection { get; set; } = 3;
}

// نتيجة كل Section
public class SectionImprovementResultDTO
{
    public string Key { get; set; } = default!;
    public string OriginalText { get; set; } = default!;
    public string SuggestedText { get; set; } = default!;
    public List<string> SupportingChunks { get; set; } = new();
}

// الرد النهائي للفرونت
public class DocumentImprovementResponseDTO
{
    public List<SectionImprovementResultDTO> Sections { get; set; } = new();
}







public class OpenAiChatResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("object")]
    public string Object { get; set; } = default!;

    [JsonPropertyName("created")]
    public long Created { get; set; }

    [JsonPropertyName("model")]
    public string Model { get; set; } = default!;

    [JsonPropertyName("choices")]
    public List<OpenAiChoice> Choices { get; set; } = new();

    [JsonPropertyName("usage")]
    public OpenAiUsage? Usage { get; set; }
}

public class OpenAiChoice
{
    [JsonPropertyName("index")]
    public int Index { get; set; }

    [JsonPropertyName("message")]
    public OpenAiMessage Message { get; set; } = default!;

    [JsonPropertyName("finish_reason")]
    public string? FinishReason { get; set; }
}

public class OpenAiMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = default!;

    [JsonPropertyName("content")]
    public string Content { get; set; } = default!;
}

public class OpenAiUsage
{
    [JsonPropertyName("prompt_tokens")]
    public int PromptTokens { get; set; }

    [JsonPropertyName("completion_tokens")]
    public int CompletionTokens { get; set; }

    [JsonPropertyName("total_tokens")]
    public int TotalTokens { get; set; }
}