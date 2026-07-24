
namespace LegalFlow.API.Controllers
{
    [AllowAnonymous]
    public class NotificationsController : AppControllerBase
    {
        [HttpGet(Routing.NotificationRouting.GetMine)]
        public async Task<IActionResult> GetMine()
            => NewResult(await _mediator.Send(new GetMyNotificationsQuery()));

        [HttpPut(Routing.NotificationRouting.MarkAsRead)]
        public async Task<IActionResult> MarkAsRead([FromRoute] Guid id)
            => NewResult(await _mediator.Send(new MarkNotificationAsReadCommand(id)));
    }
}