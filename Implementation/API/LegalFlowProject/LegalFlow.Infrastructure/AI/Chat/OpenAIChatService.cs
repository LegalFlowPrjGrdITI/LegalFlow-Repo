using OpenAI.Chat;

namespace LegalFlow.Infrastructure.AI.Chat;

public class OpenAIChatService : IChatService
{
    private readonly ChatClient _chatClient;

    public OpenAIChatService(IOptions<OpenAISettings> options)
    {
        var settings = options.Value;

        _chatClient = new ChatClient(
            model: settings.CompletionModel,
            apiKey: settings.ApiKey);
    }

    public async Task<string> AskAsync(string prompt)
    {
        var response = await _chatClient.CompleteChatAsync([
            new SystemChatMessage(
                "You are LegalFlow AI."),

            new UserChatMessage(prompt)
        ]);

        return response.Value.Content[0].Text;
    }
}