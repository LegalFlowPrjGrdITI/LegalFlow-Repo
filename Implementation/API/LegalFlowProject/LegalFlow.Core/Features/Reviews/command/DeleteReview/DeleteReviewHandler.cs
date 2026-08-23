namespace LegalFlow.Core.Features.Reviews.command.DeleteReview
{
    public class DeleteReviewHandler
        : IRequestHandler<DeleteReviewCommand, bool>
    {
        private readonly IRepositoryManager repositoryManager;
        private readonly IHttpContextAccessor httpContextAccessor;

        public DeleteReviewHandler(
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor)
        {
            this.repositoryManager = repositoryManager;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> Handle(
            DeleteReviewCommand request,
            CancellationToken cancellationToken)
        {
            var currentUserId =
                CurrentUserHelper.GetCurrentUserId(httpContextAccessor);

            if (currentUserId == null)
                return false;

            var review =
                await repositoryManager.ReviewRepository
                    .GetByIdAsync(request.Id);

            // العميل يقدر يمسح تقييمه هو بس
            if (review == null || review.ClientId != currentUserId.Value)
                return false;

            await repositoryManager.ReviewRepository.DeleteAsync(review);

            await repositoryManager.SaveChangesAsync();

            return true;
        }
    }
}
