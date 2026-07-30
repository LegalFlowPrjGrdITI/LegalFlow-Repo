namespace LegalFlow.Infrastructure.AI.Abstractions.ExtractText;


//public interface ITextExtractor
//{
//    Task<ExtractedDocumentResult> ExtractAsync(Stream stream);
//    //Task<OcrResult> ExtractTextAsync(IFormFile image);
//    Task<string> ExtractAsync(string filePath);
//    bool CanHandle(string extension);
//}

//public interface ITextExtractionImageService
//{
//    Task<OcrResult> ExtractTextAsync(IFormFile image);
//}


public interface ITextExtractor
{
    /// <summary>File extension this extractor handles, e.g. ".pdf" (case-insensitive).</summary>
    bool CanHandle(string extension);

    Task<ExtractedDocumentResult> ExtractAsync(Stream fileStream, string fileName);
}
