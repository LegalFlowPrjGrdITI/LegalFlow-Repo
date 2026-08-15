using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Models;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.Models;


namespace LegalFlow.API.Controllers.Chats;


public class ClientAIChatController : AppControllerBase
{
    /// <summary>
    /// إنشاء محادثة جديدة للعميل وتحديد نمط البحث (Global, CurrentDocument, Case)
    /// </summary>
    [HttpPost(Routing.ClientAIChatRouting.CreateConversation)]
    public async Task<IActionResult> CreateConversation([FromBody] CreateClientConversationCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    /// <summary>
    /// إرسال سؤال/رسالة جديدة داخل محادثة قائمة واستقبال رد الـ AI RAG
    /// </summary>
    [HttpPost(Routing.ClientAIChatRouting.SendMessage)]
    public async Task<IActionResult> SendMessage([FromBody] SendClientChatMessageCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    /// <summary>
    /// رفع مستند جديد وتحليله بواسطة الـ Agentic RAG واستخراج الثغرات (Findings)
    /// </summary>
    [HttpPost(Routing.ClientAIChatRouting.AnalyzeDocument)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult> AnalyzeDocument([FromForm] AnalyzeClientDocumentCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    /// <summary>
    /// جلب جميع المحادثات الخاصة بعميل معين لإظهارها في الـ Side Menu
    /// </summary>
    [HttpGet(Routing.ClientAIChatRouting.GetClientConversations)]
    public async Task<IActionResult> GetClientConversations()
    {
        var response = await _mediator.Send(new GetClientConversationsQuery());
        return Ok(response);
    }

    /// <summary>
    /// جلب كافة الرسائل والـ Findings الخاصة بمحادثة معينة عند الضغط عليها
    /// </summary>
    [HttpGet(Routing.ClientAIChatRouting.GetConversationMessages)]
    public async Task<IActionResult> GetConversationMessages(Guid conversationId)
    {
        var response = await _mediator.Send(new GetClientConversationMessagesQuery(conversationId));

        if (!response.Succeeded)
            return NotFound(response);

        return Ok(response);
    }

    ///// <summary>
    ///// جلب قائمة المستندات المرفوعة سابقاً للعميل
    ///// </summary>
    //[HttpGet(Routing.ClientAIChatRouting.GetClientDocuments)]
    //public async Task<IActionResult> GetClientDocuments(Guid clientId)
    //{
    //    var response = await _mediator.Send(new GetClientDocumentsQuery(clientId));
    //    return Ok(response);
    //}
}