using LegalFlow.Core.Features.AI.Chat.DocumentImprovement.Command.Models;
using LegalFlow.Core.Features.AI.Qdrant.Commands.Models;
using LegalFlow.Infrastructure.AI.Abstractions;
using LegalFlow.Infrastructure.AI.Qdrant.Constants;
using MediatR;

namespace LegalFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MemoImprovementController : ControllerBase
{
    private readonly IMediator _mediator;

    public MemoImprovementController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost("improve-sections")]
    [AllowAnonymous]
    public async Task<IActionResult> ImproveSections(
           [FromBody] ImproveDocumentSectionsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /*
     {
  "sections": [
    { "key": "المقدمة", "value": "نتشرف بتقديم هذه المذكرة دفاعاً عن موكلنا السيد/ أحمد محمد علي، ردّاً على الدعوى المرفوعة ضده من المدعي/ محمد أحمد حسن، والمسجلة برقم 2024/123 لسنة 2024 أمام محكمتكم الموقرة." },
    { "key": "معلومات القضية", "value": "المدعي: محمد أحمد حسن\nالمدعي عليه: أحمد محمد علي (موكلنا)\nموضوع الدعوى: المطالبة بتنفيذ عقد بيع وإلزام المدعى عليه بنقل ملكية العقار" },
    { "key": "الوقائع", "value": "أولاً: تم إبرام عقد بيع العقار المتنازع عليه بتاريخ 15 يناير 2024 بين الطرفين.\nثانياً: التزم المشتري بسداد المبلغ المتفق عليه وهو 500,000 جنيه على دفعات منفق عليها.\nثالثاً: لم يلتزم المشتري بسداد الأقساط المستحقة في مواعيدها المحددة.\nرابعاً: أخل المشتري بالتزاماته التعاقدية مما يبرر فسخ العقد." },
    { "key": "الأسس القانونية", "value": "المادة 147 من القانون المدني...\nالمادة 157 من القانون المدني...\nالمادة 424 من القانون المدني..." },
    { "key": "الطلبات", "value": "أولاً: رفض الدعوى شكلاً وموضوعاً لعدم صحة الادعاءات المثارة.\nثانياً: إلزام المدعي بالمصروفات والرسوم القضائية.\nثالثاً: إلزام المدعي بأتعاب المحاماة." },
    { "key": "الخاتمة", "value": "بناءً على ما تقدم، نرجو من محكمتكم الموقرة الحكم بما التمسناه، ولكم جزيل الشكر." }
  ],
  "filters": [
    { "key": "documentId", "value": "c7aa8e6f-6573-4aac-9a89-e88a6df55355" }
  ],
  "topKPerSection": 3
}
    */
}



[AllowAnonymous]
public class TestRagController : AppControllerBase
{
    private readonly IQdrantIndexer _indexer;

    public TestRagController(IQdrantIndexer indexer)
    {
        _indexer = indexer;
    }

    //[HttpPost("laws/upload")]
    //public async Task<IActionResult> UploadFile(IFormFile file)
    //{
    //    await using var stream = file.OpenReadStream();
    //    var name = file.FileName;

    //    await _mediator.Send(new UploadLawFileCommand(
    //         file.FileName,
    //         file.FileName,
    //         file.FileName
    //    ));
    //    return Ok(new { message = "تم الفهرسة بنجاح" });
    //}

    [HttpPost("add-indexs")]
    public async Task<IActionResult> IndexPayload()
    {
        await _indexer.EnsurePayloadIndexesAsync();

        return Ok("index payload");
    }


    [HttpDelete("delete-collection")]
    public async Task<IActionResult> DeleteCollection()
    {
        await _mediator.Send(new DeleteCollectionCommand(QdrantCollections.LegalDocuments));
        //await _mediator.Send(new DeleteCollectionCommand("5f58b4d3-e401-4663-8f35-02fad9eddd7d"));

        return Ok("Collection Deleted");
    }
    [HttpPost("add-collection")]
    public async Task<IActionResult> AddCollection()
    {
        await _mediator.Send(new CreateCollectionIfNotExistsCommand(QdrantCollections.LegalDocuments));
        return Ok("Collection Added");
    }

    //[HttpPost("ask")]
    //public async Task<IActionResult> Ask([FromBody] AskQuestionQuery query)
    //{
    //    var result = await _mediator.Send(query);

    //    return Ok(result);
    //}



}
