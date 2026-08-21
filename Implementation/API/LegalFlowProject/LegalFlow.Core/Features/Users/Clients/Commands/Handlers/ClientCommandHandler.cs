using LegalFlow.Core.Features.Users.Clients.Commands.Models;
using LegalFlow.Core.Features.Users.Clients.Queries.Results;
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.Users.Clients.Commands.Handlers
{
    public class ClientCommandHandler : ResponseHandler,
        IRequestHandler<AddClientCommand, Response<ClientResponse>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        private readonly EmailSettings _emailSettings;

        public ClientCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IMediator mediator,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor,
            UserManager<User> userManager,
            IOptions<EmailSettings> emailSettings) : base(stringLocalizer)
        {
            _mapper = mapper;
            _mediator = mediator;
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _emailSettings = emailSettings.Value;
        }

        public async Task<Response<ClientResponse>> Handle(AddClientCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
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

            await _userManager.AddToRoleAsync(client, nameof(UserRole.TempClient));

            if (request.SendInvite && !string.IsNullOrWhiteSpace(request.Email))
            {
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(client);

                 var encryptedUserId = (await _mediator.Send(new EncryptionProviderCommand { Data = client.Id.ToString() })).Data;
                var encryptedCode = (await _mediator.Send(new EncryptionProviderCommand { Data = code })).Data;

                var angularHost = _emailSettings.AngularBaseUrl ?? "http://localhost:4200";
                var returnUrl = $"{angularHost}/auth/confirm-invitation?userId={Uri.EscapeDataString(encryptedUserId)}&code={Uri.EscapeDataString(encryptedCode)}";
                System.Diagnostics.Debug.WriteLine($"\n\n >>> USER_ID: {encryptedUserId} \n >>> CODE: {encryptedCode} \n\n");
                await _mediator.Send(new SendEmailCommand
                {
                    Email = client.Email!,
                    Message = $"محاميك دعاك على منصة LegalFlow. اضغط هنا لتأكيد بريدك الإلكتروني وإكمال بيانات حسابك وتعيين كلمة المرور الخاصة بك: <a href='{returnUrl}'>تفعيل الحساب وتعيين كلمة المرور</a>",
                    Subject = "دعوة لإكمال حسابك على LegalFlow"
                });
            }

            return Created(_mapper.Map<ClientResponse>(client));
        }

        private static string GenerateTempPassword()
        {
            return $"Tmp#{Guid.NewGuid():N}".Substring(0, 16);
        }
    }
}