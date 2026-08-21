namespace LegalFlow.Core.Features.ApplicationUser.Commands.Models
{
    public class ResetUserPasswordCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
