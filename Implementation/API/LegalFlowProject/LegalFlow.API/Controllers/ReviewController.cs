using LegalFlow.Core.Features.Reviews.command.CreateReview;
using LegalFlow.Core.Features.Reviews.command.DeleteReview;
using LegalFlow.Core.Features.Reviews.command.UpdateReview;

namespace LegalFlow.API.Controllers;

public class ReviewController : AppControllerBase
{
    [HttpPost("Create")]
    public async Task<IActionResult> Create(
CreateReviewCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result)
            return BadRequest();

        return Ok();
    }


    [HttpPut("Update/{id}")]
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

    [HttpDelete("Delete/{id}")]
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
