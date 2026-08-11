using LegalFlow.Core.Features.Users.Clients.Commands.Models;

namespace LegalFlow.Core.Features.Users.Clients.Commands.Handlers
{
    public class ChangeClientPasswordCommandHandler : ResponseHandler,
        IRequestHandler<ChangeClientPasswordCommand, Response<string>>
    {
        #region Fields
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        #endregion

        #region Constructors
        public ChangeClientPasswordCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IHttpContextAccessor httpContextAccessor,
            UserManager<User> userManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }
        #endregion

        #region Handle Functions
        public async Task<Response<string>> Handle(ChangeClientPasswordCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (currentUserId == null)
                return Unauthorized<string>();

            if (request.NewPassword != request.ConfirmPassword)
                return BadRequest<string>("كلمتا المرور غير متطابقتين.");

            var user = await _userManager.FindByIdAsync(currentUserId.Value.ToString());
            if (user is not Client)
                return NotFound<string>();

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
                return BadRequest<string>(result.Errors.FirstOrDefault()?.Description ?? (string)_sharedResources[SharedResourcesKeys.UpdateFailed]);

            return Success((string)_sharedResources[SharedResourcesKeys.Success]);
        }
        #endregion
    }
}
