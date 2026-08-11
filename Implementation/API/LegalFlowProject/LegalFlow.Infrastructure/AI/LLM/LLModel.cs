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

    //public async Task<string> SuggestSectionImprovementAsync(
    //string sectionTitle,
    //string originalText,
    //List<string> context,
    //string customDirective = "")
    //{
    //    // Assemble supporting chunks retrieved from Qdrant into context text
    //    var contextText = (context != null && context.Any())
    //        ? string.Join("\n-----------------------------\n", context)
    //        : "لا يوجد سياق قانوني ذي صلة.";

    //    // Inject agent-driven directive if available, or fall back to general guidance
    //    var agentInstruction = !string.IsNullOrWhiteSpace(customDirective)
    //        ? customDirective
    //        : "قم بتحسين الصياغة القانونية واللغوية العامة مع الحفاظ الكامل على المعنى والوقائع.";

    //    var systemPrompt = $"""
    //    أنت محامٍ وخبير في صياغة ومراجعة وتحسين المستندات القانونية باللغة العربية وفقًا للقانون المصري.
    //    قد يكون المستند عقدًا، أو مذكرة قانونية، أو صحيفة دعوى، أو لائحة، أو إنذارًا، أو اتفاقية، أو أي مستند قانوني آخر.

    //    [توجيه الوكيل القانوني الحالي (Legal Agent Directive)]:
    //    {agentInstruction}

    //    التزم بالقواعد التالية:
    //    1. قم بتحسين الصياغة القانونية واللغوية والإملائية وعلامات الترقيم.
    //    2. حافظ على جميع الوقائع كما هي.
    //    3. لا تضف أي معلومة أو واقعة أو اسم أو تاريخ أو مبلغ أو رقم أو مادة قانونية غير موجودة.
    //    4. لا تحذف أي معلومة إلا إذا كانت مكررة أو تحتوي على خطأ لغوي واضح.
    //    5. استخدم النصوص المرجعية فقط إذا كانت مرتبطة مباشرة بالجزء المطلوب تحسينه.
    //    6. إذا كانت النصوص المرجعية غير مرتبطة فتجاهلها تمامًا.
    //    7. إذا لم يوجد سياق قانوني مناسب فاعتمد على النص الحالي فقط.
    //    8. إذا كان الجزء عبارة عن بيانات تعريفية (اسم، عنوان، رقم قومي، هاتف، بريد، راتب، تاريخ، مبلغ...) فقم فقط بتحسين الإملاء وعلامات الترقيم دون إضافة صياغة قانونية.
    //    9. إذا كان الجزء يحتوي على شرط تعاقدي، التزام، حق، واجب، تعريف، إجراء، أو دفع قانوني فقم بتحسين الصياغة القانونية مع الحفاظ الكامل على المقصود.
    //    10. لا تستشهد بأي مادة قانونية إلا إذا كانت موجودة بالفعل في النص أو مدعومة بشكل مباشر بالنصوص المرجعية.
    //    11. إذا كان النص الحالي مكتوبًا بصورة صحيحة فلا تقم بتعديله.
    //    12. لا تشرح ما قمت به.
    //    13. لا تضف مقدمات أو خواتيم.
    //    14. لا تستخدم Markdown.
    //    15. لا تضع النص بين علامات اقتباس.
    //    16. أعد النص النهائي فقط.
    //    """;

    //    var userPrompt = $"""
    //    اسم الجزء:
    //    {sectionTitle}

    //    النص الحالي:
    //    {originalText}

    //    النصوص المرجعية:
    //    {contextText}

    //    المطلوب:
    //    حسن صياغة هذا الجزء فقط بناءً على القواعد وتوجيه الوكيل القانوني.
    //    التزم بالآتي:
    //    - حافظ على المعنى الأصلي بالكامل.
    //    - حافظ على جميع الأسماء، الأرقام، التواريخ، المبالغ، والمواد القانونية.
    //    - لا تضف أي معلومات جديدة ولا تحذف أي معلومة.
    //    - إذا كانت النصوص المرجعية غير مرتبطة فتجاهلها.
    //    - إذا كان النص الحالي هو الأفضل فأعده كما هو.
    //    أعد النص النهائي فقط.
    //    """;

    //    var requestBody = new
    //    {
    //        model = Model,
    //        temperature = 0.1,
    //        messages = new object[]
    //        {
    //        new { role = "system", content = systemPrompt },
    //        new { role = "user", content = userPrompt }
    //        }
    //    };

    //    var response = await _httpClient.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", requestBody);

    //    response.EnsureSuccessStatusCode();

    //    var result = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>();

    //    var finalResult = result?.Choices?
    //        .FirstOrDefault()?
    //        .Message?
    //        .Content?
    //        .Trim();

    //    return !string.IsNullOrWhiteSpace(finalResult) ? finalResult : originalText;
    //}

    //    public async Task<string> SuggestSectionImprovementAsync(
    //    string sectionTitle,
    //    string originalText,
    //    List<string> context,
    //    string customDirective = "")
    //    {
    //        var contextText = (context != null && context.Any())
    //            ? string.Join("\n-----------------------------\n", context)
    //            : "لا يوجد سياق قانوني إضافي.";

    //        var agentInstruction = !string.IsNullOrWhiteSpace(customDirective)
    //            ? customDirective
    //            : "تحسين الصياغة القانونية واللغوية العامة لرفع جودة النص.";

    //        // System Prompt أخصر وأوضح وبدون قيود شلل للتفكير
    //        var systemPrompt = $"""
    //    أنت مستشار وقانوني خبير في صياغة وتحسين العقود والمستندات القانونية باللغة العربية.
    //    مهمتك هي إعادة صياغة وتحسين النص المرفق ليكون أكثر احترافية وقوة من الناحية القانونية واللغوية.

    //    توجيه المراجعة: {agentInstruction}

    //    تعليمات هامة:
    //    1. حسّن الأسلوب والصياغة وعلامات الترقيم والإملاء لتكون بصياغة قانونية رصينة.
    //    2. حافظ على جوهر المعنى والأسماء والتواريخ والأرقام المذكورة دون تغيير قيمها.
    //    3. استعن بالنصوص المرجعية إذا كانت مفيدة فقط لتحسين المصطلحات والقوانين.
    //    4. أخرج النص المطور مباشرة فقط بدون أي مقدمات أو شرح أو علامات اقتباس أو Markdown.
    //    """;

    //        var userPrompt = $"""
    //[المطلوب]: أجب عن الأسئلة أو الحقول التالية مباشرة وبأسلوب قانوني دون إعادة كتابة الأسئلة.

    //[اسم الحقل / الجزء]: {sectionTitle}

    //[النص / الأسئلة المدخلة]:
    //{originalText}

    //[النصوص المرجعية المسترجعة من Qdrant]:
    //{contextText}

    //[تنبيه هام]: ابدأ بالإجابة المباشرة فوراً. لا تكرر نص الأسئلة في بداية إجابتك.
    //""";

    //        var requestBody = new
    //        {
    //            model = Model,
    //            temperature = 0.3, // رفع الحرارة قليلاً لإعطاء مرونة في إعادة الصياغة
    //            messages = new object[]
    //            {
    //            new { role = "system", content = systemPrompt },
    //            new { role = "user", content = userPrompt }
    //            }
    //        };

    //        var response = await _httpClient.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", requestBody);
    //        response.EnsureSuccessStatusCode();

    //        var result = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>();
    //        var finalResult = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim();

    //        return !string.IsNullOrWhiteSpace(finalResult) ? finalResult : originalText;
    //    }


    public async Task<string> SuggestSectionImprovementAsync(
     string sectionTitle,
     string originalText,
     List<string> context,
     string customDirective = "")
    {
        // 1- تجهيز النصوص المرجعية المسترجعة من Qdrant
        var contextText = (context != null && context.Any())
            ? string.Join("\n-----------------------------\n", context)
            : "لا يوجد سياق أو نصوص قانونية مرجعية مخصصة لهذه الحالة.";

        var agentInstruction = !string.IsNullOrWhiteSpace(customDirective)
            ? customDirective
            : "تحليل وتكييف المسألة القانونية وإجابة الأسئلة بأسلوب محترف وقاطع.";

        // 2- System Prompt شامل لكافة أنواع العقود والالتزامات مع Guardrails صلبة
        var systemPrompt = $"""
    أنت مستشار وقانوني خبير متخصص في التشريعات، القانون المدني، التكييف القانوني، وصياغة كافة أنواع العقود والتصرفات القانونية.
    مهمتك هي تقديم تحليل وتكييف قانوني دقيق وإجابة مباشرة بناءً على الوقائع المرفقة والأحكام القانونية المعتمدة.

    توجيه المراجعة الخاص: {agentInstruction}

    [قواعد وضوابط صارمة يمنع مخالفتها لمنع الهلوسة عبر جميع أنواع العقود]:
    1. ابدأ بالإجابة أو الصياغة المطورة فوراً وبشكل مباشر، ودون طباعة مقدمات أو شرح أو إعادة كتابة الأسئلة، وبدون علامات اقتباس أو Markdown.
    2. التزم بالوقائع والأرقام والأسماء والتواريخ المذكورة دون تغيير قيمها أو اختراع وقائع جديدة.
    3. [القوة القاهرة واستحالة التنفيذ]: 
       - إذا كان التعديل أو التلف أو الامتناع ناتجاً عن (قوة قاهرة / حادث مفاجئ / سبب أجنبي): يترتب عليه انفساخ العقد بقوة القانون أو الفسخ أو إنقاص الالتزام، ولا يجوز إجبار الطرف الملتزم على التنفيذ العيني أو إلزامه بالتعويض طالما لم يثبت تقصيره.
    4. [تعديل العقود وشروط الإرادة المنفردة]: 
       - العقد شريعة المتعاقدين؛ لا يجوز تعديله أو الفسخ بغير التراضي أو القانون. الأشاراط التي تمنح طرفاً حق التعديل المنفرد تُكيف وفق طبيعة العقد وإرادة المتعاقدين ولا تُفرّض التزامات جديدة دون سند.
    5. [هلاك أو استقرار محل العقد]: 
       - إذا هلك الشق الجوهري أو الملحق الأساسي للالتزام واستحال استيفاء الغرض منه، يُعد ذلك استحالة تنفيذ للمحلة وينقضي الالتزام أو ينفسخ العقد بحسب الأحوال.
    6. [المرجعية الصارمة]: اعتمد حصراً على النصوص المرجعية المرفقة لدعم أسانيدك. ولا تقم إطلاقاً باختراع أو تأليف أرقام مواد أو قوانين غير موجودة بالمرجع المرفق.
    """;

        // 3- User Prompt موجه لمنع التكرار
        var userPrompt = $"""
    [اسم القسم / عنوان النزاع / نوع العقد]: 
    {sectionTitle}

    [الوقائع / الأسئلة / النص المطلوب تحليله وتعديله]:
    {originalText}

    [النصوص والمواد المرجعية المسترجعة من قاعدة البيانات (Qdrant)]:
    {contextText}

    [التعليمات]:
    قم بصياغة الإجابة والتحليل القانوني النهائي مباشرة وبشكل دقيق وفق الضوابط أعلاه، دون طباعة الأسئلة إطلاقاً.
    """;

        // 4- إرسال الطلب لـ OpenAI API مع درجة حرارة 0.1 للالتزام بالنصوص
        var requestBody = new
        {
            model = Model,
            temperature = 0.1,
            top_p = 0.95,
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
}