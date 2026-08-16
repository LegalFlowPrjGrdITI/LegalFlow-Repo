
namespace LegalFlow.Api.Controllers;

[Authorize]
public class AiController : AppControllerBase
{
    /// <summary>
    /// Test AI usage pipeline.
    /// </summary>
    [HttpPost(Routing.AiRouting.Test)]
    public async Task<IActionResult> Test(
        CancellationToken cancellationToken)
    {
        var command = new TestAiCommand();

        var response = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(response);
    }
}