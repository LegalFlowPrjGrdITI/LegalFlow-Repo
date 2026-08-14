using global::LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;
using global::LegalFlow.Infrastructure.AI.Constants;
using Microsoft.Extensions.Logging;
using Qdrant.Client;
using Qdrant.Client.Grpc;
namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Handlers;


public class IndexCaseCommandHandler : ResponseHandler, IRequestHandler<IndexCaseCommand, Response<bool>>
{
    private readonly AppDbContext _context;
    private readonly IMediator _mediator;
    private readonly IAIManager _aIManager;
    private readonly QdrantClient _qdrantClient;
    private readonly ILogger<IndexCaseCommandHandler> _logger;

    public IndexCaseCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        AppDbContext context,
        IMediator mediator,
        QdrantClient qdrantClient,
        ILogger<IndexCaseCommandHandler> logger,
        IAIManager aIManager) : base(stringLocalizer)
    {
        _context = context;
        _mediator = mediator;
        _qdrantClient = qdrantClient;
        _logger = logger;
        _aIManager = aIManager;
    }

    public async Task<Response<bool>> Handle(IndexCaseCommand request, CancellationToken cancellationToken)
    {

        var UserId = request.UserId;
        //var UserId = (await _mediator.Send(new GetUserIdQuery())).Data;


        // 1. Fetch case details along with related entities
        var caseEntity = await _context.Cases
            .Include(c => c.Court)
            .Include(c => c.Claims)
            .Include(c => c.CaseParties)
            .FirstOrDefaultAsync(c => c.Id == request.CaseId && c.CreatedByUserId == UserId, cancellationToken);

        if (caseEntity is null)
        {
            _logger.LogWarning("Case not found or unauthorized for Indexing: {CaseId}", request.CaseId);
            return NotFound<bool>("القضية غير موجودة");
        }

        // 2. Build structured text payload for vector embedding
        var textBuilder = new StringBuilder();
        textBuilder.AppendLine($"عنوان القضية: {caseEntity.Title}");
        textBuilder.AppendLine($"رقم القضية: {caseEntity.Number}");
        textBuilder.AppendLine($"نوع القضية: {caseEntity.Type}");

        if (!string.IsNullOrWhiteSpace(caseEntity.Description))
            textBuilder.AppendLine($"الوصف والوقائع: {caseEntity.Description}");

        if (!string.IsNullOrWhiteSpace(caseEntity.Notes))
            textBuilder.AppendLine($"ملاحظات: {caseEntity.Notes}");

        if (caseEntity.Claims.Any())
        {
            var claimsText = string.Join(" - ", caseEntity.Claims.Select(c => c.Subject));
            textBuilder.AppendLine($"الطلبات: {claimsText}");
        }

        if (caseEntity.CaseParties.Any())
        {
            var partiesText = string.Join(" - ", caseEntity.CaseParties.Select(p => $"{p.Name} ({p.Role})"));
            textBuilder.AppendLine($"الأطراف: {partiesText}");
        }

        var fullContent = textBuilder.ToString().Trim();

        // 3. Generate Vector Embedding using OpenAI/Embedding Service
        var vector = await _aIManager.Embedding.GetEmbeddingsAsync(fullContent);

        // 4. Prepare PointStruct for Qdrant
        var pointId = Guid.NewGuid(); // Or deterministic Point ID mapped to Case ID
        var point = new PointStruct
        {
            Id = pointId,
            Vectors = vector,
            Payload =
            {
                [PayloadKeys.CaseId] = caseEntity.Id.ToString(),
                [PayloadKeys.LawyerId] = UserId.ToString(),
                [PayloadKeys.TextType] = "CaseSummary",
                [PayloadKeys.TextContent] = fullContent,
                [PayloadKeys.Title] = caseEntity.Title
            }
        };

        // 5. Upsert point into "LawyerAndClient" Collection
        await _qdrantClient.UpsertAsync(
            collectionName: "lawyer-client-documents",
            points: new[] { point },
            cancellationToken: cancellationToken
        );

        _logger.LogInformation("Case indexed successfully in Qdrant. CaseId: {CaseId}", caseEntity.Id);
        return Success(true, "تم إدراج القضية في محرك البحث بنجاح");
    }
}