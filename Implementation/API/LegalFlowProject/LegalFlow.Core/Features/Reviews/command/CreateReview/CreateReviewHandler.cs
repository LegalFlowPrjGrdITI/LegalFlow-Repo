using LegalFlow.Core.Features.Reviews.command.CreateReview;
using LegalFlow.Entities.Models;
using LegalFlow.Infrastructure.Repository.Base;
using MediatR;

namespace LegalFlow.Core.Features.Reviews.Commands.CreateReview
{
    public class CreateReviewHandler
        : IRequestHandler<CreateReviewCommand, bool>
    {
        private readonly IRepositoryManager repositoryManager;

        public CreateReviewHandler(
            IRepositoryManager repositoryManager)
        {
            this.repositoryManager = repositoryManager;
        }

        public async Task<bool> Handle(
            CreateReviewCommand request,
            CancellationToken cancellationToken)
        {
            // Validate rating
            if (request.Rating < 1 || request.Rating > 5)
            {
                return false;
            }

            var review = new Review
            {
                Id = Guid.NewGuid(),

                LawyerId = request.LawyerId,

                ClientId = request.ClientId,

                Rate = request.Rating,

                Body = request.Comment,

                CreatedAt = DateTime.UtcNow
            };

            repositoryManager.ReviewRepository.AddAsync(review);

            await repositoryManager.SaveChangesAsync();

            return true;
        }
    }
}