using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyersList;

internal class GetLawyersListHandler : IRequestHandler<GetLawyersListAssignQuery, Response<List<LawyersList>>>
{
    public IRepositoryManager _repositoryManager;
    public IMapper _mapper;
    public IHttpContextAccessor _httpContextAccessor;
    public UserManager<User> _userManager;
    public GetLawyersListHandler(IRepositoryManager manager, IMapper mapper, IHttpContextAccessor httpContextAccessor, UserManager<User> userManager)
    {

        _repositoryManager = manager;
        _mapper = mapper;
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
    }

    //public async Task<Response<LawyerDetails>> Handle(GetLawyersListQuery request, CancellationToken cancellationToken)
    //{


    //    var lawyer = await _repositoryManager.LawyerRepository.GetByIdAsync(request.id);

    //    if (lawyer == null)
    //    {
    //        return new Response<LawyerDetails>("Lawyer not found.");
    //    }

    //    var lawyerDto = _mapper.Map<LawyerDetails>(lawyer);

    //    return new Response<LawyerDetails>(
    //        lawyerDto,
    //        "Request completed successfully.");




    //}

    public async Task<Response<List<LawyersList>>> Handle(GetLawyersListAssignQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);

        var isAdmin = false;
        if (currentUserId != null)
        {
            var user = await _userManager.FindByIdAsync(currentUserId.Value.ToString());
            if (user != null)
            {
                var roles = await _userManager.GetRolesAsync(user);
                isAdmin = roles.Contains(nameof(UserRole.Admin));
            }
        }

        List<Lawyer> lawyers;
        if (isAdmin)
        {
            lawyers = await _repositoryManager.LawyerRepository.GetTableNoTracking().ToListAsync(cancellationToken);
        }
        else
        {
            var currentLawyer = await _repositoryManager.LawyerRepository
                .GetTableNoTracking()
                .FirstOrDefaultAsync(l => l.Id == currentUserId, cancellationToken);

            if (currentLawyer?.SupervisorLawyerId != null)
            {
                // Sub-lawyer: supervisor + self + fellow sub-lawyers (self excluded below)
                var supervisorId = currentLawyer.SupervisorLawyerId.Value;
                lawyers = await _repositoryManager.LawyerRepository.GetTableNoTracking()
                    .Where(l => l.Id != currentUserId && (l.Id == supervisorId || l.SupervisorLawyerId == supervisorId))
                    .ToListAsync(cancellationToken);
            }
            else
            {
                // Supervisor: self + own sub-lawyers
                lawyers = await _repositoryManager.LawyerRepository.GetTableNoTracking()
                    .Where(l => l.Id == currentUserId || l.SupervisorLawyerId == currentUserId)
                    .ToListAsync(cancellationToken);
            }
        }

        var lawyerDto = _mapper.Map<List<LawyersList>>(lawyers);

        return new Response<List<LawyersList>>(
            lawyerDto,
            "Request completed successfully.")
        { StatusCode = HttpStatusCode.OK };


    }
}
