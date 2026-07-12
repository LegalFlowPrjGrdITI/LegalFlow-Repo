using LegalFlow.Infrastructure.AI.Abstractions;
using LegalFlow.Infrastructure.AI.Results;
using System.Diagnostics;
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace LegalFlow.Infrastructure.AI.ExtractFile;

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
                //Text = page.Text  // for pdf engilsh
                Text = ContentOrderTextExtractor.GetText(page) // // for pdf arabic
            })
            .ToList();

        return Task.FromResult(new ExtractedDocumentResult
        {
            PagesCount = pages.Count,
            Pages = pages,
            Text = string.Join(Environment.NewLine, pages.Select(x => x.Text))
        });
    }

    public async Task<string> ExtractAsync(string filePath)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "pdftotext",
            Arguments = $"-enc UTF-8 -layout \"{filePath}\" -",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8
        };

        using var process = Process.Start(psi)!;
        string output = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();

        return output;
    }


}
