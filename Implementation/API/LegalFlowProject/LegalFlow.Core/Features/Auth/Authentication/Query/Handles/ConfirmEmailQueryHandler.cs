using LegalFlow.Core.Features.ConfirmEmailFeature.Query.Models;

namespace LegalFlow.Core.Features.ConfirmEmailFeature.Query.Handles;

public class ConfirmEmailQueryHandler : ResponseHandler,
    IRequestHandler<ConfirmEmailQuery, Response<string>>
{


    #region Fields
    private readonly IStringLocalizer<SharedResources> _stringLocalizer;
    private readonly UserManager<User> _userManager;
    private readonly IMediator _mediator;

    #endregion

    #region Constructors
    public ConfirmEmailQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                        UserManager<User> userManager,
                                        IMediator mediator) : base(stringLocalizer)
    {
        _stringLocalizer = stringLocalizer;
        _userManager = userManager;
        _mediator = mediator;
    }


    #endregion

    #region Handle Functions

    #region Confirm Email 
    public async Task<Response<string>> Handle(ConfirmEmailQuery request, CancellationToken cancellationToken)
    {
        var userId = request.UserId;
        var code = request.Code;
        if (userId == null || code == null)
            return BadRequest<string>(_stringLocalizer[SharedResourcesKeys.ErrorWhenConfirmEmail]);

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return BadRequest<string>(_stringLocalizer[SharedResourcesKeys.UserIsNotFound]);

        var confirmEmail = await _userManager.ConfirmEmailAsync(user, code);

        if (!confirmEmail.Succeeded)
            return BadRequest<string>(_stringLocalizer[SharedResourcesKeys.ErrorWhenConfirmEmail]);
        return Success<string>(_stringLocalizer[SharedResourcesKeys.ConfirmEmailDone]);
    }

    #endregion


    #endregion
}

