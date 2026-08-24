using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Commands.Models;
using Microsoft.AspNetCore.Authentication;

namespace LegalFlow.Core.Features.ExternalLoginFeature.Commands.Handlers;

public class ExternalLoginCommandHandler :
    ResponseHandler,
     IRequestHandler<ConfigureExternalPropertiesCommand, Response<AuthenticationProperties>>
{
    #region Fields
    private readonly ISubscriptionService _subscriptionService;
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUrlHelper _urlHelper;
    private readonly IMediator _mediator;
    #endregion

    #region Constructors
    public ExternalLoginCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
                              IMapper mapper,
                              UserManager<User> userManager,
                              IHttpContextAccessor httpContextAccessor,
                              AppDbContext context,
                              IUrlHelper urlHelper,
                              IMediator mediator,
                              SignInManager<User> signInManager,
                              ISubscriptionService subscriptionService) : base(stringLocalizer)
    {
        _mapper = mapper;
        _sharedResources = stringLocalizer;
        _userManager = userManager;
        _httpContextAccessor = httpContextAccessor;
        _context = context;
        _urlHelper = urlHelper;
        _mediator = mediator;
        _signInManager = signInManager;
        _subscriptionService = subscriptionService;
    }


    #endregion

    #region Handle Functions

    public async Task<Response<AuthenticationProperties>> Handle(ConfigureExternalPropertiesCommand request, CancellationToken cancellationToken)
    {
        var properties = _signInManager
            .ConfigureExternalAuthenticationProperties(
                request.Provider,
                request.RedirectUrl!);

        if (properties == null)
            return BadRequest<AuthenticationProperties>("Failed to configure external authentication.");

        // من غير الـ prompt ده، جوجل بيعدّي المستخدم صامت على آخر حساب
        // مسجّل دخول في المتصفح ومبيسألش عن الحساب — فالمستخدم بيلاقي نفسه
        // داخل بحساب تاني حتى لو عمل logout من التطبيق.
        if (string.Equals(request.Provider, "Google", StringComparison.OrdinalIgnoreCase))
        {
            properties.SetParameter("prompt", "select_account");
        }
        else if (string.Equals(request.Provider, "Facebook", StringComparison.OrdinalIgnoreCase))
        {
            properties.SetParameter("auth_type", "reauthenticate");
        }

        return Success(properties);
    }



    #endregion
}