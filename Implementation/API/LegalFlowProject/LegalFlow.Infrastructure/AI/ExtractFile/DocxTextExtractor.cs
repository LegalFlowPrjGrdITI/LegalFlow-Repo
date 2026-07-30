//using DocumentFormat.OpenXml.Packaging;

//namespace LegalFlow.Infrastructure.AI.ExtractFile;

//public class DocxTextExtractor : ITextExtractor
//{
//    public bool CanHandle(string extension) => extension.Equals(".docx", StringComparison.OrdinalIgnoreCase);

//    public Task<ExtractedDocumentResult> ExtractAsync(Stream fileStream)
//    {
//        using var doc = WordprocessingDocument.Open(fileStream, false);
//        var body = doc.MainDocumentPart!.Document.Body;

//        return Task.FromResult(new ExtractedDocumentResult
//        {
//            PagesCount = 1,
//            Pages = null,
//            Text = body?.InnerText ?? string.Empty
//        });
//    }

//    public Task<string> ExtractAsync(string filePath)
//    {
//        throw new NotImplementedException();
//    }
//}