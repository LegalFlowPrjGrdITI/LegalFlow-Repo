//using global::LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Interfaces;
//using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Models;
//using LegalFlow.Core.Pipelines.FilePipeLine;


//namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Implementations;

//public sealed class CleanTextStep : IDocumentProcessingStep
//{
//    private readonly TextCleaningPipeline _pipeline;

//    public CleanTextStep(TextCleaningPipeline pipeline)
//    {
//        _pipeline = pipeline;
//    }

//    public async Task ExecuteAsync(DocumentProcessingContext context)
//    {
//        context.CleanText = await _pipeline.ExecuteAsync(context.ExtractedDocument!.Text);
//    }
//}
