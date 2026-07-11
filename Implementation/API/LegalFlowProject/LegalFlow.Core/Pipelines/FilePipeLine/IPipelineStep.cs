namespace LegalFlow.Core.Pipelines.FilePipeLine;

public interface IPipelineStep<TContext>
{
    Task ExecuteAsync(TContext context);
}
