
using LegalFlow.Core.Features.Authentication.Commands.Models;
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.Authentication.Commands.Handlers
{
    public class ConfirmClientInvitationCommandHandler : ResponseHandler,
        IRequestHandler<ConfirmClientInvitationCommand, Response<string>>
    {
        private readonly UserManager<User> _userManager;
        private readonly IMediator _mediator;

        public ConfirmClientInvitationCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            UserManager<User> userManager,
            IMediator mediator) : base(stringLocalizer)
        {
            _userManager = userManager;
            _mediator = mediator;
        }

        public async Task<Response<string>> Handle(ConfirmClientInvitationCommand request, CancellationToken cancellationToken)
        {
            var decryptedUserId = (await _mediator.Send(new DecryptionProviderCommand { Data = request.EncryptedUserId })).Data;
            var decryptedToken = (await _mediator.Send(new DecryptionProviderCommand { Data = request.EncryptedToken })).Data;

            var user = await _userManager.FindByIdAsync(decryptedUserId);
            if (user == null) return NotFound<string>("المستخدم غير موجود");

            var confirmEmailResult = await _userManager.ConfirmEmailAsync(user, decryptedToken);
            if (!confirmEmailResult.Succeeded)
            {
                return BadRequest<string>("رابط الدعوة منتهي الصلاحية أو غير صالح");
            }

            var removePasswordResult = await _userManager.RemovePasswordAsync(user);
            if (!removePasswordResult.Succeeded)
            {
                return BadRequest<string>("فشل تعيين كلمة المرور الجديدة");
            }

            var addPasswordResult = await _userManager.AddPasswordAsync(user, request.NewPassword);
            if (!addPasswordResult.Succeeded)
            {
                var errors = string.Join(", ", addPasswordResult.Errors.Select(e => e.Description));
                return BadRequest<string>(errors);
            }

            user.Status = UserStatus.Active;
            await _userManager.UpdateAsync(user);

            return Success("تم تفعيل حسابك وتعيين كلمة المرور بنجاح! يمكنك الآن تسجيل الدخول.");
        }
    }
}