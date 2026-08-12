using LegalFlow.Core.Features.Users.Clients.Commands.Models;
using LegalFlow.Core.Features.Users.Clients.Queries.Results;

namespace LegalFlow.Core.Features.Users.Clients.Commands.Handlers
{
    public class UpdateClientCommandHandler : ResponseHandler,
        IRequestHandler<UpdateClientCommand, Response<ClientResponse>>
    {
        #region Fields
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        private readonly IUrlHelper _urlHelper;
        #endregion

        #region Constructors
        public UpdateClientCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IMediator mediator,
            IHttpContextAccessor httpContextAccessor,
            UserManager<User> userManager,
            IUrlHelper urlHelper) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _mapper = mapper;
            _mediator = mediator;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _urlHelper = urlHelper;
        }
        #endregion

        #region Handle Functions
        public async Task<Response<ClientResponse>> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (currentUserId == null)
                return Unauthorized<ClientResponse>();

            var client = await _userManager.FindByIdAsync(currentUserId.Value.ToString());
            if (client is not Client user)
                return NotFound<ClientResponse>();

            var emailChanged = !string.IsNullOrWhiteSpace(request.Email)
                && !request.Email.Trim().Equals(user.Email, StringComparison.OrdinalIgnoreCase);

            if (emailChanged)
            {
                var normalizedEmail = request.Email.Trim().ToUpperInvariant();
                var emailExists = await _userManager.Users
                    .AnyAsync(u => u.NormalizedEmail == normalizedEmail && u.Id != user.Id, cancellationToken);

                if (emailExists)
                    return BadRequest<ClientResponse>((string)_sharedResources[SharedResourcesKeys.EmailIsExist]);
            }

            if (!string.IsNullOrWhiteSpace(request.NationalId))
            {
                var nationalIdExists = await _userManager.Users
                    .OfType<Client>()
                    .AnyAsync(u => u.NationalId == request.NationalId.Trim() && u.Id != user.Id, cancellationToken);

                if (nationalIdExists)
                    return BadRequest<ClientResponse>((string)_sharedResources[SharedResourcesKeys.AlreadyExists]);
            }

            user.Name = request.Name.Trim();
            user.NationalId = string.IsNullOrWhiteSpace(request.NationalId) ? null : request.NationalId.Trim();
            user.PhoneNumber = request.Phone;
            user.Address = request.Address;
            user.City = request.City;
            user.DateOfBirth = request.DateOfBirth;
            user.Gender = request.Gender;
            user.Occupation = request.Occupation;
            user.Employer = request.Employer;
            user.MaritalStatus = request.MaritalStatus;
            user.PreferredContact = request.PreferredContact;
            user.Notes = request.Notes;
            if (!string.IsNullOrWhiteSpace(request.ImageUrl))
                user.ImageUrl = request.ImageUrl;
            user.UpdatedAt = DateTime.UtcNow;

            if (emailChanged)
            {
                user.Email = request.Email.Trim();
                user.UserName = request.Email.Trim();
                user.NormalizedEmail = request.Email.Trim().ToUpperInvariant();
                user.NormalizedUserName = request.Email.Trim().ToUpperInvariant();
                user.EmailConfirmed = false;
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var errors = string.Join(", ", updateResult.Errors.Select(e => e.Description));
                return BadRequest<ClientResponse>(errors);
            }

            var response = _mapper.Map<ClientResponse>(user);

            if (emailChanged)
            {
                await SendEmailConfirmationAsync(user);
                return Success(response, message: "تم تحديث بياناتك بنجاح. تحقق من بريدك الإلكتروني الجديد لتأكيده.");
            }

            return Success(response);
        }
        #endregion

        #region Private Functions
        private async Task SendEmailConfirmationAsync(Client user)
        {
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
                return;

            var urlActionContext = new UrlActionContext
            {
                Action = "ConfirmEmail",
                Controller = "ConfirmEmail",
                Values = new
                {
                    userId = (await _mediator.Send(new EncryptionProviderCommand { Data = user.Id.ToString() })).Data,
                    code = (await _mediator.Send(new EncryptionProviderCommand { Data = code })).Data
                }
            };

            var returnUrl = httpContext.Request.Scheme + "://" + httpContext.Request.Host + _urlHelper.Action(urlActionContext);

            var message = $"تم تغيير بريدك الإلكتروني بنجاح. إذا قمت بهذا التغيير، اضغط على الرابط التالي لتأكيد بريدك الإلكتروني الجديد: <a href='{returnUrl}'>تأكيد البريد الإلكتروني</a>";

            await _mediator.Send(new SendEmailCommand
            {
                Email = user.Email!,
                Message = message,
                Subject = "تأكيد بريدك الإلكتروني الجديد"
            });
        }
        #endregion
    }
}
