using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Infrastructure.Authentication;
using LegalFlow.Infrastructure.IRepository.SignalR;
using Microsoft.AspNetCore.SignalR;

namespace LegalFlow.API.Hubs
{
    [Authorize]
    public class ChatHub:Hub
    {
        private readonly IUserConnectionManager _userConnectionManager;

        public ChatHub(IUserConnectionManager userConnectionManager)
        {
            _userConnectionManager = userConnectionManager;
        }


        public override async Task OnConnectedAsync()
        {
            var userId = Guid.Parse(Context.User!.FindFirst("Id")!.Value);

            _userConnectionManager.AddConnection(
                userId,
                Context.ConnectionId);

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _userConnectionManager.RemoveConnection(Context.ConnectionId);

            await base.OnDisconnectedAsync(exception);
        }
    }
}
