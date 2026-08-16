using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Models;

public record AnalyzeClientDocumentCommand(
    Guid ClientId,
    Guid ConversationId,
    IFormFile File
) : IRequest<ClientChatMessageDto>;