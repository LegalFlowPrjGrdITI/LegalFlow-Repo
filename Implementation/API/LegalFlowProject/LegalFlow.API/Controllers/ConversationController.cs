using LegalFlow.Core.Features.Chat.Commands.SendMessage;
using LegalFlow.Core.Features.ClientChat.Commands;
using LegalFlow.Core.Features.ClientChat.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LegalFlow.API.Controllers
{

    [Authorize]
    public class ConversationController : AppControllerBase
    {
        [HttpPost(Routing.ClientChatRoute.SendMessage)]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageCommand command)
        {
            var response = await _mediator.Send(command);

            return NewResult(response);
        }

        [HttpGet(Routing.ClientChatRoute.GetMessages)]
        public async Task<IActionResult> GetChatMessages(Guid receiverId)
        {
            return NewResult(
                await _mediator.Send(new GetChatMessagesQuery(receiverId)));
        }
        [HttpPut(Routing.ClientChatRoute.MarkMessagesAsRead)]
        public async Task<IActionResult> MarkMessagesAsRead(Guid receiverId)
        {
            var response = await _mediator.Send(new MarkMessagesAsReadCommand(receiverId));

            return NewResult(response);
        }
        [HttpGet(Routing.ClientChatRoute.GetChatList)]
        public async Task<IActionResult> GetChatList()
        {
            var response = await _mediator.Send(new GetChatListQuery());

            return NewResult(response);
        }
        [HttpGet(Routing.ClientChatRoute.GetChatUser)]
        public async Task<IActionResult> GetChatUser(Guid userId)
        {
            var response = await _mediator.Send(
                new GetChatUserQuery(userId));

            return NewResult(response);
        }
        [HttpPost(Routing.ClientChatRoute.StartConversation)]
        public async Task<IActionResult> StartConversation(
    [FromBody] StartConversationCommand command)
        {
            var response = await _mediator.Send(command);

            return NewResult(response);
        }
    }
}
