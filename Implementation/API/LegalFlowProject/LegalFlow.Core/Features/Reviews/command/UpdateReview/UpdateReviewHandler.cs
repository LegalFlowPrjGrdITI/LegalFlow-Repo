using LegalFlow.Infrastructure.Repository.Base;
using MediatR;

namespace LegalFlow.Core.Features.Reviews.command.UpdateReview
{
    public class UpdateReviewHandler
        : IRequestHandler<UpdateReviewCommand, bool>
    {
        private readonly IRepositoryManager repositoryManager;

        public UpdateReviewHandler(
            IRepositoryManager repositoryManager)
        {
            this.repositoryManager = repositoryManager;
        }

        public async Task<bool> Handle(
            UpdateReviewCommand request,
            CancellationToken cancellationToken)
        {
            var review =
                await repositoryManager.ReviewRepository
                    .GetByIdAsync(request.Id);

            if (review == null)
                return false;

            review.Rate = request.Rate;
            review.Body = request.Comment;

            await repositoryManager.SaveChangesAsync();

            return true;
        }
    }
}