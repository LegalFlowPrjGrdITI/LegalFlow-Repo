namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Query.Models;

public class GetDocumentFileQuery : IRequest<Response<(byte[] FileBytes, string ContentType, string FileName)>>
{
    public Guid DocumentId { get; set; }

    public GetDocumentFileQuery(Guid documentId)
    {
        DocumentId = documentId;
    }
}