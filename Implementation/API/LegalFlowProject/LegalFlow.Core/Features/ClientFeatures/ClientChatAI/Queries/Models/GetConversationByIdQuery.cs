using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.Models;

public record GetClientConversationByIdQuery(Guid ConversationId) : IRequest<Response<ConversationClientAIDto>?>;
