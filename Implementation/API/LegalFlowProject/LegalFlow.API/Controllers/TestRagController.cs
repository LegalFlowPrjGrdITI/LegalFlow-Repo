using LegalFlow.Core.Features.AI.Embedding.Commands.Models;
using LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;
using LegalFlow.Core.Features.AI.Qdrant.Queries.Models;
using LegalFlow.Core.Features.AI.QdrantClientFeature.Commands.Models;
using LegalFlow.Core.Features.AI.QdrantClientFeature.Constants;


namespace LegalFlow.API.Controllers;

[AllowAnonymous]
public class TestRagController : AppControllerBase
{
    //    app.MapPost("/api/laws/upload", async(IFormFile file, string lawName, IMediator mediator) =>
    //{
    //    await using var stream = file.OpenReadStream();
    //await mediator.Send(new UploadLawFileCommand
    //    {
    //    FileStream = stream,
    //        FileName = file.FileName,
    //        LawName = lawName
    //});
    //    return Results.Ok(new { message = "تم الفهرسة بنجاح" });
    //})
    //.DisableAntiforgery();

    [HttpPost("laws/upload")]
    public async Task<IActionResult> DeleteCollection(IFormFile file, string lawName)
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

    [HttpGet("embedding-test")]
    public async Task<IActionResult> Test()
    {
        // what is Qdrant?
        const string text =
              """
            Qdrant is an open-source vector database used for
            similarity search and Retrieval Augmented Generation (RAG).
            """;

        var embedding = await _mediator.Send(new CreateOpenAIEmbeddingCommand(text));

        await _mediator.Send(new UpsertCommand(new QdrantPoint
        {
            Id = Guid.NewGuid(),
            Vector = embedding,
            Payload = new Dictionary<string, object>
            {
                [PayloadKeys.Text] = text,
                [PayloadKeys.DocumentId] = Guid.NewGuid().ToString(),
                [PayloadKeys.ChunkIndex] = 0
            }
        }, QdrantCollections.LegalDocuments));


        return Ok("Inserted Successfully");
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AskQuestionQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }



}
