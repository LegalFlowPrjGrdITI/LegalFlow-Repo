using LegalFlow.Core.Features.ClientChat.DTOs;

public sealed record StartConversationCommand(
    Guid LawyerId
) : IRequest<Response<StartConversationDto>>;