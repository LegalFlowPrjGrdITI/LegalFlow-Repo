using LegalFlow.Core.Features.Authentication.Command.Models;
using LegalFlow.Core.Features.RefreshTokenFeature.Command.Models;
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.Authentication.Command.Handlers;

public class AuthenticationCommandHandler : ResponseHandler,
    IRequestHandler<SignInCommand, Response<JwtAuthResult>>,
    IRequestHandler<LogoutCommand, Response<string>>
{


    #region Fields
    private readonly IStringLocalizer<SharedResources> _stringLocalizer;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IMediator _mediator;


    #endregion

    #region Constructors
    public AuthenticationCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IMediator mediator) : base(stringLocalizer)
    {
        _stringLocalizer = stringLocalizer;
        _userManager = userManager;
        _signInManager = signInManager;
        _mediator = mediator;
    }


    #endregion

    #region Handle Functions
    public async Task<Response<JwtAuthResult>> Handle(SignInCommand request, CancellationToken cancellationToken)
    {

        var hasher = new PasswordHasher<object>();

        var hash = hasher.HashPassword(null, "Ezzat@123");

        Console.WriteLine(hash);



        //Check if user is exist or not
        var user = await _userManager.FindByEmailAsync(request.Email);
        //Return The UserName Not Found
        if (user == null) return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.UserNameIsNotExist]);
        //try To Sign in 
        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        //if Failed Return Passord is wrong
        if (!signInResult.Succeeded) return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.PasswordNotCorrect]);
        //confirm email
        if (!user.EmailConfirmed)
            return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.EmailNotConfirmed]);
        if (user.Status == UserStatus.Pending)
        {
            return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.UserIsPending]
                ?? "حسابك قيد المراجعة والاعتماد من الإدارة.");
        }

        if (user.Status == UserStatus.Deactivated || user.Status == UserStatus.Suspended)
        {
            return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.UserIsInactive]
                ?? "هذا الحساب معطل أو تم إيقافه.");
        }
        //Generate Token
        var result = (await _mediator.Send(
            new GenerateRefreshTokenCommand() { User = user })).Data;

        //return Token 
        return Success(result);
    }
    public async Task<Response<string>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _signInManager.SignOutAsync();
            return Success<string>(null, message: "تم تسجيل الخروج بنجاح");
        }
        catch (Exception)
        {
            return BadRequest<string>("فشل في تسجيل الدخل");

            throw;
        }
    }

    #endregion
}
