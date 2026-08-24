using LegalFlow.Entities.Enums.Users;
using LegalFlow.Entities.Models.SubscriptionPlans;
namespace LegalFlow.Core.Features.ApplicationUser.Commands.Handlers;

public class UserCommandHandler : ResponseHandler,
    IRequestHandler<AddUserCommand, Response<string>>,
    IRequestHandler<EditUserCommand, Response<string>>,
    IRequestHandler<DeleteUserCommand, Response<string>>,
    IRequestHandler<ChangeUserPasswordCommand, Response<string>>,
    IRequestHandler<ResetUserPasswordCommand, Response<string>>
{
    #region Fields
    private readonly ISubscriptionService _subscriptionService;

    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUrlHelper _urlHelper;
    private readonly IMediator _mediator;


    #endregion

    #region Constructors

    public UserCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IMapper mapper,
        UserManager<User> userManager,
        RoleManager<Role> roleManager,
        IHttpContextAccessor httpContextAccessor,
        AppDbContext context,
        IUrlHelper urlHelper,
        IBackgroundJobClient backgroundJobClient,
        ISubscriptionService subscriptionService,
        IMediator mediator)
        : base(stringLocalizer)
    {
        _mapper = mapper;
        _sharedResources = stringLocalizer;
        _userManager = userManager;
        _roleManager = roleManager;
        _httpContextAccessor = httpContextAccessor;
        _context = context;
        _urlHelper = urlHelper;
        _mediator = mediator;
        _subscriptionService = subscriptionService;
    }

    #endregion

    #region Handle Functions

    #region Add User

    public async Task<Response<string>> Handle(AddUserCommand request, CancellationToken cancellationToken)
    {


        var normalizedEmail = request.Email?.Trim();
        var normalizedDisplayName = request.DisplayName?.Trim();
        var normalizedPhoneNumber = request.PhoneNumber?.Trim();
        var normalizedRole = request.Role?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedEmail))
            return BadRequest<string>("Email is required");

        if (string.IsNullOrWhiteSpace(normalizedRole))
            return BadRequest<string>("Role is required");

        if (!request.AcceptTerms)
            return BadRequest<string>(
                "You must accept terms and conditions");

        if (request.Password != request.ConfirmPassword)
        {
            return BadRequest<string>(
"Password and Confirm Password do not match");
        }

        User identityUser;

        // =========================================================
        // Create Lawyer
        // =========================================================

        if (normalizedRole.Equals("lawyer", StringComparison.OrdinalIgnoreCase))
        {
            identityUser = new Entities.Models.Users.Lawyer
            {
                Email = normalizedEmail,
                UserName = normalizedEmail,
                Name = normalizedDisplayName ?? string.Empty,
                PhoneNumber = normalizedPhoneNumber,
            };
        }

        // =========================================================
        // Create Client
        // =========================================================

        else if (normalizedRole.Equals("client", StringComparison.OrdinalIgnoreCase))
        {
            identityUser = new Entities.Models.Users.Client
            {
                Email = normalizedEmail,
                UserName = normalizedEmail,
                Name = normalizedDisplayName ?? string.Empty,
                PhoneNumber = normalizedPhoneNumber
            };
        }

        // =========================================================
        // Invalid / Other User
        // =========================================================

        else
        {
            identityUser = new User
            {
                Email = normalizedEmail,
                UserName = normalizedEmail,
                Name = normalizedDisplayName ?? string.Empty,
                PhoneNumber = normalizedPhoneNumber
            };
        }

        // =========================================================
        // Create User
        // =========================================================

        var createResult = await AddUserAsync(
            identityUser,
            request.Password,
            normalizedRole);

        switch (createResult)
        {
            case "EmailIsExist":
                return BadRequest<string>(
                    _sharedResources[
                        SharedResourcesKeys.EmailIsExist]);

            case "UserNameIsExist":
                return BadRequest<string>(
                    _sharedResources[
                        SharedResourcesKeys.UserNameIsExist]);

            case "InvalidRole":
                return BadRequest<string>(
                    "Role must be either Client or Lawyer and already exist in the system");

            case "ErrorInCreateUser":
                return BadRequest<string>(
                    _sharedResources[
                        SharedResourcesKeys.FaildToAddUser]);

            case "Failed":
                return BadRequest<string>(
                    _sharedResources[
                        SharedResourcesKeys.TryToRegisterAgain]);

            case "FreePlanNotFound":
                return BadRequest<string>(
                    "Free subscription plan not found.");

            case "Success":
                return Success<string>(
                    "Register is Success");

            default:
                return BadRequest<string>(
                    createResult);
        }
    }

    public async Task<string> AddUserAsync(User user, string password, string role)
    {
        var normalizedRole =
            role.Equals(
                "lawyer",
                StringComparison.OrdinalIgnoreCase)
                ? "Lawyer"
                : role.Equals(
                    "client",
                    StringComparison.OrdinalIgnoreCase)
                    ? "Client"
                    : string.Empty;

        if (string.IsNullOrEmpty(normalizedRole))
            return "InvalidRole";

        // =========================================================
        // Check Role
        // =========================================================

        var roleExists =
            await _roleManager.RoleExistsAsync(
                normalizedRole);

        if (!roleExists)
            return "InvalidRole";

        // =========================================================
        // Check Existing User
        // =========================================================

        var existUser =
            await _userManager.FindByEmailAsync(
                user.Email!);

        if (existUser != null)
            return "EmailIsExist";

        await using var trans =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // =====================================================
            // Create User
            // =====================================================

            var createResult =
                await _userManager.CreateAsync(
                    user,
                    password);

            if (!createResult.Succeeded)
            {
                return string.Join(
                    ",",
                    createResult.Errors
                        .Select(x => x.Description)
                        .ToList());
            }

            // =====================================================
            // Add Role
            // =====================================================

            var roleResult =
                await _userManager.AddToRoleAsync(
                    user,
                    normalizedRole);

            if (!roleResult.Succeeded)
            {
                return string.Join(
                    ",",
                    roleResult.Errors
                        .Select(x => x.Description));
            }

            await _context.SaveChangesAsync();

            // =====================================================
            // Send Confirmation Email
            // =====================================================

            var code =
                await _userManager
                    .GenerateEmailConfirmationTokenAsync(
                        user);

            var httpContext =
                _httpContextAccessor.HttpContext;

            if (httpContext == null)
                return "Failed";

            var requestAccessor =
                httpContext.Request;

            var urlActionContext =
                new UrlActionContext
                {
                    Action = "ConfirmEmail",
                    Controller = "ConfirmEmail",
                    Values = new
                    {
                        userId =
                            (await _mediator.Send(
                                new EncryptionProviderCommand
                                {
                                    Data = user.Id.ToString()
                                })).Data,

                        code =
                            (await _mediator.Send(
                                new EncryptionProviderCommand
                                {
                                    Data = code
                                })).Data
                    }
                };

            var returnUrl =
                requestAccessor.Scheme +
                "://" +
                requestAccessor.Host +
                _urlHelper.Action(
                    urlActionContext);

            var message =
                $"To Confirm Email Click Link: " +
                $"<a href='{returnUrl}'>" +
                $"Link Of Confirmation</a>";

            await _mediator.Send(
                new SendEmailCommand
                {
                    Email = user.Email!,
                    Message = message,
                    Subject = "Confirm Your Email"
                });

            // =====================================================
            // Assign Default Free Subscription
            // =====================================================

            // AssignDefaultFreePlanAsync بتعمل الاشتراك وتحفظه بنفسها.
            // كان فيه اشتراك تاني بيتعمل بإيد هنا — يعني كل مستخدم كان بياخد صفّين.
            var isLawyer = normalizedRole.Equals("Lawyer", StringComparison.OrdinalIgnoreCase);

            await _subscriptionService.AssignDefaultFreePlanAsync(user.Id, isLawyer);

            // =====================================================
            // Commit User Creation + Free Subscription
            // =====================================================

            await trans.CommitAsync();

            return "Success";
        }
        catch (Exception ex)
        {
            await trans.RollbackAsync();

            return ex.InnerException?.Message
                   ?? ex.Message;
        }
    }

    #endregion

    #region Edit User

    public async Task<Response<string>> Handle(
        EditUserCommand request,
        CancellationToken cancellationToken)
    {
        // Check if user exists
        var oldUser =
            await _userManager.FindByIdAsync(
                request.Id.ToString());

        if (oldUser == null)
            return NotFound<string>();

        // Mapping
        var newUser =
            _mapper.Map(
                request,
                oldUser);

        // Check username
        var userByUserName =
            await _userManager.Users
                .FirstOrDefaultAsync(
                    x =>
                        x.UserName == newUser.UserName &&
                        x.Id != newUser.Id,
                    cancellationToken);

        if (userByUserName != null)
        {
            return BadRequest<string>(
                _sharedResources[
                    SharedResourcesKeys.UserNameIsExist]);
        }

        // Update
        var result =
            await _userManager.UpdateAsync(
                newUser);

        if (!result.Succeeded)
        {
            return BadRequest<string>(
                _sharedResources[
                    SharedResourcesKeys.UpdateFailed]);
        }

        return Success(
            (string)_sharedResources[
                SharedResourcesKeys.Updated]);
    }

    #endregion

    #region Delete User

    /// <summary>
    /// تعطيل المستخدم بدل الحذف النهائي.
    ///
    /// الحذف الفعلي مستحيل عمليًا: كل مستخدم مرتبط باشتراك وإشعارات وفواتير
    /// ورسايل — وكلها FKs بـ NO_ACTION فقاعدة البيانات بترفض الحذف.
    /// وحتى لو شيلنا القيود، Cases.CreatedByUserId بـ CASCADE يعني حذف محامي
    /// كان هيمسح كل قضاياه وجلساتها. التعطيل بيحقق نفس الهدف (المستخدم يختفي
    /// ومش بيقدر يدخل) من غير ما نضيّع سجل قانوني.
    /// </summary>
    public async Task<Response<string>> Handle(
        DeleteUserCommand request,
        CancellationToken cancellationToken)
    {
        var user =
            await _userManager.FindByIdAsync(
                request.Id.ToString());

        if (user == null)
            return NotFound<string>();

        if (user.Status == UserStatus.Deactivated)
        {
            return Success(
                (string)_sharedResources[
                    SharedResourcesKeys.Deleted]);
        }

        user.Status = UserStatus.Deactivated;

        var result =
            await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return BadRequest<string>(
                result.Errors.FirstOrDefault()?.Description
                ??
                (string)_sharedResources[
                    SharedResourcesKeys.DeletedFailed]);
        }

        // إبطال أي جلسة مفتوحة عشان ميفضلش داخل بالتوكن القديم
        var refreshTokens = await _context.UserRefreshTokens
            .Where(t => t.UserId == user.Id && !t.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in refreshTokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
        }

        if (refreshTokens.Count > 0)
            await _context.SaveChangesAsync(cancellationToken);

        return Success(
            (string)_sharedResources[
                SharedResourcesKeys.Deleted]);
    }

    #endregion

    #region Change Password

    public async Task<Response<string>> Handle(
        ChangeUserPasswordCommand request,
        CancellationToken cancellationToken)
    {
        // Get user
        var user =
            await _userManager.FindByIdAsync(
                request.Id.ToString());

        if (user == null)
            return NotFound<string>();

        // Change password
        var result =
            await _userManager.ChangePasswordAsync(
                user,
                request.CurrentPassword,
                request.NewPassword);

        if (!result.Succeeded)
        {
            return BadRequest<string>(
                result.Errors.FirstOrDefault()?.Description
                ??
                (string)_sharedResources[
                    SharedResourcesKeys.UpdateFailed]);
        }

        return Success(
            (string)_sharedResources[
                SharedResourcesKeys.Success]);
    }

    #endregion

    #region Reset Password Without Old Password

    public async Task<Response<string>> Handle(
        ResetUserPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id.ToString());

        if (user == null)
            return NotFound<string>();

        var removeResult = await _userManager.RemovePasswordAsync(user);

        if (!removeResult.Succeeded)
        {
            return BadRequest<string>(
                removeResult.Errors.FirstOrDefault()?.Description
                ??
                (string)_sharedResources[
                    SharedResourcesKeys.UpdateFailed]);
        }

        var addResult = await _userManager.AddPasswordAsync(user, request.NewPassword);

        if (!addResult.Succeeded)
        {
            return BadRequest<string>(
                addResult.Errors.FirstOrDefault()?.Description
                ??
                (string)_sharedResources[
                    SharedResourcesKeys.UpdateFailed]);
        }

        return Success(
            (string)_sharedResources[
                SharedResourcesKeys.Success]);
    }

    #endregion

    #endregion
}