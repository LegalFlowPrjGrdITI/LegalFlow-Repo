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
            .Include(c => c.Sessions)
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

        // المحكمة — المحامي بيدوّر باسمها كتير
        if (caseEntity.Court is not null)
        {
            textBuilder.AppendLine($"المحكمة: {caseEntity.Court.Name}");

            if (!string.IsNullOrWhiteSpace(caseEntity.Court.Location))
                textBuilder.AppendLine($"مقر المحكمة: {caseEntity.Court.Location}");
        }

        if (!string.IsNullOrWhiteSpace(caseEntity.RiskLevel))
            textBuilder.AppendLine($"مستوى الخطورة: {caseEntity.RiskLevel}");

        textBuilder.AppendLine($"حالة القضية: {caseEntity.Status}");

        if (caseEntity.Claims.Any())
        {
            foreach (var claim in caseEntity.Claims)
            {
                textBuilder.AppendLine($"موضوع الطلب: {claim.Subject}");

                if (!string.IsNullOrWhiteSpace(claim.Facts))
                    textBuilder.AppendLine($"وقائع الطلب: {claim.Facts}");

                if (!string.IsNullOrWhiteSpace(claim.Requests))
                    textBuilder.AppendLine($"تفاصيل الطلبات: {claim.Requests}");
            }
        }

        if (caseEntity.CaseParties.Any())
        {
            var partiesText = string.Join(" - ", caseEntity.CaseParties.Select(p => $"{p.Name} ({p.Role})"));
            textBuilder.AppendLine($"الأطراف: {partiesText}");
        }

        // الجلسات — المحامي بيكتب فيها اسم القاضي والدائرة والملاحظات
        foreach (var session in caseEntity.Sessions.OrderBy(s => s.Date))
        {
            textBuilder.AppendLine($"جلسة رقم {session.Number} بتاريخ {session.Date:yyyy-MM-dd}: {session.Title}");

            if (!string.IsNullOrWhiteSpace(session.Location))
                textBuilder.AppendLine($"مكان الجلسة: {session.Location}");

            if (!string.IsNullOrWhiteSpace(session.Notes))
                textBuilder.AppendLine($"ملاحظات الجلسة: {session.Notes}");
        }

        var fullContent = textBuilder.ToString().Trim();

        // 3. Generate Vector Embedding using OpenAI/Embedding Service
        var vector = await _aIManager.Embedding.GetEmbeddingsAsync(fullContent);

        // 4. Prepare PointStruct for Qdrant
        // ID ثابت = ID القضية، عشان إعادة الفهرسة تستبدل النقطة القديمة بدل ما تكرّرها
        var pointId = caseEntity.Id;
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