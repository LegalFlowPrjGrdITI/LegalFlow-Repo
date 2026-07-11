using LegalFlow.Core.Features.AI.Chat.Queries.Models;
using OpenAI.Chat;

namespace LegalFlow.Core.Features.AI.Chat.Queries.Handlers;

public class AskChatCommandHandler : ResponseHandler,
    IRequestHandler<AskChatCommand, string>
{
    #region Fileds
    //ChatClient from OpenAI
    private readonly ChatClient _chatClient;

    #endregion

    #region Constructors
    public AskChatCommandHandler
        (IStringLocalizer<SharedResources> stringLocalizer,
        IOptions<OpenAISettings> options) : base(stringLocalizer)
    {
        var settings = options.Value;

        _chatClient = new ChatClient(
            model: settings.CompletionModel,
            apiKey: settings.ApiKey);
    }
    #endregion

    #region Handle Functions
    public async Task<string> Handle(AskChatCommand request, CancellationToken cancellationToken)
    {
        var response =
            await _chatClient.CompleteChatAsync(request.Prompt);

        return response.Value.Content[0].Text;

    }
    #endregion

}