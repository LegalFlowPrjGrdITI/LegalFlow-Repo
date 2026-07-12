namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface ITextCleaner
{
    string Clean(string rawText);
}