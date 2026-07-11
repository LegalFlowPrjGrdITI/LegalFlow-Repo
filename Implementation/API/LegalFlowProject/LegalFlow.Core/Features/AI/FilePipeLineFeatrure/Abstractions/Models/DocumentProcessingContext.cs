using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Results;
using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Models;

public sealed class DocumentProcessingContext
{
    public required Document Document { get; init; }

    public ExtractedDocumentResult? ExtractedDocument { get; set; }

    public string? CleanText { get; set; }

    //public IReadOnlyList<TextChunk>? Chunks { get; set; }

    //public IReadOnlyList<float[]>? Embeddings { get; set; }
}