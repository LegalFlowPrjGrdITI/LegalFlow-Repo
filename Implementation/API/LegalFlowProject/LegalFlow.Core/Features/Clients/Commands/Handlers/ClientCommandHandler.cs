using LegalFlow.Core.Features.Clients.Commands.Models;
using LegalFlow.Core.Features.Clients.Queries.Results;
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.Clients.Commands.Handlers
{
    public class ClientCommandHandler : ResponseHandler,
        IRequestHandler<AddClientCommand, Response<ClientResponse>>

    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IUrlHelper _urlHelper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
     
        public ClientCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IMediator mediator,
            IUrlHelper urlHelper,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor,
            UserManager<User> userManager) : base(stringLocalizer)
        {
            _mapper = mapper;
            _mediator = mediator;
            _urlHelper = urlHelper;
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }
        public async Task<Response<ClientResponse>> Handle(AddClientCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null) return Unauthorized<ClientResponse>();

            var existing = await _repositoryManager.ClientRepository
                .GetTableNoTracking()
                .FirstOrDefaultAsync(c => c.NationalId == request.NationalId, cancellationToken);

            if (existing != null)
                return BadRequest<ClientResponse>((string)_sharedResources[SharedResourcesKeys.AlreadyExists]);

            var generatedUserName = !string.IsNullOrWhiteSpace(request.Email)
                ? request.Email
                : $"client_{request.NationalId}";

            var client = new Client
            {
                UserName = generatedUserName,
                Email = request.Email,
                PhoneNumber = request.Phone,
                Name = request.Name.Trim(),
                NationalId = request.NationalId.Trim(),
                Address = request.Address,
                City = request.City,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                Occupation = request.Occupation,
                Employer = request.Employer,
                MaritalStatus = request.MaritalStatus,
                Notes = request.Notes,
                CreatedByUserId = currentUserId.Value,
                Status = UserStatus.Pending,   
                CreatedAt = DateTime.UtcNow
            };

            var tempPassword = GenerateTempPassword();
            var createResult = await _userManager.CreateAsync(client, tempPassword);
            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                return BadRequest<ClientResponse>(errors);
            }

            if (request.SendInvite && !string.IsNullOrWhiteSpace(request.Email))
            {
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(client);
                var httpContext = _httpContextAccessor.HttpContext!;
                var urlActionContext = new UrlActionContext
                {
                    Action = "ConfirmEmail",
                    Controller = "Authentication",
                    Values = new
                    {
                        userId = (await _mediator.Send(new EncryptionProviderCommand { Data = client.Id.ToString() })).Data,
                        code = (await _mediator.Send(new EncryptionProviderCommand { Data = code })).Data
                    }
                };
                var returnUrl = httpContext.Request.Scheme + "://" + httpContext.Request.Host + _urlHelper.Action(urlActionContext);

                await _mediator.Send(new SendEmailCommand
                {
                    Email = client.Email!,
                    Message = $"محاميك دعاك على منصة LegalFlow. اضغطي هنا لتأكيد بريدك وإكمال بياناتك: <a href='{returnUrl}'>تأكيد الحساب</a>",
                    Subject = "دعوة لإكمال حسابك على LegalFlow"
                });
            }
 

            //if (request.SendInvite && !string.IsNullOrWhiteSpace(request.Email))
            //{
            //    var confirmToken = await _userManager.GenerateEmailConfirmationTokenAsync(client);
            //}

            return Created(_mapper.Map<ClientResponse>(client));
        }

        private Guid? GetCurrentUserId()
        {
            var idClaim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            return Guid.TryParse(idClaim, out var id) ? id : null;
        }

        private static string GenerateTempPassword()
        {
            return $"Tmp#{Guid.NewGuid():N}".Substring(0, 16);
        }
    }
}
