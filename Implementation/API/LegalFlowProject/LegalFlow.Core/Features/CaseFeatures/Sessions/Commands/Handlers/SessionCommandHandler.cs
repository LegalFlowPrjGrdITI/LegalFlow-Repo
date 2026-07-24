using LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Handlers
{
    public class SessionCommandHandler : ResponseHandler, IRequestHandler<AddSessionCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public SessionCommandHandler(IStringLocalizer<SharedResources> stringLocalizer, IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(AddSessionCommand request, CancellationToken cancellationToken)
        {
            var caseExists = await _repositoryManager.CaseRepository.GetTableNoTracking()
                .AnyAsync(c => c.Id == request.CaseId, cancellationToken);
            if (!caseExists) return NotFound<string>();

            var session = new Entities.Models.Session
            {
                CaseId = request.CaseId,
                Number = request.Number.Trim(),
                Date = request.Date,
                StartAt = request.StartAt,
                EndAt = request.EndAt,
                Notes = request.Notes,
                Title = request.Title.Trim(),
                Type = request.Type,
                Location = request.Location,
                Status = request.Status,
            };

            await _repositoryManager.SessionRepository.AddAsync(session);
            await _repositoryManager.SessionRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Added]);
        }
    }
}