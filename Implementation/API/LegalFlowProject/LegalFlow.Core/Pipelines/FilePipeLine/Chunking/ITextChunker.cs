using LegalFlow.Core.Pipelines.FilePipeLine.Chunking.Models;

namespace LegalFlow.Core.Pipelines.FilePipeLine.Chunking;

public interface ITextChunker
{
    Task<IReadOnlyList<TextChunk>> ChunkAsync(ChunkingContext context);
}