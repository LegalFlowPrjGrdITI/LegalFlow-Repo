namespace LegalFlow.Core.Features.Reviews.command.UpdateReview
{
    public class UpdateReviewHandler
        : IRequestHandler<UpdateReviewCommand, bool>
    {
        private readonly IRepositoryManager repositoryManager;
        private readonly IHttpContextAccessor httpContextAccessor;

        public UpdateReviewHandler(
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor)
        {
            this.repositoryManager = repositoryManager;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> Handle(
            UpdateReviewCommand request,
            CancellationToken cancellationToken)
        {
            var currentUserId =
                CurrentUserHelper.GetCurrentUserId(httpContextAccessor);

            if (currentUserId == null)
                return false;

            var review =
                await repositoryManager.ReviewRepository
                    .GetByIdAsync(request.Id);

            // العميل يقدر يعدّل تقييمه هو بس
            if (review == null || review.ClientId != currentUserId.Value)
                return false;

            review.Rate = request.Rate;
            review.Body = request.Comment;
            review.UpdatedByUserId = currentUserId.Value;

            await repositoryManager.SaveChangesAsync();

            return true;
        }
    }
}
