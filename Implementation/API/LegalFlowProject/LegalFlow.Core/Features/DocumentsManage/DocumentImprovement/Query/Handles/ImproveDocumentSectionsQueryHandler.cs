using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Agent;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;
using LegalFlow.Infrastructure.AI.Constants;
using LegalFlow.Infrastructure.AI.Helpers;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Handles;

// lawyer use this handler to improve generate document
public class ImproveDocumentSectionsQueryHandler : ResponseHandler,
    IRequestHandler<ImproveDocumentSectionsQuery, Response<DocumentImprovementResponseDTO>>
{
    #region Fields
    private readonly IAIManager _aiManager;
    private readonly IMediator _mediator;
    private readonly IEmbedding _embedding;
    private const float Threshold = 0.45f;

    #endregion

    #region Constructors
    public ImproveDocumentSectionsQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IAIManager aiManager,
        IEmbedding embedding,
        IMediator mediator) : base(stringLocalizer)
    {
        _aiManager = aiManager;
        _embedding = embedding;
        _mediator = mediator;
    }
    #endregion

    #region Handle Functions

    public async Task<Response<DocumentImprovementResponseDTO>>
        Handle(ImproveDocumentSectionsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userId = (await _mediator.Send(new GetUserIdQuery(), cancellationToken)).Data;

            var sectionResults = await Task.WhenAll(
                request.Sections.Select(async section =>
                {
                    var fieldResults = await Task.WhenAll(
                        section.Fields.Select(async field =>
                        {
                            if (string.IsNullOrWhiteSpace(field.Value))
                            {
                                return new SectionImprovementResultDTO
                                {
                                    Key = field.Key,
                                    OriginalText = field.Value,
                                    SuggestedText = field.Value,
                                    SupportingChunks = new List<string>()
                                };
                            }

                            var analysisContext = new FieldAnalysisContext
                            {
                                SectionTitle = section.Title,
                                FieldLabel = PromptFieldNames.ToArabic(field.Key),
                                FieldValue = field.Value
                            };

                            // 1. تحديد النية بالـ Intent Agent
                            var intent = await ClassifyFieldIntentAsync(analysisContext, cancellationToken);

                            if (intent == LegalIntentType.Bypass)
                            {
                                return new SectionImprovementResultDTO
                                {
                                    Key = field.Key,
                                    OriginalText = field.Value,
                                    SuggestedText = field.Value,
                                    SupportingChunks = new List<string>()
                                };
                            }

                            // 2. البحث عن السند القانوني من Qdrant
                            List<string> supportingChunks = new List<string>();
                            if (intent != LegalIntentType.GeneralImprovement)
                            {
                                supportingChunks = await ExecuteQdrantSearchAsync(
                                    categroyId: request.CategroyId,
                                    sectionTitle: section.Title,
                                    fieldKey: field.Key,
                                    fieldValue: field.Value,
                                    userId: userId,
                                    topK: request.TopKPerSection);
                            }

                            // 3. التوجيه وتوليد التعديل القانوني
                            string systemDirective = intent switch
                            {
                                LegalIntentType.ContractualClause =>
                                    "أنت مستشار قانوني مالي وتعاقدي خبير. قم بمراجعة البند وتعديله ليصبح صريحاً ومحكماً وخالياً من الثغرات. " +
                                    "إذا احتوى النص على شرط باطل قانونياً أو مخالف للنظام العام (مثل قطع المرافق الجبري أو دخول العين المؤجرة دون إذن)، " +
                                    "قم بتصحيحه فوراً ليوافق القانون مع الحفاظ على حقوق الطرف المتضرر بالطرق النظامية والقضائية.",

                                LegalIntentType.LitigationAndDefenses =>
                                    "أنت محامٍ وشارح قضايا خبير. قم بإعادة صياغة الدفع أو الواقعة بأسلوب قضائي محكم.",

                                LegalIntentType.LegalArticlesAndLaw =>
                                    "قم بمطابقة المواد والنصوص مع القوانين والأنظمة المرفقة في Qdrant وتصحيح أي استشهاد خاطئ.",

                                _ => "قم بتحسين الصياغة وإصلاح الأخطاء اللغوية مع الحفاظ على المقصد القانوني."
                            };

                            var finalSuggestion = await _aiManager.LLModel.SuggestSectionImprovementAsync(
                                sectionTitle: PromptFieldNames.ToArabic(field.Key),
                                originalText: field.Value,
                                context: supportingChunks,
                                customDirective: systemDirective);

                            // 4. إرجاع النتيجة متضمنة السند القانوني
                            return new SectionImprovementResultDTO
                            {
                                Key = field.Key,
                                OriginalText = field.Value,
                                SuggestedText = finalSuggestion,
                                SupportingChunks = supportingChunks // السند القانوني المستخرج
                            };
                        }));

                    return new DocumentSectionImprovementDTO
                    {
                        Title = section.Title,
                        Fields = fieldResults.ToList()
                    };
                }));

            var response = new DocumentImprovementResponseDTO
            {
                Sections = sectionResults.ToList()
            };

            return Success(response, null, "Success");
        }
        catch (Exception ex)
        {
            return BadRequest<DocumentImprovementResponseDTO>(ex.Message);
        }
    }

    #endregion

    #region Helpers

    public async Task<LegalIntentType> ClassifyFieldIntentAsync(FieldAnalysisContext context, CancellationToken cancellationToken = default)
    {
        // Bypass سريع للحقول القصيرة جداً
        if (string.IsNullOrWhiteSpace(context.FieldValue) || context.FieldValue.Length < 10)
        {
            return LegalIntentType.Bypass;
        }

        string prompt = $@"
أنت محدد نوايا قانوني (Legal Intent Classifier). 
قم بتحليل النص المدخل بناءً على سياق القسم واسم الحقل واختر الفئة القانونية الدقيقة.

[سياق القسم الحركي]:
- اسم القسم: {context.SectionTitle}
- اسم الحقل: {context.FieldLabel}

[النص المدخل]:
""{context.FieldValue}""

اختر فئة واحدة فقط من الفئات التالية بناءً على معنى النص ومقصده:
1. Bypass: إذا كان النص يحتوي على بيانات شخصية، أرقام (هوية/قضية)، تواريخ، أسماء أطراف، أو عناوين فقط.
2. ContractualClause: إذا كان النص يمثل شرطاً عقدياً، بند التزام، جزاء مالياً، أو أحكام إيجار/عمل.
3. LitigationAndDefenses: إذا كان النص يمثل دفوعاً قانونية، وقائع دعوى، أسباب اعتراض، أو طلبات ختامية للمحكمة.
4. LegalArticlesAndLaw: إذا كان النص يستشهد بمواد قانونية، أنظمة، أو سوابق وأحكام قضائية.
5. GeneralImprovement: إذا كان نصاً وصفياً عاماً لا ينطبق عليه ما سبق.

أرجع النتيجة بصيغة JSON فقط: {{ ""intent"": ""اسم_الفئة"" }}";

        try
        {
            var response = await _aiManager.LLModel.GetStructuredClassificationAsync(prompt);
            return Enum.TryParse<LegalIntentType>(response.Intent, true, out var result)
                ? result
                : LegalIntentType.GeneralImprovement;
        }
        catch
        {
            return LegalIntentType.GeneralImprovement;
        }
    }

    private async Task<List<string>> ExecuteQdrantSearchAsync(
     Guid categroyId,
     string sectionTitle,
     string fieldKey,
     string fieldValue,
     Guid userId,
     int topK)
    {
        var cleanValue = _aiManager.TextCleaner.Clean(fieldValue);

        var retrievalQuery = $"""
    نوع المستند: {sectionTitle}
    اسم الحقل: {PromptFieldNames.ToArabic(fieldKey)}
    القيمة الحالية: {cleanValue}
    """;

        var vector = await _embedding.GetEmbeddingsAsync(retrievalQuery);

        // تحويل الـ GUIDs إلى ToLower() لضمان تطابق النص مع Payload الخاص بـ Qdrant
        var stringCategoryId = categroyId.ToString().ToLower();
        var stringUserId = userId.ToString().ToLower();

        var searches = new List<CollectionSearchDTO>();

        // 1. إضافة كولكشن Admin (بحث عام متاح للجميع)
        if (categroyId != Guid.Empty)
        {
            searches.Add(new CollectionSearchDTO
            {
                CollectionName = QdrantCollections.Admin,
                Filter = QdrantFilterBuilder.Build(new List<FilterItemDTO>
            {
                new() { Key = PayloadKeys.CategroyId, Value = stringCategoryId }
            })
            });
        }
        else
        {
            // في حال عدم وجود CategoryId ابحث في Admin بدون فلتر
            searches.Add(new CollectionSearchDTO
            {
                CollectionName = QdrantCollections.Admin
            });
        }

        // 2. إضافة كولكشن Lawyer (ملفات المحامي الخاصة)
        if (userId != Guid.Empty)
        {
            var lawyerFilters = new List<FilterItemDTO>
        {
            new() { Key = PayloadKeys.LawyerId, Value = stringUserId }
        };

            if (categroyId != Guid.Empty)
            {
                lawyerFilters.Add(new() { Key = PayloadKeys.CategroyId, Value = stringCategoryId });
            }

            searches.Add(new CollectionSearchDTO
            {
                CollectionName = QdrantCollections.Lawyer,
                Filter = QdrantFilterBuilder.Build(lawyerFilters)
            });
        }

        var searchRequest = new SearchRequestDTO
        {
            Vector = vector,
            TopKPerSection = topK,
            Collections = searches
        };

        // تنفيذ البحث في الكولكشنز
        var searchResult = await _aiManager.QdrantIndexer.SearchAsync(searchRequest);

        if (searchResult == null || !searchResult.Any())
        {
            return new List<string>();
        }

        // إرجاع الأسانيد القانونية مرتبة حسب التشابه (Score)
        return searchResult
            .Where(x => x.Score >= Threshold) // خفض قيمة Threshold إلى 0.5 إذا كانت ترجع فارغة
            .OrderByDescending(x => x.Score)
            .Select(x => x.Text)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct()
            .Take(topK)
            .ToList();
    }
    #endregion



}
