using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LegalFlow.API.Hubs
{
        [Authorize] 
        public class NotificationHub : Hub {}
}

