using LegalFlow.Core.Pipelines.FilePipeLine.Chunking.Models;
using LegalFlow.Entities.Models.Docs;

namespace LegalFlow.Core.Pipelines.FilePipeLine.Chunking;

public sealed class ChunkingContext
{
    public required Document Document { get; init; }
    public required string Text { get; init; }
    public List<TextChunk> Chunks { get; } = [];
}