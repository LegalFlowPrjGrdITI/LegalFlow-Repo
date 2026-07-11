namespace LegalFlow.Core.Pipelines.FilePipeLine;

public sealed class TextCleaningPipeline
{
    private readonly IEnumerable<IPipelineStep<TextCleaningContext>> _steps;

    public TextCleaningPipeline(IEnumerable<IPipelineStep<TextCleaningContext>> steps)
    {
        _steps = steps;
    }

    public async Task<string> ExecuteAsync(string text)
    {
        var context = new TextCleaningContext
        {
            Text = text
        };

        foreach (var step in _steps)
        {
            await step.ExecuteAsync(context);
        }

        return context.Text;
    }
}

//public sealed class DocumentProcessingPipeline
//{
//    private readonly IEnumerable<IDocumentProcessingStep> _steps;

//    public DocumentProcessingPipeline(IEnumerable<IDocumentProcessingStep> steps)
//    {
//        _steps = steps;
//    }

//    public async Task ExecuteAsync(Document document)
//    {
//        var context = new DocumentProcessingContext
//        {
//            Document = document
//        };

//        foreach (var step in _steps)
//        {
//            await step.ExecuteAsync(context);
//        }
//    }
//}