namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Models;

public record UploadLawFileByAdminCommand(
    IFormFile FormFile,
    Guid CategoryId
) : IRequest<Response<string>>;
