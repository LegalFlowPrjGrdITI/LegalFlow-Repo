using LegalFlow.Core.Features.AI.Qdrant.Commands.Models;
using LegalFlow.Core.Features.AI.Qdrant.Queries.Models;
using LegalFlow.Infrastructure.AI.Qdrant.Constants;


namespace LegalFlow.API.Controllers;

[AllowAnonymous]
public class TestRagController : AppControllerBase
{

    [HttpPost("laws/upload")]
    public async Task<IActionResult> UploadFile(IFormFile file, string lawName)
    {
        await using var stream = file.OpenReadStream();

        await _mediator.Send(new UploadLawFileCommand
        {
            FileStream = stream,
            FileName = file.FileName,
            LawName = lawName
        });
        return Ok(new { message = "تم الفهرسة بنجاح" });
    }

    [HttpDelete("delete-collection")]
    public async Task<IActionResult> DeleteCollection()
    {
        await _mediator.Send(new DeleteCollectionCommand(QdrantCollections.LegalDocuments));

        return Ok("Collection Deleted");
    }
    [HttpPost("add-collection")]
    public async Task<IActionResult> AddCollection()
    {
        await _mediator.Send(new CreateCollectionIfNotExistsCommand(QdrantCollections.LegalDocuments));
        return Ok("Collection Added");
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AskQuestionQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }



}
