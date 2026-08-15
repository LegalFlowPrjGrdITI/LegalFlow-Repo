using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.DTOs;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.Models;

public record GetClientConversationsQuery() : IRequest<Response<List<ConversationSummaryDto>>>;



public record GetClientConversationMessagesQuery(Guid ConversationId) : IRequest<Response<List<ClientChatMessageDto>>>;
