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
            Console.WriteLine("===== Connected =====");

            foreach (var claim in Context.User?.Claims ?? [])
            {
                Console.WriteLine($"{claim.Type} = {claim.Value}");
            }

            var idClaim = Context.User?.FindFirst("Id");

            if (idClaim is null)
            {
                Console.WriteLine("Id Claim Not Found");
                throw new Exception("Id Claim Not Found");
            }

            var userId = Guid.Parse(idClaim.Value);
            Console.WriteLine($"Connected User = {userId}");
            _userConnectionManager.AddConnection(userId, Context.ConnectionId);

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _userConnectionManager.RemoveConnection(Context.ConnectionId);

            await base.OnDisconnectedAsync(exception);
        }
        public async Task Typing(Guid receiverId)
        {
            await Clients.User(receiverId.ToString())
                .SendAsync("UserTyping");
        }

        public async Task StopTyping(Guid receiverId)
        {
            await Clients.User(receiverId.ToString())
                .SendAsync("UserStoppedTyping");
        }
    }
}
