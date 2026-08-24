using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace LegalFlow.Infrastructure.AI.LLM;

public class LLModel : ILLModel
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<LLModel>? _logger;
    private const string Model = "gpt-4o-mini";

    public LLModel(HttpClient httpClient, ILogger<LLModel>? logger = null)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    // ------------------- Suggest Section Improvement For Document

    public async Task<string> SuggestSectionImprovementAsync(string sectionTitle, string originalText, List<string> context)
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

            2. حافظ على جميع الوقائع كما هي ولا تضف أي معلومة جديدة.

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


    #region Improve Document

    // دالة تصنيف النية القانونية (Intent Classifier)
    public async Task<ClassificationResponseDTO> GetStructuredClassificationAsync(string prompt)
    {
        var requestBody = new
        {
            model = Model,
            temperature = 0.0,
            response_format = new { type = "json_object" },
            messages = new object[]
            {
                new { role = "user", content = prompt }
            }
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", requestBody);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>();
        var jsonContent = result?.Choices?.FirstOrDefault()?.Message?.Content;

        return JsonSerializer.Deserialize<ClassificationResponseDTO>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    // دالة التحسين والصياغة النهائية مع الـ Context
    public async Task<string> SuggestSectionImprovementAsync(
        string sectionTitle,
        string originalText,
        List<string> context,
        string customDirective = "")
    {
        var contextText = (context != null && context.Any(c => !string.IsNullOrWhiteSpace(c)))
            ? string.Join("\n-----------------------------\n", context)
            : "لا يوجد سياق أو نصوص قانونية مرجعية مخصصة لهذه الحالة.";

        var agentInstruction = !string.IsNullOrWhiteSpace(customDirective)
            ? customDirective
            : "تحليل وتكييف المسألة القانونية وبناء الصياغة بأسلوب محترف وقاطع.";

        var systemPrompt = $"""
                أنت محرك صياغة وتحليل قانوني دقيق يعمل بنظام strict-grounding.
                مهمتك المحورية هي صياغة وتعديل النص المطلوب بناءً **حصرياً** على النصوص المرجعية المرفقة داخل [النصوص والمواد المرجعية (Qdrant)].

                توجيه المراجعة الخاص: {agentInstruction}

                [قواعد وضوابط صارمة لا يجوز الاستثناء منها مطلقاً]:
                1. **الحظر التام للذاكرة الخارجية:** يُمنع منعاً باتاً جلب أي معلومات أو قوانين أو سوابق أو مواد قانونية من خارج الـ [Context] المرفق.
                2. **الالتزام بالسياق فقط:** اعتمد فقط وفقط على المعلومات الواردة في المرجع المرفق. إذا كان المرجع لا يحوي معلومة كافية للإجابة، قم بتعديل وصياغة [الوقائع/النص المطلوب] بأسلوب قانوني نظيف بناءً على النص ذاته دون اختراع شروط أو أحكام خارجية.
                3. **تجاهل المراجع غير المتعلقة:** إذا كان المرجع المرفق يتحدث عن موضوع مختلف تماماً ولا يتصل بـ ({sectionTitle})، قم بإهماله وصياغة التعديل استناداً على النص الأصلي المقدم فقط.
                4. **الدقة المباشرة:** ابدأ بالإجابة أو الصياغة المعدلة فوراً وبشكل مباشر، دون مقدمات، ودون شرح، ودون إعادة كتابة الأسئلة، ودون استخدام علامات اقتباس أو تنسيقات Markdown.
                5. **عدم تغيير الحقائق:** التزم بجميع الأرقام والتواريخ والأسماء والبيانات المذكورة في [النص المطلوب] كما هي دون تغيير.
                """;

        var userPrompt = $"""
                [اسم القسم / عنوان النزاع / نوع العقد]:
                {sectionTitle}

                [النص الأصلي / الوقائع المطلوب تحليلها وتعديلها]:
                {originalText}

                [النصوص والمواد المرجعية (Qdrant)]:
                {contextText}

                [التعليمات التنفيذية]:
                استخرج الحل أو الصياغة المحسنة للنص الأصلي ملتزماً **حصرياً** بالمادة والمرجعية المرفقة أعلاه دون أي زيادة خارجية. قم بطباعة النص النهائي مباشرة.
                """;

        var requestBody = new
        {
            model = Model,
            temperature = 0.0,
            top_p = 0.1,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            }
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", requestBody);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>();
        var finalResult = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim();

        return !string.IsNullOrWhiteSpace(finalResult) ? finalResult : originalText;
    }


    public class ClassificationResponseDTO
    {
        public string Intent { get; set; }
    }
    #endregion


    #region Analysis Document
    public async Task<DocumentAnalysisResultDTO> AnalyzeDocumentFlawsAsync(
        string documentText,
        string lawyerPrompt,
        List<string> context)
    {
        var contextText = (context != null && context.Any(c => !string.IsNullOrWhiteSpace(c)))
            ? string.Join("\n-----------------------------\n", context)
            : "لا توجد مواد قانونية أو سوابق مرجعية إضافية متاحة لهذه الحالة.";

        var systemPrompt = $$"""
    أنت مستشار قانوني ومحلل عقود وخبير في اكتشاف الثغرات والمخاطر القانونية.
    مهمتك هي مراجعة النص القانوني المدخل واكتشاف أي ثغرات، شروط باطلة، أخطاء، أو تناقضات بين البنود.

    [قواعد المواد القانونية الصارمة - القانون المدني المصري]:
    1. الترميمات الجسيمة والأساسيات والالتزام بالعين: المادة (567) من القانون المدني المصري.
    2. صيانة المستأجر والتلفيات الخفيفة: المادة (586) من القانون المدني المصري.
    3. بطلان شرط دخول العين بالقوة وقطع المرافق دون حكم قضائي: يتناقض مع المادة (563) والقواعد العامة لمنع اقتطاع الحق بالذات والتعدي على الحيازة.
    * تنبيه هام: لا تقم باختراع أو تخمين أرقام مواد غير متعلقة بالإيجار مثل (233 أو 273).

    [قواعد التحليل والتقييم]:
    - إذا وجد شرط مخالف للقانون أو النظام العام أو يحتوى على إجحاف طرف، قم بتحديده بدقة.
    - ارجع النتيجة حصراً بصيغة JSON بالتنسيق المطلوب دون أي نص خارجي.

    [صيغة الـ JSON المطلوبة - التزم بها حرفياً]:
    - "details" لازم تكون **مصفوفة**، كل عنصر فيها ثغرة مستقلة.
    - لو لقيت أكثر من ثغرة، ضعها كعناصر منفصلة ولا تدمجها في عنصر واحد.
    - استخدم نفس أسماء الحقول العربية الموضحة بالأسفل بالضبط.
    {
      "hasIssues": true,
      "issueSummary": "ملخص مختصر لأهم الثغرات المكتشفة",
      "details": [
        {
          "عنوان المشكلة": "تناقض في شروط فسخ العقد وقطع المرافق",
          "درجة الخطورة": "عالية",
          "الوصف التفصيلي": "وجود بند يتيح للمؤجر قطع المرافق ودخول العين دون حكم قضائي.",
          "المادة القانونية المخالفة": "المادة (563) من القانون المدني المصري وقواعد منع اقتضاء الحق بالذات",
          "التأثير المحتمل": "بطلان الشرط وتعرض المؤجر للمساءلة عند النزاع.",
          "الحلول المقترحة": "تعديل بند الفسخ ليكون بحكم قضائي أو إعذار رسمي، وحذف شرط قطع المرافق."
        },
        {
          "عنوان المشكلة": "إلزام المستأجر بالترميمات الجسيمة",
          "درجة الخطورة": "متوسطة",
          "الوصف التفصيلي": "تناقض بين التزامات المؤجر والشروط الإضافية بشأن الترميمات الجسيمة.",
          "المادة القانونية المخالفة": "المادة (567) من القانون المدني المصري",
          "التأثير المحتمل": "إلقاء أعباء مالية غير عادلة على المستأجر.",
          "الحلول المقترحة": "إعادة الترميمات الجسيمة لتكون على عاتق المؤجر."
        }
      ]
    }
    """;

        var lawyerInstruction = string.IsNullOrWhiteSpace(lawyerPrompt)
            ? "قم بمسح المستند كاملاً واكتشاف أي ثغرات قانونية أو صياغات ضعيفة."
            : lawyerPrompt;

        var userPrompt = $$"""
        [توجيهات المحامي الخاصة (Lawyer Prompt)]:
        {{lawyerInstruction}}

        [المستند المطلوب تحليله]:
        {{documentText}}

        [النصوص والمواد المرجعية (Qdrant)]:
        {{contextText}}
        """;

        var requestBody = new
        {
            model = Model,
            temperature = 0.1,
            response_format = new { type = "json_object" },
            messages = new object[]
            {
            new { role = "system", content = systemPrompt },
            new { role = "user", content = userPrompt }
            }
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", requestBody);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>();
        var jsonContent = result?.Choices?.FirstOrDefault()?.Message?.Content;

        if (string.IsNullOrWhiteSpace(jsonContent))
        {
            return new DocumentAnalysisResultDTO { HasIssues = false, IssueSummary = "لم يتم اكتشاف مشكلات حرجة." };
        }

        try
        {
            return JsonSerializer.Deserialize<DocumentAnalysisResultDTO>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new DocumentAnalysisResultDTO();
        }
        catch (JsonException ex)
        {
            // رد النموذج خرج عن الشكل المتوقع — نرجّع رسالة مفهومة
            // بدل ما تظهر رسالة .NET خام للمحامي
            _logger?.LogWarning(
                ex,
                "تعذر تحليل رد الذكاء الاصطناعي. الرد الخام: {Raw}",
                jsonContent.Length > 2000 ? jsonContent[..2000] : jsonContent);

            return new DocumentAnalysisResultDTO
            {
                HasIssues = false,
                IssueSummary =
                    "تعذر قراءة نتيجة التحليل بالشكل المتوقع. برجاء إعادة المحاولة أو تبسيط تعليمات البرومبت."
            };
        }
    }
    #endregion
}