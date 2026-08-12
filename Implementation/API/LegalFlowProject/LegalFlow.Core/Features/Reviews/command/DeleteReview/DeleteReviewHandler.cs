using LegalFlow.Infrastructure.Repository.Base;
using MediatR;

namespace LegalFlow.Core.Features.Reviews.command.DeleteReview
{
    public class DeleteReviewHandler
        : IRequestHandler<DeleteReviewCommand, bool>
    {
        private readonly IRepositoryManager repositoryManager;

        public DeleteReviewHandler(
            IRepositoryManager repositoryManager)
        {
            this.repositoryManager = repositoryManager;
        }

        public async Task<bool> Handle(
            DeleteReviewCommand request,
            CancellationToken cancellationToken)
        {
            var review =
                await repositoryManager.ReviewRepository
                    .GetByIdAsync(request.Id);

            if (review == null)
                return false;

            repositoryManager.ReviewRepository.DeleteAsync(review);

            await repositoryManager.SaveChangesAsync();

            return true;
        }
    }
}