
using LegalFlow.Core.Features.Admin.Commands.Models;

namespace LegalFlow.Core.Features.Admin.Commands.Handlers;

public class ChangeUserStatusCommandHandler : ResponseHandler,
    IRequestHandler<ChangeUserStatusCommand, Response<string>>
{
    private readonly UserManager<User> _userManager;

    public ChangeUserStatusCommandHandler(
        UserManager<User> userManager,
        IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _userManager = userManager;
    }

    public async Task<Response<string>> Handle(ChangeUserStatusCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
            return NotFound<string>("المستخدم غير موجود.");

        user.Status = request.NewStatus;
        await _userManager.UpdateAsync(user);

        return Success($"تم تغيير حالة الحساب إلى {request.NewStatus} بنجاح.");
    }
}