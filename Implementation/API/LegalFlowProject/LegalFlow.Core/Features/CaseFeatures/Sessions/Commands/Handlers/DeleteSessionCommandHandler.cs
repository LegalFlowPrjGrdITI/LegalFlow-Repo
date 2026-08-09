using LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Handlers
{
    public class DeleteSessionCommandHandler : ResponseHandler,
        IRequestHandler<DeleteSessionCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public DeleteSessionCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(DeleteSessionCommand request, CancellationToken cancellationToken)
        {
            var session = await _repositoryManager.SessionRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

            if (session == null) return NotFound<string>();

            var documents = await _repositoryManager.DocumentRepository
                .GetTableNoTracking()
                .Where(d => d.SessionId == request.Id)
                .ToListAsync(cancellationToken);

            foreach (var document in documents)
            {
                document.DetachFromSession();
                await _repositoryManager.DocumentRepository.UpdateAsync(document);
            }

            await _repositoryManager.SessionRepository.DeleteAsync(session);
            await _repositoryManager.SessionRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }
    }
}
