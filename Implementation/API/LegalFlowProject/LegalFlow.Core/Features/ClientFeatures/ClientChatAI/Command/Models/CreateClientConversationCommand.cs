using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Models;

public record CreateClientConversationCommand(
    string Title,
    ConversationMode ConversationMode = ConversationMode.Global,
    Guid? DocumentId = null
) : IRequest<Response<ConversationClientAIDto>>;