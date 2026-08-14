using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;


namespace LegalFlow.API.Controllers.AI;

public class AIAgentRAGController : AppControllerBase
{
    /// <summary>
    /// Index case summary and facts into Qdrant vector database
    /// </summary>
    [HttpPost(Routing.AIAgentRAGRouting.IndexCase)]
    public async Task<IActionResult> IndexCase([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var response = await _mediator.Send(new IndexCaseCommand(caseId, userId), cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Perform semantic search across lawyer's cases using natural language
    /// </summary>
    [HttpGet(Routing.AIAgentRAGRouting.Search)]
    public async Task<IActionResult> SearchCases([FromQuery] string query, [FromQuery] float scoreThreshold = 0.60f, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var response = await _mediator.Send(new SearchCasesQuery(query, scoreThreshold), cancellationToken);
        return Ok(response);
    }

    private Guid GetCurrentUserId()
    {
        // Extracts authenticated user ID from JWT claims
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var id) ? id : Guid.Empty;
    }
}
