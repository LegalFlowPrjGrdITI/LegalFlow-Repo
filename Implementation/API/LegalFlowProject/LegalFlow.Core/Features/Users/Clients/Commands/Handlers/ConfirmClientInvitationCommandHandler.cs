using LegalFlow.Core.Features.Users.Clients.Commands.Models;
using LegalFlow.Entities.Enums.Users;
using Microsoft.Extensions.Logging;

namespace LegalFlow.Core.Features.Users.Clients.Commands.Handlers
{
    public class ConfirmClientInvitationCommandHandler : ResponseHandler,
        IRequestHandler<ConfirmClientInvitationCommand, Response<string>>
    {
        private readonly UserManager<User> _userManager;
        private readonly IMediator _mediator;
        private readonly ISubscriptionService _subscriptionService;
        private readonly ILogger<ConfirmClientInvitationCommandHandler> _logger;

        public ConfirmClientInvitationCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            UserManager<User> userManager,
            IMediator mediator,
            ISubscriptionService subscriptionService,
            ILogger<ConfirmClientInvitationCommandHandler> logger) : base(stringLocalizer)
        {
            _userManager = userManager;
            _mediator = mediator;
            _subscriptionService = subscriptionService;
            _logger = logger;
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

            // ضمان إن العميل عنده اشتراك مجاني — بيغطي العملاء المؤقتين
            // اللي اتعملوا قبل ما الاشتراك يتضاف في AddClientCommand.
            // الميثود idempotent فمش هتعمل اشتراك تاني لو موجود.
            try
            {
                await _subscriptionService.AssignDefaultFreePlanAsync(
                    user.Id,
                    isLawyer: false,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "فشل تعيين الخطة المجانية للعميل {ClientId} عند تفعيل الدعوة.",
                    user.Id);
            }

            return Success("تم تفعيل حسابك وتعيين كلمة المرور بنجاح! يمكنك الآن تسجيل الدخول.");
        }
    }
}