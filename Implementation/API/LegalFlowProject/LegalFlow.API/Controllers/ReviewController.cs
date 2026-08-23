using LegalFlow.Core.Features.Reviews.command.CreateReview;
using LegalFlow.Core.Features.Reviews.command.DeleteReview;
using LegalFlow.Core.Features.Reviews.command.UpdateReview;

namespace LegalFlow.API.Controllers
{
    public class ReviewController : AppControllerBase
    {
        // العميل بس هو اللي يقدر يقيّم، والـ Handler بيتأكد إنه فعلاً اتعامل مع المحامي
        [HttpPost(Routing.ReviewRouting.Create)]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> Create(CreateReviewCommand command)
        {
            return NewResult(await _mediator.Send(command));
        }


        [HttpPut(Routing.ReviewRouting.Update)]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateReviewCommand command)
        {
            if (id != command.Id)
                return BadRequest("Review ID mismatch.");

            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpDelete(Routing.ReviewRouting.Delete)]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteReviewCommand
            {
                Id = id
            };

            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return NoContent();
        }

    }
}
