namespace LegalFlow.Core.Features.RefreshTokenFeature.Command.Models;

public class GenerateRefreshTokenCommand : IRequest<Response<JwtAuthResult>>
{
    public User User { get; set; }
}
