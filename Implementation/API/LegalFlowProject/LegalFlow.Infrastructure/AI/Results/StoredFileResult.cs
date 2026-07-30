namespace LegalFlow.Infrastructure.AI.Results;

public sealed record StoredFileResult
{
    public string FileName { get; init; } = default!;
    public string FilePath { get; init; } = default!;
    public string ContentType { get; init; } = default!;
    public string Extension { get; init; } = default!;

    public long FileSize { get; init; }
}
