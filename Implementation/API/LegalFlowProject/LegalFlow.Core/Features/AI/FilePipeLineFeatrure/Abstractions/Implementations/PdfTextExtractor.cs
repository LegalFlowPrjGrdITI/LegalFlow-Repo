using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Interfaces;
using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Results;
using UglyToad.PdfPig;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Implementations;

public sealed class PdfTextExtractor : ITextExtractor
{
    public bool CanHandle(string extension) =>
        extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase);



    public Task<ExtractedDocumentResult> ExtractAsync(Stream stream)
    {
        using var document = PdfDocument.Open(stream);

        var pages = document.GetPages()
            .Select(page => new PageContent
            {
                PageNumber = page.Number,
                Text = page.Text
            })
            .ToList();

        return Task.FromResult(new ExtractedDocumentResult
        {
            PagesCount = pages.Count,
            Pages = pages,
            Text = string.Join(Environment.NewLine, pages.Select(x => x.Text))
        });
    }
}

//public class DocxTextExtractor : ITextExtractor
//{
//    public bool CanHandle(string extension) => extension.Equals(".docx", StringComparison.OrdinalIgnoreCase);

//    public Task<ExtractedDocumentResult> ExtractAsync(Stream fileStream)
//    {
//        using var doc = WordprocessingDocument.Open(fileStream, false);
//        var body = doc.MainDocumentPart!.Document.Body;
//        return Task.FromResult(body?.InnerText ?? string.Empty);
//    }
//}