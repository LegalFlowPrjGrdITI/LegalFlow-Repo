using LegalFlow.Core.Features.Documents.DocumentCategoryFeature.Queries.Models;

namespace LegalFlow.API.Controllers.Documnets;

public class DocumentCategoryController : AppControllerBase
{
    [HttpGet(Routing.DocumentCategoryRouting.GetAll)]
    public async Task<IActionResult> GetAl()
    {
        var result = await _mediator.Send(new GetDocumentCategoryListQuery());
        return Ok(result);
    }

}
