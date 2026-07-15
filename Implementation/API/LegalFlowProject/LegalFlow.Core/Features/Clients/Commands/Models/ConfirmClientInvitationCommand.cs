namespace LegalFlow.Core.Features.Authentication.Commands.Models
{
    public class ConfirmClientInvitationCommand : IRequest<Response<string>>
    {
        public string EncryptedUserId { get; set; } = string.Empty;
        public string EncryptedToken { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}