namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Responses;

public sealed class ChatUserDto
{
    public Guid UserId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? ImageUrl { get; init; }

    public bool IsOnline { get; init; }
}