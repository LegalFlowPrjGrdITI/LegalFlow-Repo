namespace LegalFlow.Infrastructure.AI.Abstractions.ExtractText;

public interface ITextExtractorFactory
{
    ITextExtractor Resolve(string extension);
}
