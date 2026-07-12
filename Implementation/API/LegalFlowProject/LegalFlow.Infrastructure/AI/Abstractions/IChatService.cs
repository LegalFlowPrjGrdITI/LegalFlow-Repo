namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IChatService
{
    Task<string> AskAsync(string prompt);
}