using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Reviews.command.CreateReview
{
    public class CreateReviewCommand : IRequest<bool>
    {
        public Guid LawyerId { get; set; }

        public Guid ClientId { get; set; }

        public int Rating { get; set; }

        public string? Comment { get; set; }

       

    }
}
