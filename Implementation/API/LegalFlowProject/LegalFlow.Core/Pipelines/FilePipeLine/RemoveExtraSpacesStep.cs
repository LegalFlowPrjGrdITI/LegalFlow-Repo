using System.Text;
using System.Text.RegularExpressions;

namespace LegalFlow.Core.Pipelines.FilePipeLine;

public sealed class RemoveExtraSpacesStep : IPipelineStep<TextCleaningContext>
{
    public Task ExecuteAsync(TextCleaningContext context)
    {
        context.Text = Regex.Replace(context.Text, @"\s+", " ");

        return Task.CompletedTask;
    }
}

public sealed class NormalizeLineBreaksStep : IPipelineStep<TextCleaningContext>
{
    public Task ExecuteAsync(TextCleaningContext context)
    {
        context.Text = context.Text
            .Replace("\r\n", "\n")
            .Replace("\r", "\n");

        return Task.CompletedTask;
    }
}
public sealed class RemoveEmptyLinesStep : IPipelineStep<TextCleaningContext>
{
    public Task ExecuteAsync(TextCleaningContext context)
    {
        var lines = context.Text
            .Split('\n')
            .Where(x => !string.IsNullOrWhiteSpace(x));

        context.Text = string.Join('\n', lines);

        return Task.CompletedTask;
    }
}
public sealed class TrimTextStep : IPipelineStep<TextCleaningContext>
{
    public Task ExecuteAsync(TextCleaningContext context)
    {
        context.Text = context.Text.Trim();

        return Task.CompletedTask;
    }
}
public sealed class NormalizeUnicodeStep : IPipelineStep<TextCleaningContext>
{
    public Task ExecuteAsync(TextCleaningContext context)
    {
        context.Text = context.Text.Normalize(NormalizationForm.FormKC);

        return Task.CompletedTask;
    }
}