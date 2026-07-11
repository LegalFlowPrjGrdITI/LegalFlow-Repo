namespace LegalFlow.Core.Pipelines.FilePipeLine.Chunking;

public sealed class ChunkingOptions
{
    public int MaxChunkLength { get; set; } = 1000;
    public int MinChunkLength { get; set; } = 200;
    public int OverlapSentences { get; set; } = 1;
}