using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.IRepository.SignalR
{
    public interface IChatNotifier
    {
        Task SendMessageAsync(Guid userId, object message);

        Task SendChatListUpdatedAsync(Guid userId);
    }
}
