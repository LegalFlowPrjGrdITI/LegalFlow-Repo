using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;

namespace LegalFlow.API.Controllers.Documnets;

public class DocumentAnalysisController : AppControllerBase
{

    [HttpPost(Routing.DocumentAnalysisyRouting.Analyze)]
    public async Task<IActionResult> AnalyzeDocument([FromForm] DocumentAnalysisQuery query)
    {
        var response = await _mediator.Send(query);

        return NewResult(response);
    }
}