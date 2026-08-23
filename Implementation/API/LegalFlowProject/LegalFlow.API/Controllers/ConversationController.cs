using LegalFlow.Core.Features.ClientFeatures.ClientChat.Commands;
using LegalFlow.Core.Features.ClientFeatures.ClientChat.Queries;

namespace LegalFlow.API.Controllers;

public class ConversationController : AppControllerBase
{

    [HttpPost(Routing.ClientChatRoute.SendMessage)]
    public async Task<IActionResult> SendMessage([FromForm] SendMessageCommand command)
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
    /// <summary>
    /// إجمالي الرسايل غير المقروءة — البادج اللي جنب "المحادثات" في السايد بار.
    /// </summary>
    [HttpGet(Routing.ClientChatRoute.UnreadCount)]
    public async Task<IActionResult> GetUnreadCount(
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            new GetUnreadChatCountQuery(),
            cancellationToken);

        return Ok(response);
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
