namespace LegalFlow.Core.Features.ClientChat.DTOs;

public sealed class StartConversationDto
{
    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public bool IsOnline { get; set; }
}