using LegalFlow.Core.Common.Behaviors;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Models;

public record SendClientChatMessageCommand(
    Guid ConversationId,
    string UserMessage
) : IRequest<Response<ClientChatMessageDto>>, IAiRequest;