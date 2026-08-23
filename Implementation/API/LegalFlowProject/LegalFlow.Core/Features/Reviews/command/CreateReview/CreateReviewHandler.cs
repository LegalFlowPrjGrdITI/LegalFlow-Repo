using LegalFlow.Core.Features.Reviews.command.CreateReview;
using LegalFlow.Entities.Enums;
using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Features.Reviews.Commands.CreateReview
{
    public class CreateReviewHandler : ResponseHandler,
        IRequestHandler<CreateReviewCommand, Response<string>>
    {
        #region Fields
        private readonly IRepositoryManager _repositoryManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        #endregion

        #region Constructors
        public CreateReviewHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
        {
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
        }
        #endregion

        #region Handle Functions
        public async Task<Response<string>> Handle(
            CreateReviewCommand request,
            CancellationToken cancellationToken)
        {
            // العميل بيتحدد من التوكن مش من الـ body
            var clientId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);

            if (clientId == null)
                return Unauthorized<string>();

            if (request.Rating < 1 || request.Rating > 5)
                return BadRequest<string>("التقييم يجب أن يكون بين 1 و 5.");

            var lawyerExists = await _repositoryManager.LawyerRepository
                .GetTableNoTracking()
                .AnyAsync(l => l.Id == request.LawyerId, cancellationToken);

            if (!lawyerExists)
                return NotFound<string>("المحامي غير موجود.");

            // الشرط الأساسي: لازم يكون فيه تعامل فعلي بين العميل والمحامي
            var hasWorkedTogether = await HasWorkedWithLawyerAsync(
                clientId.Value,
                request.LawyerId,
                cancellationToken);

            if (!hasWorkedTogether)
                return BadRequest<string>(
                    "لا يمكنك تقييم هذا المحامي لأنه لم يسبق لك التعامل معه. التقييم متاح فقط بعد قضية مشتركة أو استشارة تمت الموافقة عليها.");

            var review = new Review
            {
                Id = Guid.NewGuid(),
                LawyerId = request.LawyerId,
                ClientId = clientId.Value,
                Rate = request.Rating,
                Body = request.Comment ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = clientId.Value
            };

            await _repositoryManager.ReviewRepository.AddAsync(review);
            await _repositoryManager.SaveChangesAsync();

            return Created<string>(null!);
        }
        #endregion

        #region Helpers

        /// <summary>
        /// بيتأكد إن فيه علاقة عمل فعلية بين العميل والمحامي:
        /// إما قضية مشتركة، أو استشارة المحامي وافق عليها / اكتملت.
        /// </summary>
        private async Task<bool> HasWorkedWithLawyerAsync(
            Guid clientId,
            Guid lawyerId,
            CancellationToken cancellationToken)
        {
            // (1) قضية مشتركة: العميل متعيّن عليها، والمحامي متعيّن عليها أو هو اللي أنشأها
            var hasSharedCase = await _repositoryManager.CaseRepository
                .GetTableNoTracking()
                .AnyAsync(c =>
                    c.CaseAssignments.Any(ca =>
                        ca.RecipientType == RecipientType.Client &&
                        ca.ClientId == clientId &&
                        ca.Status != AssignmentStatus.Rejected &&
                        ca.Status != AssignmentStatus.Unassigned &&
                        ca.UnassignedAt == null)
                    &&
                    (c.CreatedByUserId == lawyerId ||
                     c.CaseAssignments.Any(ca =>
                        ca.RecipientType == RecipientType.Lawyer &&
                        ca.LawyerId == lawyerId &&
                        ca.Status != AssignmentStatus.Rejected &&
                        ca.Status != AssignmentStatus.Unassigned &&
                        ca.UnassignedAt == null)),
                    cancellationToken);

            if (hasSharedCase)
                return true;

            // (2) استشارة بينهم المحامي وافق عليها أو اتقفلت كـ Completed
            return await _repositoryManager.ConsultationRepository
                .GetTableNoTracking()
                .AnyAsync(c =>
                    c.ClientId == clientId &&
                    c.LawyerId == lawyerId &&
                    (c.Status == ConsultationStatus.Approved ||
                     c.Status == ConsultationStatus.Completed),
                    cancellationToken);
        }
        #endregion
    }
}
