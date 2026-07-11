//using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Interfaces;
//using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Models;

//namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Implementations;

//public sealed class ExtractTextStep : IDocumentProcessingStep
//{
//    private readonly ITextExtractor _extractor;
//    private readonly IFileStorageService _storage;

//    public ExtractTextStep(ITextExtractor extractor, IFileStorageService storage)
//    {
//        _extractor = extractor;
//        _storage = storage;
//    }

//    public async Task ExecuteAsync(DocumentProcessingContext context)
//    {
//        await using var stream =
//            await _storage.OpenReadAsync(context.Document.FilePath);

//        context.ExtractedDocument = await _extractor.ExtractAsync(stream);
//    }
//}
