namespace LegalFlow.API.Controllers.Chats;

using global::LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Models;
using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Commands.Models;
using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Models;
using Microsoft.AspNetCore.Mvc;


//[AllowAnonymous]
public sealed class LawyerChatAIController : AppControllerBase
{
    [HttpPost(Routing.LawyerChatAIDocumentRouting.Chat)]
    public async Task<IActionResult> AskQuestion([FromForm] AskQuestionQuery request)
    {
        var response = await _mediator.Send(request);

        return Ok(response);
    }
    [HttpPost(Routing.LawyerChatAIDocumentRouting.NewChat)]
    public async Task<IActionResult> AskQuestion([FromBody] AddConversationMessagesLawyerAICommand request)
    {
        var response = await _mediator.Send(request);

        return Ok(response);
    }
    [HttpGet(Routing.LawyerChatAIDocumentRouting.GetAll)]
    public async Task<IActionResult> GetAll()
    {
        var response = await _mediator.Send(new GetConversationsLawyerAIQuery());

        return Ok(response);
    }
    [HttpGet(Routing.LawyerChatAIDocumentRouting.Delete)]
    public async Task<IActionResult> DeleteConversation(Guid id)
    {
        var response = await _mediator.Send(new DeleteConversationMessagesLawyerAICommand(id));

        return Ok(response);
    }

    [HttpGet(Routing.LawyerChatAIDocumentRouting.GetById)]
    public async Task<IActionResult> GetMessages(Guid id)
    {
        var result = await _mediator.Send(
            new GetConversationMessagesLawyerAIQuery(id));

        return NewResult(result);
    }
}