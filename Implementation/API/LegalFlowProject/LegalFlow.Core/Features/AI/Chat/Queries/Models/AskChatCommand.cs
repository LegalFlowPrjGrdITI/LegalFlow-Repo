namespace LegalFlow.Core.Features.AI.Chat.Queries.Models;

public sealed record AskChatCommand(string Prompt)
    : IRequest<string>;
