using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.IRepository.SignalR
{
    public interface IUserConnectionManager
    {
        void AddConnection(Guid userId, string connectionId);

        void RemoveConnection(string connectionId);

        IReadOnlyCollection<string> GetConnections(Guid userId);

        bool IsOnline(Guid userId);
    }
}
