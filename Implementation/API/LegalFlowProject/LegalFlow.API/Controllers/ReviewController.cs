using LegalFlow.Core.Features.Reviews.command.CreateReview;
using LegalFlow.Core.Features.Reviews.command.DeleteReview;
using LegalFlow.Core.Features.Reviews.command.UpdateReview;
namespace LegalFlow.API.Controllers
{

    [AllowAnonymous]

    public class ReviewController : AppControllerBase
    {
        [HttpPost(Routing.ReviewRouting.Create)]
        public async Task<IActionResult> Create(
    CreateReviewCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result)
                return BadRequest();

            return Ok();
        }


        [HttpPut(Routing.ReviewRouting.Update)]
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
