namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Results;

public sealed record ExtractedDocumentResult
{
    public string Text { get; init; } = default!;
    public int PagesCount { get; init; }
    public string? Language { get; init; }
    public IReadOnlyList<PageContent> Pages { get; init; } = [];

}
public sealed record PageContent
{
    public int PageNumber { get; init; }
    public string Text { get; init; } = string.Empty;
}