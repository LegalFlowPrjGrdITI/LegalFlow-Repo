using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Queries.Models;
using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Queries.Results;
using LegalFlow.Core.Features.RefreshTokenFeature.Command.Models;

namespace LegalFlow.Core.Features.ExternalLoginFeature.Queries.Handlers;

public class ExternalLoginQueryHandler : ResponseHandler,
    IRequestHandler<LoginExternalCommand, Response<AuthExternalResponse>>
{
    #region Fields
    private readonly ISubscriptionService _subscriptionService;

    private readonly IMediator _mediator;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    #endregion

    #region Constructor

    public ExternalLoginQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
         UserManager<User> userManager,
        SignInManager<User> signInManager,
        IMediator mediator,
        ISubscriptionService subscriptionService)
        : base(stringLocalizer)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _mediator = mediator;
        _subscriptionService = subscriptionService;
    }

    #endregion

    #region Handle Functions

    public async Task<Response<AuthExternalResponse>> Handle(LoginExternalCommand request, CancellationToken cancellationToken)
    {
        var info = await _signInManager.GetExternalLoginInfoAsync();

        if (info == null)
        {
            return BadRequest<AuthExternalResponse>("فشل التسجيل ب جوجل");
        }

        string loginProvider = info.LoginProvider;
        string providerKey = info.ProviderKey;

        var externalSignInResult =
            await _signInManager.ExternalLoginSignInAsync(
                loginProvider,
                providerKey,
                isPersistent: true);

        User? user = null;

        if (externalSignInResult.Succeeded)
        {
            user = await _userManager
                .FindByLoginAsync(loginProvider, providerKey);
        }
        else
        {
            var email =
                info.Principal?.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrWhiteSpace(email))
            {
                email = $"{providerKey}@{loginProvider}.com";
            }

            user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                var name =
                    info.Principal?.FindFirstValue(ClaimTypes.Name)
                    ?? email;

                string? pictureUrl = null;

                if (loginProvider == "Google")
                {
                    pictureUrl =
                        info.Principal?.FindFirstValue("picture");
                }
                else if (loginProvider == "Facebook")
                {
                    pictureUrl =
                        info.Principal?.FindFirstValue("picture")
                        ?? info.Principal?.FindFirstValue("urn:facebook:picture");
                }

                user = new Client
                {
                    Email = email,
                    UserName = email,
                    Name = name,
                    EmailConfirmed = true,
                    //Image = pictureUrl
                };

                var createResult = await _userManager.CreateAsync(user);

                if (!createResult.Succeeded)
                {
                    return BadRequest<AuthExternalResponse>("فشل في التسجيل");
                }

                await _userManager.AddToRoleAsync(user, "Client");
            }

            var addLoginResult = await _userManager.AddLoginAsync(user, info);

            if (!addLoginResult.Succeeded)
            {
                return BadRequest<AuthExternalResponse>("فشل تسجيل الدخول");
            }

            await _signInManager.SignInAsync(
                user,
                isPersistent: true);
        }

        if (user == null)
        {
            return BadRequest<AuthExternalResponse>("فشل تسجيل الدخول");
        }

        var roles = await _userManager.GetRolesAsync(user);

        var result = (await _mediator.Send(new GenerateRefreshTokenCommand() { User = user })).Data;


        await _subscriptionService.AssignDefaultFreePlanAsync(user.Id, false);

        var response = new AuthExternalResponse
        {
            Id = user.Id.ToString(),
            UserName = user.UserName,
            Email = user.Email,
            Roles = roles.ToList(),
            Message = "تم تسجيل الدخل بنجاح",
            RefreshToken = result
        };

        return Success(response);
    }

    #endregion
}