using System.Text.Json.Serialization;

namespace LegalFlow.Infrastructure.AI.Results;

public class DocumentAnalysisResultDTO
{
    public bool HasIssues { get; set; }

    public string IssueSummary { get; set; } = string.Empty;

    /// <summary>
    /// قائمة الثغرات المكتشفة. كل عنصر عبارة عن حقول المشكلة
    /// (عنوان المشكلة / درجة الخطورة / الوصف / المادة المخالفة / ...).
    ///
    /// الـ converter بيقبل رد الـ AI سواء رجع مشكلة واحدة كأوبجكت
    /// أو عدة مشاكل كمصفوفة.
    /// </summary>
    [JsonConverter(typeof(AnalysisDetailsConverter))]
    public List<Dictionary<string, object>> Details { get; set; } = new();

    public List<string> SupportingChunks { get; set; } = new();
}
