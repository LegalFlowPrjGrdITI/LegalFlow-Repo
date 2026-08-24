using System.Text.Json;
using System.Text.Json.Serialization;

namespace LegalFlow.Infrastructure.AI.Results;

/// <summary>
/// نماذج اللغة مش دايمًا بتلتزم بشكل واحد للـ JSON: أحيانًا بترجّع "details"
/// كأوبجكت لمشكلة واحدة، وأحيانًا كمصفوفة مشاكل (خصوصًا لو المحامي طلب
/// "كل ثغرة كعنصر مستقل"). قبل كده الحالة التانية كانت بترمي
/// JsonException وتظهر رسالة .NET خام للمستخدم.
///
/// الـ converter ده بيوحّد الشكلين في قائمة مشاكل.
/// </summary>
public sealed class AnalysisDetailsConverter
    : JsonConverter<List<Dictionary<string, object>>>
{
    public override List<Dictionary<string, object>> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var issues = new List<Dictionary<string, object>>();

        if (reader.TokenType == JsonTokenType.Null)
            return issues;

        using var document = JsonDocument.ParseValue(ref reader);

        var root = document.RootElement;

        switch (root.ValueKind)
        {
            // "details": [ { ... }, { ... } ]
            case JsonValueKind.Array:
                foreach (var element in root.EnumerateArray())
                    AddIssue(issues, element);
                break;

            case JsonValueKind.Object:
                // "details": { "الثغرات": [ ... ] } — مصفوفة متغلفة بمفتاح واحد
                if (TryUnwrapSingleArray(root, out var wrapped))
                {
                    foreach (var element in wrapped.EnumerateArray())
                        AddIssue(issues, element);
                }
                else
                {
                    // "details": { "عنوان المشكلة": "...", ... } — مشكلة واحدة
                    AddIssue(issues, root);
                }
                break;

            // "details": "نص حر"
            case JsonValueKind.String:
                var text = root.GetString();

                if (!string.IsNullOrWhiteSpace(text))
                {
                    issues.Add(new Dictionary<string, object>
                    {
                        ["الوصف التفصيلي"] = text
                    });
                }
                break;
        }

        return issues;
    }

    public override void Write(
        Utf8JsonWriter writer,
        List<Dictionary<string, object>> value,
        JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, options);
    }

    /// <summary>أوبجكت مفتاحه الوحيد مصفوفة = مصفوفة مغلّفة.</summary>
    private static bool TryUnwrapSingleArray(
        JsonElement root,
        out JsonElement array)
    {
        array = default;

        var properties = root.EnumerateObject().ToList();

        if (properties.Count != 1)
            return false;

        if (properties[0].Value.ValueKind != JsonValueKind.Array)
            return false;

        array = properties[0].Value;

        return true;
    }

    private static void AddIssue(
        List<Dictionary<string, object>> issues,
        JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            var text = element.GetString();

            if (!string.IsNullOrWhiteSpace(text))
            {
                issues.Add(new Dictionary<string, object>
                {
                    ["الوصف التفصيلي"] = text
                });
            }

            return;
        }

        if (element.ValueKind != JsonValueKind.Object)
            return;

        var issue = new Dictionary<string, object>();

        foreach (var property in element.EnumerateObject())
        {
            var value = ToPlainValue(property.Value);

            if (value is not null)
                issue[property.Name] = value;
        }

        if (issue.Count > 0)
            issues.Add(issue);
    }

    /// <summary>
    /// تحويل JsonElement لقيم .NET عادية عشان تتسلسل نضيفة للفرونت
    /// بدل ما تفضل JsonElement.
    /// </summary>
    private static object? ToPlainValue(JsonElement element) =>
        element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),

            JsonValueKind.Number => element.TryGetInt64(out var l)
                ? l
                : element.GetDouble(),

            JsonValueKind.True => true,
            JsonValueKind.False => false,

            JsonValueKind.Array => element
                .EnumerateArray()
                .Select(ToPlainValue)
                .Where(v => v is not null)
                .ToList(),

            JsonValueKind.Object => element
                .EnumerateObject()
                .Where(p => ToPlainValue(p.Value) is not null)
                .ToDictionary(p => p.Name, p => ToPlainValue(p.Value)!),

            _ => null
        };
}
