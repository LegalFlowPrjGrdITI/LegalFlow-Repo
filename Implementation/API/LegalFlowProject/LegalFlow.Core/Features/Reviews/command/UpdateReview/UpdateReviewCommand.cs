using MediatR;

namespace LegalFlow.Core.Features.Reviews.command.UpdateReview
{
    public class UpdateReviewCommand : IRequest<bool>
    {
        public Guid Id { get; set; }

        public int Rate { get; set; }

        public string Comment { get; set; } = string.Empty;
    }
}