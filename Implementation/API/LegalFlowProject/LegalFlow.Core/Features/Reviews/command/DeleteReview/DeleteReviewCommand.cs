using MediatR;

namespace LegalFlow.Core.Features.Reviews.command.DeleteReview
{
    public class DeleteReviewCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }
}