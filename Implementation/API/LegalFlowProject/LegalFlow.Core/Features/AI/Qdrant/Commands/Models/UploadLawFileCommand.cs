namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Models;

public class UploadLawFileCommand : IRequest<Response<string>>
{
    public required Stream FileStream { get; init; }
    public required string FileName { get; init; }
    public required string LawName { get; init; }
}
