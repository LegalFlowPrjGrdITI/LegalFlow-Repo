using System.Text.Json.Serialization;

namespace LegalFlow.Infrastructure.AI.Results;

// عنصر واحد من الفلتر (Key/Value)
public class FilterItemDTO
{
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
}


// Each section in document
#region Document Sections 
public class DocumentSectionDTO
{
    public string Title { get; set; } = default!;   // ex :  معلومات القضية 
    public List<SectionDataDTO> Fields { get; set; } = new List<SectionDataDTO>();
}
public class SectionDataDTO
{
    public string Key { get; set; } = default!;   // ex:  رقم القضية - المحكمة
    public string Value { get; set; } = default!;// ex :  رقم - اسم المحكمة
}
#endregion

//// الطلب الكامل من الفرونت
public class MemoImprovementRequestDTO
{
    public List<DocumentSectionDTO> Sections { get; set; } = new();

    // filter by docuemtnId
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

public class DocumentImprovementResponseDTO
{
    public List<DocumentSectionImprovementDTO> Sections { get; set; } = new();
}
public class DocumentSectionImprovementDTO
{
    public string Title { get; set; } = default!;
    public List<SectionImprovementResultDTO> Fields { get; set; } = new();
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