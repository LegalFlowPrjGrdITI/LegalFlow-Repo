using LegalFlow.Core.Features.ClientFeatures.ClientChat.Responses;

public sealed record GetChatUserQuery(
    Guid UserId
) : IRequest<Response<ChatUserDto>>;