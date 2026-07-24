namespace LegalFlow.Infrastructure.AI.Abstractions.Factories;

public interface ITextExtractorFactory
{
    ITextExtractor GetExtractor(string extension);
}