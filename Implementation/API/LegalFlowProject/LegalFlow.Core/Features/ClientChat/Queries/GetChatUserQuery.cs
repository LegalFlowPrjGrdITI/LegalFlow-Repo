using LegalFlow.Core.Features.ClientChat.DTOs;

public sealed record GetChatUserQuery(
    Guid UserId
) : IRequest<Response<ChatUserDto>>;