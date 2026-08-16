using LegalFlow.Core.Common.Behaviors;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Results;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

public class AddDocumentByLawyerCommand : IRequest<Response<string>>, IMultipleFileUploadRequest
{
    public List<AddDocumentByLawyerRequest> Files { get; set; }
    public IReadOnlyCollection<long> FileSizesInBytes => Files.Select(x => x.FormFile?.Length ?? 0).ToList();
}
