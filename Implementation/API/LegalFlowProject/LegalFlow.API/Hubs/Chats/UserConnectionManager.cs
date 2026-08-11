using LegalFlow.Infrastructure.IRepository.SignalR;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.SignalR
{
    public class UserConnectionManager:IUserConnectionManager
    {

        // TargetUserId -> Connections that are watching this user
        private readonly ConcurrentDictionary<Guid, HashSet<string>> _watchers = new();

        // ConnectionId -> Users being watched by this connection
        private readonly ConcurrentDictionary<string, HashSet<Guid>> _watchedUsers = new();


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

        public Guid? RemoveConnection(string connectionId)
        {
            foreach (var pair in _connections)
            {
                lock (pair.Value)
                {
                    if (!pair.Value.Remove(connectionId))
                        continue;

                    // لسه عنده Connections أخرى
                    if (pair.Value.Count > 0)
                        return null;

                    // دي كانت آخر Connection
                    _connections.TryRemove(pair.Key, out _);

                    // رجع UserId لأنه أصبح Offline
                    return pair.Key;
                }
            }

            return null;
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
        public void WatchUser(
        Guid watcherUserId,
        string connectionId,
        Guid targetUserId)
        {
            // TargetUser -> watchers
            var watchers =
                _watchers.GetOrAdd(
                    targetUserId,
                    _ => new HashSet<string>());

            lock (watchers)
            {
                watchers.Add(connectionId);
            }


            // Connection -> watched users
            var watchedUsers =
                _watchedUsers.GetOrAdd(
                    connectionId,
                    _ => new HashSet<Guid>());

            lock (watchedUsers)
            {
                watchedUsers.Add(targetUserId);
            }

            Console.WriteLine(
                $"[Presence] {watcherUserId} is watching {targetUserId}");
        }


        public void UnwatchUser(
            string connectionId,
            Guid targetUserId)
        {
            if (_watchers.TryGetValue(
                    targetUserId,
                    out var watchers))
            {
                lock (watchers)
                {
                    watchers.Remove(connectionId);

                    if (watchers.Count == 0)
                    {
                        _watchers.TryRemove(
                            targetUserId,
                            out _);
                    }
                }
            }


            if (_watchedUsers.TryGetValue(
                    connectionId,
                    out var watchedUsers))
            {
                lock (watchedUsers)
                {
                    watchedUsers.Remove(targetUserId);

                    if (watchedUsers.Count == 0)
                    {
                        _watchedUsers.TryRemove(
                            connectionId,
                            out _);
                    }
                }
            }
        }


        public IReadOnlyCollection<string> GetWatchers(
            Guid targetUserId)
        {
            if (!_watchers.TryGetValue(
                    targetUserId,
                    out var watchers))
            {
                return [];
            }

            lock (watchers)
            {
                return watchers.ToList();
            }
        }
    }
}
