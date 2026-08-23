using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;
using Microsoft.Extensions.Logging;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Handlers;

public class ReindexMyDataCommandHandler : ResponseHandler,
    IRequestHandler<ReindexMyDataCommand, Response<string>>
{
    private readonly AppDbContext _context;
    private readonly IMediator _mediator;
    private readonly ILogger<ReindexMyDataCommandHandler> _logger;

    public ReindexMyDataCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        AppDbContext context,
        IMediator mediator,
        ILogger<ReindexMyDataCommandHandler> logger) : base(stringLocalizer)
    {
        _context = context;
        _mediator = mediator;
        _logger = logger;
    }

    public async Task<Response<string>> Handle(
        ReindexMyDataCommand request,
        CancellationToken cancellationToken)
    {
        var userId = (await _mediator.Send(new GetUserIdQuery(), cancellationToken)).Data;

        if (userId == Guid.Empty)
            return Unauthorized<string>();

        var caseIds = await _context.Cases
            .AsNoTracking()
            .Where(c => c.CreatedByUserId == userId)
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);

        var documentIds = await _context.Documents
            .AsNoTracking()
            .Where(d => d.CreatedByUserId == userId)
            .Select(d => d.Id)
            .ToListAsync(cancellationToken);

        // بنشغلها كـ background jobs عشان الطلب ميستناش الفهرسة كلها
        foreach (var caseId in caseIds)
        {
            BackgroundJob.Enqueue<IMediator>(m =>
                m.Send(new IndexCaseCommand(caseId, userId), CancellationToken.None));
        }

        foreach (var documentId in documentIds)
        {
            BackgroundJob.Enqueue<IMediator>(m =>
                m.Send(new IndexDocumentCommand(documentId, userId), CancellationToken.None));
        }

        _logger.LogInformation(
            "تم جدولة إعادة فهرسة {CaseCount} قضية و {DocCount} مستند للمستخدم {UserId}.",
            caseIds.Count, documentIds.Count, userId);

        return Success(
            $"{caseIds.Count}/{documentIds.Count}",
            message: $"جاري إعادة فهرسة {caseIds.Count} قضية و {documentIds.Count} مستند. " +
                     "الفهرسة بتشتغل في الخلفية وممكن تاخد دقايق.");
    }
}
