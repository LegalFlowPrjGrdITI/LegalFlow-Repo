using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Responses;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Models;

public sealed record SaveFileCommand(Stream stream,
      string originalFileName,
      string contentType)
    : IRequest<StoredFileResult>;


