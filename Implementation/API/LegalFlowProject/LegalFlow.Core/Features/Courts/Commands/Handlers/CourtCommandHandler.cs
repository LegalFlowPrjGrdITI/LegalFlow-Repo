
namespace LegalFlow.Core.Features.Courts.Commands.Handlers
{
    public class CourtCommandHandler : ResponseHandler,
        IRequestHandler<AddCourtCommand, Response<string>>,
        IRequestHandler<EditCourtCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public CourtCommandHandler(IStringLocalizer<SharedResources> stringLocalizer, IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(AddCourtCommand request, CancellationToken cancellationToken)
        {
            var court = new Entities.Models.Court
            {
                Name = request.Name.Trim(),
                Location = request.Location
            };

            await _repositoryManager.CourtRepository.AddAsync(court);

            if (request.CaseId != Guid.Empty)
            {
                var caseEntity = await _repositoryManager.CaseRepository
                    .GetTableAsTracking()
                    .FirstOrDefaultAsync(c => c.Id == request.CaseId, cancellationToken);

                if (caseEntity == null) return NotFound<string>();

                caseEntity.CourtId = court.Id;
                caseEntity.UpdatedAt = DateTime.UtcNow;
            }

            await _repositoryManager.CourtRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Added]);
        }

        public async Task<Response<string>> Handle(EditCourtCommand request, CancellationToken cancellationToken)
        {
            var court = await _repositoryManager.CourtRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (court == null) return NotFound<string>();

            court.Name = request.Name.Trim();
            court.Location = request.Location;

            await _repositoryManager.CourtRepository.UpdateAsync(court);
            await _repositoryManager.CourtRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }
    }
}