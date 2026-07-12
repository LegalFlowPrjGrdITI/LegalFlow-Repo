namespace LegalFlow.Core.Pipelines.FilePipeLine.Chunking.Models;

public sealed class TextChunk
{
    public int Index { get; init; }
    public string Text { get; init; } = string.Empty;
    public int CharacterCount => Text.Length;
    public int TokenCount { get; init; } = 0;
    public int StartCharacter { get; init; } = 0;
    public int EndCharacter { get; init; } = 0;
    public Dictionary<string, object> Metadata { get; init; } = [];
}