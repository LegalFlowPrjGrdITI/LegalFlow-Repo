using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.IServices.Usage;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;


namespace LegalFlow.API.Controllers.AI;

public class AIUsageController : AppControllerBase
{
    private readonly IUsageService _usageService;
    private readonly ICurrentUserService _currentUserService;

    public AIUsageController(IUsageService usageService, ICurrentUserService currentUserService)
    {
        _usageService = usageService;
        _currentUserService = currentUserService;
    }

    [HttpGet(Routing.AIUsageRouting.Status)]
    public async Task<IActionResult> GetStatus(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        var status = await _usageService.GetUserUsageStatusAsync(userId, cancellationToken);
        return Ok(status);
    }
}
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
    public async Task<IActionResult> SearchCases([FromQuery] string query, [FromQuery] float scoreThreshold = 0.35f, CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(new SearchCasesQuery(query, scoreThreshold), cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// البحث الذكي داخل محتوى المستندات باستخدام Vector Search
    /// </summary>
    [HttpGet(Routing.AIAgentRAGRouting.SearchDocuments)]
    public async Task<IActionResult> SearchDocuments([FromQuery] string queryText)
    {
        var query = new SearchDocumentsQuery
        {
            QueryText = queryText
        };

        var response = await _mediator.Send(query);
        return Ok(response);
    }

    /// <summary>
    /// إعادة فهرسة كل قضايا ومستندات المحامي الحالي في محرك البحث الذكي.
    /// بتتنادى مرة واحدة عشان البيانات القديمة تدخل الفهرس.
    /// </summary>
    [HttpPost(Routing.AIAgentRAGRouting.Reindex)]
    public async Task<IActionResult> Reindex(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new ReindexMyDataCommand(), cancellationToken);
        return Ok(response);
    }

    private Guid GetCurrentUserId()
    {
        // Extracts authenticated user ID from JWT claims
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var id) ? id : Guid.Empty;
    }



}
