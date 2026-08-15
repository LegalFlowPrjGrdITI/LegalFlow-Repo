using LegalFlow.Core.Features.ClientFeatures.ClientChat.Responses;

public sealed record StartConversationCommand(
    Guid LawyerId
) : IRequest<Response<StartConversationDto>>;