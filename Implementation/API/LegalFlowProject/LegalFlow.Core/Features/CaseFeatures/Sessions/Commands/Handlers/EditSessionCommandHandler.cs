using LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Handlers
{
    public class EditSessionCommandHandler : ResponseHandler,
        IRequestHandler<EditSessionCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public EditSessionCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(EditSessionCommand request, CancellationToken cancellationToken)
        {
            var session = await _repositoryManager.SessionRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

            if (session == null) return NotFound<string>();

            session.Number = request.Number.Trim();
            session.Title = request.Title.Trim();
            session.Notes = request.Notes;
            session.Date = request.Date;
            session.StartAt = request.StartAt;
            session.EndAt = request.EndAt;
            session.Location = request.Location;
            session.Type = request.Type;
            session.Status = request.Status;

            await _repositoryManager.SessionRepository.UpdateAsync(session);
            await _repositoryManager.SessionRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }
    }
}
