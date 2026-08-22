using LegalFlow.Core.Features.Authentication.Command.Models;
using LegalFlow.Entities.Enums.Users;
using LegalFlow.Entities.Helpers;
using LegalFlow.Entities.Models.Users;

namespace LegalFlow.Core.Features.Authentication.Command.Handlers;

public class UpgradeToClientCommandHandler : ResponseHandler,
    IRequestHandler<UpgradeToClientCommand, Response<string>>
{
    private readonly UserManager<User> _userManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UpgradeToClientCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        UserManager<User> userManager,
        IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
    {
        _userManager = userManager;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Response<string>> Handle(UpgradeToClientCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (userId == null)
            return BadRequest<string>("المستخدم غير موجود.");

        var user = await _userManager.FindByIdAsync(userId.Value.ToString());
        if (user == null)
            return BadRequest<string>("المستخدم غير موجود.");

        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Contains(nameof(UserRole.TempClient)))
            return BadRequest<string>("لا يمكن ترقية هذا الحساب.");

        await _userManager.RemoveFromRoleAsync(user, nameof(UserRole.TempClient));
        await _userManager.AddToRoleAsync(user, nameof(UserRole.Client));

        return Success<string>(null, message: "تم ترقية الحساب بنجاح.");
    }
}
