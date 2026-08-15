namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Responses;

public sealed class StartConversationDto
{
    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public bool IsOnline { get; set; }
}