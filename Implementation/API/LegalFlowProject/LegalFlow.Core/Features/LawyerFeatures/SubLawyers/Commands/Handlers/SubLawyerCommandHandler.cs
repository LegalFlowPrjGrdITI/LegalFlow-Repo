using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Commands.Models;
using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Results;
using LegalFlow.Core.Features.Users.SubLawyers.Commands.Models;
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Commands.Handlers;

public class SubLawyerCommandHandler : ResponseHandler,
    IRequestHandler<CreateSubLawyerCommand, Response<SubLawyerResponse>>,
    IRequestHandler<EditSubLawyerCommand, Response<string>>,
    IRequestHandler<DeleteSubLawyerCommand, Response<string>>,
    IRequestHandler<ChangeSubLawyerStatusCommand, Response<string>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<User> _userManager;

    public SubLawyerCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IMapper mapper,
        IRepositoryManager repositoryManager,
        IHttpContextAccessor httpContextAccessor,
        UserManager<User> userManager) : base(stringLocalizer)
    {
        _mapper = mapper;
        _sharedResources = stringLocalizer;
        _repositoryManager = repositoryManager;
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
    }

    public async Task<Response<SubLawyerResponse>> Handle(CreateSubLawyerCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<SubLawyerResponse>();

        var supervisor = await GetCurrentLawyer(currentUserId.Value, cancellationToken);
        if (supervisor == null) return Unauthorized<SubLawyerResponse>();
        if (supervisor.SupervisorLawyerId != null)
            return BadRequest<SubLawyerResponse>((string)_sharedResources[SharedResourcesKeys.UnAuthorized]);

        var existing = await _userManager.FindByEmailAsync(request.Email);
        if (existing != null)
            return BadRequest<SubLawyerResponse>((string)_sharedResources[SharedResourcesKeys.EmailIsExist]);

        var subLawyer = new Lawyer
        {
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Name = request.Name.Trim(),
            OfficeName = string.IsNullOrWhiteSpace(request.OfficeName) ? supervisor.OfficeName : request.OfficeName,
            OfficePhone = string.IsNullOrWhiteSpace(request.OfficePhone) ? supervisor.OfficePhone : request.OfficePhone,
            OfficeAddress = string.IsNullOrWhiteSpace(request.OfficeAddress) ? supervisor.OfficeAddress : request.OfficeAddress,
            Government = string.IsNullOrWhiteSpace(request.Government) ? supervisor.Government : request.Government,
            BarNumber = request.BarNumber ?? string.Empty,
            Rate = request.Rate,
            ExperienceYears = request.ExperienceYears,
            Bio = request.Bio,
            Availability = request.Availability,
            SupervisorLawyerId = currentUserId.Value,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        subLawyer.EmailConfirmed = true;

        var tempPassword = GenerateTempPassword();
        var createResult = await _userManager.CreateAsync(subLawyer, tempPassword);
        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
            return BadRequest<SubLawyerResponse>(errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(subLawyer, nameof(UserRole.Lawyer));
        if (!roleResult.Succeeded)
        {
            var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
            return BadRequest<SubLawyerResponse>(errors);
        }

        var response = _mapper.Map<SubLawyerResponse>(subLawyer);
        response.TemporaryPassword = tempPassword;

        return Created(response);
    }

    public async Task<Response<string>> Handle(EditSubLawyerCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<string>();

        var supervisor = await GetCurrentLawyer(currentUserId.Value, cancellationToken);
        if (supervisor == null) return Unauthorized<string>();
        if (supervisor.SupervisorLawyerId != null)
            return BadRequest<string>((string)_sharedResources[SharedResourcesKeys.UnAuthorized]);

        var subLawyer = await _repositoryManager.LawyerRepository.GetTableAsTracking()
            .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken);

        if (subLawyer == null) return NotFound<string>();
        if (subLawyer.SupervisorLawyerId != currentUserId.Value)
            return BadRequest<string>((string)_sharedResources[SharedResourcesKeys.UnAuthorized]);

        subLawyer.Name = request.Name.Trim();
        subLawyer.Email = request.Email;
        subLawyer.PhoneNumber = request.PhoneNumber;
        subLawyer.OfficeName = string.IsNullOrWhiteSpace(request.OfficeName) ? supervisor.OfficeName : request.OfficeName;
        subLawyer.OfficePhone = string.IsNullOrWhiteSpace(request.OfficePhone) ? supervisor.OfficePhone : request.OfficePhone;
        subLawyer.OfficeAddress = string.IsNullOrWhiteSpace(request.OfficeAddress) ? supervisor.OfficeAddress : request.OfficeAddress;
        subLawyer.Government = string.IsNullOrWhiteSpace(request.Government) ? supervisor.Government : request.Government; subLawyer.BarNumber = request.BarNumber ?? string.Empty;
        subLawyer.Rate = request.Rate;
        subLawyer.ExperienceYears = request.ExperienceYears;
        subLawyer.Bio = request.Bio;
        subLawyer.Availability = request.Availability;

        string? tempPassword = null;
        if (request.ResetPassword)
        {
            tempPassword = GenerateTempPassword();

            var removeResult = await _userManager.RemovePasswordAsync(subLawyer);
            if (!removeResult.Succeeded)
                return BadRequest<string>(string.Join(", ", removeResult.Errors.Select(e => e.Description)));

            var addResult = await _userManager.AddPasswordAsync(subLawyer, tempPassword);
            if (!addResult.Succeeded)
                return BadRequest<string>(string.Join(", ", addResult.Errors.Select(e => e.Description)));
        }

        await _repositoryManager.SaveChangesAsync();

        return tempPassword == null
            ? Success((string)_sharedResources[SharedResourcesKeys.Updated])
            : Success((string)_sharedResources[SharedResourcesKeys.Updated], Meta: new { TemporaryPassword = tempPassword });
    }

    public async Task<Response<string>> Handle(DeleteSubLawyerCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<string>();

        var supervisor = await GetCurrentLawyer(currentUserId.Value, cancellationToken);
        if (supervisor == null) return Unauthorized<string>();
        if (supervisor.SupervisorLawyerId != null)
            return BadRequest<string>((string)_sharedResources[SharedResourcesKeys.UnAuthorized]);

        var subLawyer = await _repositoryManager.LawyerRepository.GetTableAsTracking()
            .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken);

        if (subLawyer == null) return NotFound<string>();
        if (subLawyer.SupervisorLawyerId != currentUserId.Value)
            return BadRequest<string>((string)_sharedResources[SharedResourcesKeys.UnAuthorized]);

        subLawyer.Status = UserStatus.Deactivated;

        await _repositoryManager.SaveChangesAsync();

        return Success((string)_sharedResources[SharedResourcesKeys.Deleted]);
    }

    private async Task<Lawyer?> GetCurrentLawyer(Guid userId, CancellationToken cancellationToken)
    {
        return await _repositoryManager.LawyerRepository.GetTableNoTracking()
            .FirstOrDefaultAsync(l => l.Id == userId, cancellationToken);
    }

    private static string GenerateTempPassword()
    {
        return $"Tmp#{Guid.NewGuid():N}".Substring(0, 16);
    }

    public async Task<Response<string>> Handle(ChangeSubLawyerStatusCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<string>();

        var supervisor = await GetCurrentLawyer(currentUserId.Value, cancellationToken);
        if (supervisor == null) return Unauthorized<string>();
        if (supervisor.SupervisorLawyerId != null)
            return BadRequest<string>((string)_sharedResources[SharedResourcesKeys.UnAuthorized]);

        var subLawyer = await _repositoryManager.LawyerRepository.GetTableAsTracking()
            .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken);

        if (subLawyer == null) return NotFound<string>();

        if (subLawyer.SupervisorLawyerId != currentUserId.Value)
            return BadRequest<string>((string)_sharedResources[SharedResourcesKeys.UnAuthorized]);

        subLawyer.Status = request.Status;
        await _repositoryManager.SaveChangesAsync();

        return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
    }
}
