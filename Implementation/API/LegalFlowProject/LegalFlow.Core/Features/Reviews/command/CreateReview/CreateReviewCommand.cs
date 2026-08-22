namespace LegalFlow.Core.Features.Reviews.command.CreateReview
{
    public class CreateReviewCommand : IRequest<Response<string>>
    {
        public Guid LawyerId { get; set; }

        // ملاحظة: الـ ClientId اتشال عن قصد.
        // العميل بيتحدد من الـ JWT جوه الـ Handler عشان محدش يقدر يقيّم باسم عميل تاني.

        public int Rating { get; set; }

        public string? Comment { get; set; }
    }
}
