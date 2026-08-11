using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.IRepository.SignalR
{
    public interface IUserConnectionManager
    {
        void AddConnection(Guid userId, string connectionId);

        Guid? RemoveConnection(string connectionId);

        IReadOnlyCollection<string> GetConnections(Guid userId);

        bool IsOnline(Guid userId);
        void WatchUser(Guid watcherUserId, string connectionId, Guid targetUserId);

        void UnwatchUser(string connectionId, Guid targetUserId);

        IReadOnlyCollection<string> GetWatchers(Guid targetUserId);
    }
}
