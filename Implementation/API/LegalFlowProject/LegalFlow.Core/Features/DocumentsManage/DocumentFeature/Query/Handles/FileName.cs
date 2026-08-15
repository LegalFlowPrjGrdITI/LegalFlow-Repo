using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Query.Models;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Query.Handles;


public class GetDocumentFileQueryHandler : ResponseHandler,
    IRequestHandler<GetDocumentFileQuery, Response<(byte[] FileBytes, string ContentType, string FileName)>>
{
    private readonly AppDbContext _context;
    private readonly IMediator _mediator;

    public GetDocumentFileQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        AppDbContext context,
        IMediator mediator) : base(stringLocalizer)
    {
        _context = context;
        _mediator = mediator;
    }

    public async Task<Response<(byte[] FileBytes, string ContentType, string FileName)>> Handle(
        GetDocumentFileQuery request,
        CancellationToken cancellationToken)
    {
        // 1. التحقق من هؤية المستخدم (Multi-Tenancy)
        var userId = (await _mediator.Send(new GetUserIdQuery(), cancellationToken)).Data;

        // 2. البحث عن بيانات الملف في قاعدة البيانات
        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == request.DocumentId && d.CreatedByUserId == userId, cancellationToken);

        if (document == null)
            return NotFound<(byte[], string, string)>("المستند غير موجود أو ليس لديك صلاحية للوصول إليه");

        if (string.IsNullOrEmpty(document.FilePath) || !File.Exists(document.FilePath))
            return NotFound<(byte[], string, string)>("ملف المستند غير موجود على السيرفر");

        try
        {
            // 3. قراءة الملف من الـ File System
            var fileBytes = await File.ReadAllBytesAsync(document.FilePath, cancellationToken);
            var contentType = document.ContentType ?? "application/octet-stream";
            var fileName = document.FileName ?? "document";

            return Success((fileBytes, contentType, fileName), "تم جلب الملف بنجاح");
        }
        catch (Exception ex)
        {
            return BadRequest<(byte[], string, string)>("حدث خطأ أثناء تحميل الملف");
        }
    }
}