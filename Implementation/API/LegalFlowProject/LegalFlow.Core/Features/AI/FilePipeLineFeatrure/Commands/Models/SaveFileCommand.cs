using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Models;

public sealed record SaveFileCommand(Stream stream,
      string originalFileName,
      string contentType)
    : IRequest<StoredFileResult>;


