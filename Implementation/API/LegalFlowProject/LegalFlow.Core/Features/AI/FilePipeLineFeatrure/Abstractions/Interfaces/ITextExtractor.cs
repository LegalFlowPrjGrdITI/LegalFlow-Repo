using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Results;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Interfaces;

public interface ITextExtractor
{
    Task<ExtractedDocumentResult> ExtractAsync(Stream stream);
    bool CanHandle(string extension);
}