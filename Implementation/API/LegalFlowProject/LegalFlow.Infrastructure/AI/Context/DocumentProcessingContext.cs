using LegalFlow.Entities.Models.Docs;
using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Infrastructure.AI.Context;

public sealed class DocumentProcessingContext
{
    public required Document Document { get; init; }

    public ExtractedDocumentResult? ExtractedDocument { get; set; }

    public string? CleanText { get; set; }

    //public IReadOnlyList<TextChunk>? Chunks { get; set; }

    //public IReadOnlyList<float[]>? Embeddings { get; set; }
}

