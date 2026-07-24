using LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Models;
using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;
using Microsoft.IdentityModel.JsonWebTokens;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Handlers
{
    public class CaseCommandHandler : ResponseHandler,
    IRequestHandler<AddCaseCommand, Response<CaseResponse>>,
    IRequestHandler<EditCaseCommand, Response<string>>,
    IRequestHandler<DeleteCaseCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CaseCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
        {
            _mapper = mapper;
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Response<CaseResponse>> Handle(AddCaseCommand request, CancellationToken cancellationToken)
        {
            var userId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (userId == null) return Unauthorized<CaseResponse>();

            try
            {
                var newCase = new Entities.Models.Case
                {
                    Number = await GenerateCaseNumberAsync(),
                    Title = request.Title.Trim(),
                    Type = request.Type.Trim(),
                    RiskLevel = request.RiskLevel,
                    Status = request.Status ??  Entities.Enums.CaseStatus.Draft,
                    StartDate = request.StartDate,
                    Description = request.Description,
                    CreatedByUserId = userId.Value,
                    Notes = request.Notes
                };

                await _repositoryManager.CaseRepository.AddAsync(newCase);
                await _repositoryManager.CaseRepository.SaveChangesAsync();

                return Created(_mapper.Map<CaseResponse>(newCase));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"-------------------- DATABASE ERROR: {ex.Message}");
                return BadRequest<CaseResponse>(ex.Message); 
            }
        }
        public async Task<Response<string>> Handle(EditCaseCommand request, CancellationToken cancellationToken)
        {
            var existingCase = await _repositoryManager.CaseRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (existingCase == null) return NotFound<string>();

            existingCase.Title = request.Title.Trim();
            existingCase.Type = request.Type.Trim();
            existingCase.RiskLevel = request.RiskLevel;
            existingCase.Status = request.Status;
            existingCase.StartDate = request.StartDate;
            existingCase.EndDate = request.EndDate;
            existingCase.Description = request.Description;
            existingCase.UpdatedAt = DateTime.UtcNow;

            await _repositoryManager.CaseRepository.UpdateAsync(existingCase);
            await _repositoryManager.CaseRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }

        public async Task<Response<string>> Handle(DeleteCaseCommand request, CancellationToken cancellationToken)
        {
            var existingCase = await _repositoryManager.CaseRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (existingCase == null) return NotFound<string>();

            await _repositoryManager.CaseRepository.DeleteAsync(existingCase);
            await _repositoryManager.CaseRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Deleted]);
        }

        //private Guid? GetCurrentUserId()
        //{
        //    var user = _httpContextAccessor.HttpContext?.User;
        //    if (user == null) return null;

        //    var idClaim = user.FindFirst("Id")?.Value                      // ← الأولوية لده، ده اللي في توكنك فعليًا
        //               ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value
        //               ?? user.FindFirst("nameid")?.Value;

        //    return Guid.TryParse(idClaim, out var id) ? id : null;
        //}

        private async Task<string> GenerateCaseNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var countThisYear = await _repositoryManager.CaseRepository
                .GetTableNoTracking()
                .CountAsync(c => c.CreatedAt.Year == year);

            return $"#{year}-{(countThisYear + 1):D3}";
        }
    }
}
