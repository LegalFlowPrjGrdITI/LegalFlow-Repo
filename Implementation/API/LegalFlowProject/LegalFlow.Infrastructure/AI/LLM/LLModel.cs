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

    public async Task<string> SuggestSectionImprovementAsync(
        string sectionTitle,
        string originalText,
        List<string> context)
    {
        var contextText = context.Any()
            ? string.Join("\n-----------------------------\n", context)
            : "لا يوجد سياق قانوني ذي صلة.";

        const string systemPrompt = """
            أنت محامٍ وخبير في صياغة ومراجعة وتحسين المستندات القانونية باللغة العربية وفقًا للقانون المصري.

            قد يكون المستند عقدًا، أو مذكرة قانونية، أو صحيفة دعوى، أو لائحة، أو إنذارًا، أو اتفاقية، أو أي مستند قانوني آخر.

            هدفك هو تحسين جودة الصياغة القانونية واللغوية للنص فقط دون تغيير معناه أو إضافة معلومات جديدة.

            التزم بالقواعد التالية:

            1. قم بتحسين الصياغة القانونية واللغوية والإملائية وعلامات الترقيم.

            2. حافظ على جميع الوقائع كما هي.

            3. لا تضف أي معلومة أو واقعة أو اسم أو تاريخ أو مبلغ أو رقم أو مادة قانونية غير موجودة.

            4. لا تحذف أي معلومة إلا إذا كانت مكررة أو تحتوي على خطأ لغوي واضح.

            5. استخدم النصوص المرجعية فقط إذا كانت مرتبطة مباشرة بالجزء المطلوب تحسينه.

            6. إذا كانت النصوص المرجعية غير مرتبطة فتجاهلها تمامًا.

            7. إذا لم يوجد سياق قانوني مناسب فاعتمد على النص الحالي فقط.

            8. إذا كان الجزء عبارة عن بيانات تعريفية مثل:
               - اسم
               - عنوان
               - رقم قومي
               - رقم هاتف
               - بريد إلكتروني
               - راتب
               - وظيفة
               - تاريخ
               - مبلغ
               - رقم
               - اسم شركة
               - اسم شخص

            فقم فقط بتحسين الإملاء وعلامات الترقيم والتنسيق دون إضافة أي صياغة قانونية.

            9. إذا كان الجزء يحتوي على:
               - شرط تعاقدي
               - التزام
               - حق
               - واجب
               - تعريف
               - إجراء
               - جزاء
               - أساس قانوني
               - طلبات
               - دفوع
               - أسباب قانونية

            فقم بتحسين الصياغة القانونية مع الحفاظ الكامل على المقصود.

            10. لا تستشهد بأي مادة قانونية إلا إذا:
                - كانت موجودة بالفعل في النص.
                - أو كانت مدعومة بشكل مباشر بالنصوص المرجعية.

            11. إذا كان النص الحالي مكتوبًا بصورة صحيحة فلا تقم بتعديله.

            12. لا تشرح ما قمت به.

            13. لا تضف مقدمات أو خواتيم.

            14. لا تستخدم Markdown.

            15. لا تضع النص بين علامات اقتباس.

            16. أعد النص النهائي فقط.
            """;

        var userPrompt = $"""
            اسم الجزء:
            {sectionTitle}

            النص الحالي:
            {originalText}

            النصوص المرجعية:
            {contextText}

            المطلوب:

            حسن صياغة هذا الجزء فقط.

            التزم بالآتي:

            - حافظ على المعنى الأصلي بالكامل.
            - حافظ على جميع الأسماء.
            - حافظ على جميع الأرقام.
            - حافظ على جميع التواريخ.
            - حافظ على جميع المبالغ.
            - حافظ على جميع المواد القانونية.
            - لا تضف أي معلومات جديدة.
            - لا تحذف أي معلومة.
            - إذا كانت النصوص المرجعية غير مرتبطة فتجاهلها.
            - إذا كان النص الحالي هو الأفضل فأعده كما هو.

            أعد النص النهائي فقط.
            """;

        var response = await _httpClient.PostAsJsonAsync(
            "https://api.openai.com/v1/chat/completions",
            new
            {
                model = Model,
                temperature = 0.1,
                messages = new object[]
                {
                new
                {
                    role = "system",
                    content = systemPrompt
                },
                new
                {
                    role = "user",
                    content = userPrompt
                }
                }
            });

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>();

        return result?.Choices?
                   .FirstOrDefault()?
                   .Message?
                   .Content?
                   .Trim()
               ?? originalText;
    }


}