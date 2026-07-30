//using System.Diagnostics;
//using UglyToad.PdfPig;

//namespace LegalFlow.Infrastructure.AI.ExtractFile;

//public sealed class PdfTextExtractor : ITextExtractor
//{
//    public bool CanHandle(string extension) =>
//        extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase);

//    public Task<ExtractedDocumentResult> ExtractAsync(Stream stream)
//    {
//        using var document = PdfDocument.Open(stream);

//        var pages = document.GetPages()
//            .Select(page => new PageContent
//            {
//                PageNumber = page.Number,
//                Text = page.Text
//            })
//            .ToList();

//        return Task.FromResult(new ExtractedDocumentResult
//        {
//            PagesCount = pages.Count,
//            Pages = pages,
//            Text = string.Join(Environment.NewLine, pages.Select(x => x.Text))
//        });
//    }

//    public async Task<string> ExtractAsync(string filePath)
//    {
//        var exePath = Path.Combine(
//                AppContext.BaseDirectory,
//                "Tools",
//                "Poppler",
//                "Library",
//                "bin",
//                "pdftotext.exe");
//        var psi = new ProcessStartInfo
//        {
//            FileName = exePath,
//            Arguments = $"-enc UTF-8 -layout \"{filePath}\" -",
//            RedirectStandardOutput = true,
//            RedirectStandardError = true,
//            UseShellExecute = false,
//            CreateNoWindow = true,
//            StandardOutputEncoding = Encoding.UTF8
//        };

//        using var process = Process.Start(psi)!;

//        string output = await process.StandardOutput.ReadToEndAsync();
//        string error = await process.StandardError.ReadToEndAsync();

//        await process.WaitForExitAsync();

//        if (process.ExitCode != 0)
//        {
//            throw new Exception(error);
//        }

//        return output;
//    }
//}
