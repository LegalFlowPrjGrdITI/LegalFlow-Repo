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
    //public async Task<Response<DocumentImprovementResponseDTO>> Handle(ImproveDocumentSectionsQuery request, CancellationToken cancellationToken)
    //{
    //    try
    //    {
    //        var userId = await _mediator.Send(new GetUserIdQuery());

    //        var qdrantFilter = QdrantFilterBuilder.Build(request.Filters);

    //        var sectionResults = await Task.WhenAll(
    //            request.Sections.Select(async section =>
    //            {
    //                var fieldResults = await Task.WhenAll(
    //                    section.Fields.Select(async field =>
    //                    {
    //                        if (string.IsNullOrWhiteSpace(field.Value))
    //                        {
    //                            return new SectionImprovementResultDTO
    //                            {
    //                                Key = field.Key,
    //                                OriginalText = field.Value,
    //                                SuggestedText = field.Value,
    //                                SupportingChunks = new List<string>()
    //                            };
    //                        }

    //                        if (RagBypassFields.SimpleFields.Contains(field.Key))
    //                        {
    //                            var suggestionField =
    //                                await _aiManager.LLModel.SuggestSectionImprovementAsync(
    //                                    sectionTitle: PromptFieldNames.ToArabic(field.Key),
    //                                    originalText: field.Value,
    //                                    context: []);

    //                            return new SectionImprovementResultDTO
    //                            {
    //                                Key = field.Key,
    //                                OriginalText = field.Value,
    //                                SuggestedText = suggestionField,
    //                                SupportingChunks = []
    //                            };
    //                        }


    //                        // Clean text
    //                        var cleanValue = _aiManager.TextCleaner.Clean(field.Value);

    //                        //retrievalQuery
    //                        var retrievalQuery = $"""
    //                            نوع المستند:
    //                            {section.Title}

    //                            اسم الحقل:
    //                            {PromptFieldNames.ToArabic(field.Key)}

    //                            القيمة الحالية:
    //                            {cleanValue}
    //                            """;


    //                        // Embedding
    //                        var vector = await _embedding.GetEmbeddingsAsync(retrievalQuery);

    //                        // Vector Search
    //                        var searches = new List<CollectionSearchDTO>{
    //                            new()
    //                            {
    //                                CollectionName = QdrantCollections.Admin,
    //                                Filter = null
    //                            },
    //                            new()
    //                            {
    //                                CollectionName = QdrantCollections.Lawyer,
    //                                Filter = QdrantFilterBuilder.Build(new List<FilterItemDTO>
    //                                {
    //                                    new()
    //                                    {
    //                                        Key = PayloadKeys.LawyerId,
    //                                        Value = userId.ToString()
    //                                    }
    //                                })
    //                            }
    //                        };

    //                        var searchRequest = new SearchRequestDTO
    //                        {
    //                            Vector = vector,
    //                            TopKPerSection = request.TopKPerSection,
    //                            Collections = searches
    //                        };

    //                        var searchResult = await _aiManager
    //                        .QdrantIndexer
    //                        .SearchAsync(searchRequest);

    //                        var contextChunks = searchResult
    //                            .Where(x => x.Score >= Threshold)
    //                            .OrderByDescending(x => x.Score)
    //                            .Select(x => x.Text)
    //                            .Distinct()
    //                            .Take(5)
    //                            .ToList();

    //                        // LLM Improvement
    //                        var suggestion =
    //                           await _aiManager.LLModel
    //                           .SuggestSectionImprovementAsync(
    //                               sectionTitle: PromptFieldNames.ToArabic(field.Key),
    //                               originalText: field.Value,
    //                              context: contextChunks.Any()
    //                              ? contextChunks : []);


    //                        return new SectionImprovementResultDTO
    //                        {
    //                            Key = field.Key,
    //                            OriginalText = field.Value,
    //                            SuggestedText = suggestion,
    //                            SupportingChunks = contextChunks
    //                        };
    //                    }));

    //                return new DocumentSectionImprovementDTO
    //                {
    //                    Title = section.Title,
    //                    Fields = fieldResults.ToList()
    //                };
    //            }));

    //        var response = new DocumentImprovementResponseDTO
    //        {
    //            Sections = sectionResults.ToList()
    //        };

    //        return Success(response, null, "Success");

    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest<DocumentImprovementResponseDTO>(ex.Message);

    //        throw;
    //    }
    //}


    public async Task<Response<DocumentImprovementResponseDTO>> Handle(ImproveDocumentSectionsQuery request, CancellationToken cancellationToken)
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
                            // 1. التعامل مع الحقول الفارغة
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

                            // 2. [Legal Agent Step]: تحديد المسار والعملية المطلوب تنفيذها
                            var agentDecision = DetermineAgentAction(field.Key, field.Value);

                            List<string> supportingChunks = new List<string>();

                            // 3. تنفيذ المسارات بناءً على قرارات الـ Agent (Branching)
                            switch (agentDecision.ActionType)
                            {
                                case AgentActionType.Bypass:
                                    // مسار البيانات البسيطة (أسماء، تواريخ...)
                                    var simpleSuggestion = await _aiManager.LLModel.SuggestSectionImprovementAsync(
                                        sectionTitle: PromptFieldNames.ToArabic(field.Key),
                                        originalText: field.Value,
                                        context: []);

                                    return new SectionImprovementResultDTO
                                    {
                                        Key = field.Key,
                                        OriginalText = field.Value,
                                        SuggestedText = simpleSuggestion,
                                        SupportingChunks = []
                                    };

                                case AgentActionType.SearchLaws:
                                case AgentActionType.AnalyzeContract:
                                case AgentActionType.AnalyzeRequest:
                                    // تنفيذ البحث في Qdrant عند الحاجة للسياق القانوني
                                    supportingChunks = await ExecuteQdrantSearchAsync(
                                        categroyId: request.CategroyId,
                                        sectionTitle: section.Title,
                                        fieldKey: field.Key,
                                        fieldValue: field.Value,
                                        userId: userId,
                                        topK: request.TopKPerSection);
                                    break;
                            }

                            // 4. [Legal Reasoning & Lawyer Response Step]: دمج السياق والتحليل القانوني النهائي
                            var finalSuggestion = await ExecuteLegalReasoningAsync(
                                sectionTitle: PromptFieldNames.ToArabic(field.Key),
                                originalText: field.Value,
                                contextChunks: supportingChunks,
                                actionType: agentDecision.ActionType);

                            return new SectionImprovementResultDTO
                            {
                                Key = field.Key,
                                OriginalText = field.Value,
                                SuggestedText = finalSuggestion,
                                SupportingChunks = supportingChunks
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

    #region Helpers : 
    private AgentDecision DetermineAgentAction(string fieldKey, string fieldValue)
    {
        // Fast path: الحقول البسيطة
        if (RagBypassFields.SimpleFields.Contains(fieldKey))
        {
            return new AgentDecision { ActionType = AgentActionType.Bypass };
        }

        // تحليل نوع النص لتوجيهه للمسار المناسب
        if (fieldKey.Contains("Contract", StringComparison.OrdinalIgnoreCase) ||
            fieldKey.Contains("Clause", StringComparison.OrdinalIgnoreCase))
        {
            return new AgentDecision { ActionType = AgentActionType.AnalyzeContract };
        }

        if (fieldKey.Contains("Law", StringComparison.OrdinalIgnoreCase) ||
            fieldKey.Contains("Article", StringComparison.OrdinalIgnoreCase))
        {
            return new AgentDecision { ActionType = AgentActionType.SearchLaws };
        }

        return new AgentDecision { ActionType = AgentActionType.AnalyzeRequest };
    }


    //4. دالة البحث في Qdrant(Search Laws / Vector Search)
    private async Task<List<string>> ExecuteQdrantSearchAsync(Guid categroyId,
        string sectionTitle, string fieldKey, string fieldValue, Guid userId, int topK)
    {
        var cleanValue = _aiManager.TextCleaner.Clean(fieldValue);

        var retrievalQuery = $"""
        نوع المستند: {sectionTitle}
        اسم الحقل: {PromptFieldNames.ToArabic(fieldKey)}
        القيمة الحالية: {cleanValue}
        """;

        var vector = await _embedding.GetEmbeddingsAsync(retrievalQuery);


        var searches = new List<CollectionSearchDTO>
        {
            new()
            {
                CollectionName = QdrantCollections.Admin,
                Filter = QdrantFilterBuilder.Build(new List<FilterItemDTO>
                {
                    new() { Key = PayloadKeys.CategroyId, Value = categroyId.ToString() }
                })
            },
            new()
            {
                CollectionName = QdrantCollections.Lawyer,
                Filter = QdrantFilterBuilder.Build(new List<FilterItemDTO>
                {
                    new() { Key = PayloadKeys.LawyerId, Value = userId.ToString() },
                    new() { Key = PayloadKeys.CategroyId, Value = categroyId.ToString() }
                })
            }
        };

        var searchRequest = new SearchRequestDTO
        {
            Vector = vector,
            TopKPerSection = topK,
            Collections = searches
        };

        var searchResult = await _aiManager.QdrantIndexer.SearchAsync(searchRequest);

        return searchResult
            .Where(x => x.Score >= Threshold)
            .OrderByDescending(x => x.Score)
            .Select(x => x.Text)
            .Distinct()
            .Take(5)
            .ToList();
    }

    //5. مرحلة التفكير والتحليل القانوني (Legal Reasoning Engine)
    private async Task<string> ExecuteLegalReasoningAsync(
    string sectionTitle,
    string originalText,
    List<string> contextChunks,
    AgentActionType actionType)
    {
        // تخصيص التوجيه للـ LLM بناءً على قرار الـ Agent
        string systemDirective = actionType switch
        {
            AgentActionType.AnalyzeContract => "ركز على مراجعة الشروط التعاقدية والتأكد من عدم وجود ثغرات قانونية وتنسيق الالتزامات.",
            AgentActionType.SearchLaws => "قم بمطابقة النص مع القوانين المرفقة في النصوص المرجعية وتصحيح أي استشهاد قانوني.",
            _ => "قم بتحسين الصياغة القانونية واللغوية العامة مع الحفاظ على المعنى تماماً."
        };

        return await _aiManager.LLModel.SuggestSectionImprovementAsync(
            sectionTitle: sectionTitle,
            originalText: originalText,
            context: contextChunks,
            customDirective: systemDirective);
    }
    #endregion



}
