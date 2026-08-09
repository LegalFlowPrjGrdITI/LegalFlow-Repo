using LegalFlow.Infrastructure.IRepository.SignalR;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.SignalR
{
    public class UserConnectionManager:IUserConnectionManager
    {

        private readonly ConcurrentDictionary<Guid, HashSet<string>> _connections = new();

        public void AddConnection(Guid userId, string connectionId)
        {
            var userConnections = _connections.GetOrAdd(userId, _ => new HashSet<string>());

            lock (userConnections)
            {
                userConnections.Add(connectionId);
            }
            Console.WriteLine($"Connected: {userId}");

            foreach (var item in _connections)
            {
                Console.WriteLine($"{item.Key} => {string.Join(",", item.Value)}");
            }
        }

        public void RemoveConnection(string connectionId)
        {
            foreach (var pair in _connections)
            {
                lock (pair.Value)
                {
                    if (pair.Value.Remove(connectionId))
                    {
                        if (pair.Value.Count == 0)
                        {
                            _connections.TryRemove(pair.Key, out _);
                        }

                        return;
                    }
                }
            }
        }

        public IReadOnlyCollection<string> GetConnections(Guid userId)
        {
            if (_connections.TryGetValue(userId, out var connections))
            {
                lock (connections)
                {
                    return connections.ToList();
                }
            }

            return [];
        }

        public bool IsOnline(Guid userId)
        {
            return _connections.ContainsKey(userId);
        }
    }
}
