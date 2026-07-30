namespace LegalFlow.Core.Features.RefreshTokenFeature.Command.Models;

public class RefreshTokenCommand : IRequest<Response<JwtAuthResult>>
{
    public string RefreshToken { get; set; }
}
