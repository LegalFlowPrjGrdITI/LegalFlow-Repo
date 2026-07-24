namespace LegalFlow.Core.Features.Users.Clients.Commands.Models
{
    public class ConfirmClientInvitationCommand : IRequest<Response<string>>
    {
        public string EncryptedUserId { get; set; } = string.Empty;
        public string EncryptedToken { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}