namespace LegalFlow.Core.Features.ClientChat.DTOs;

public sealed class ChatUserDto
{
    public Guid UserId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? ImageUrl { get; init; }

    public bool IsOnline { get; init; }
}