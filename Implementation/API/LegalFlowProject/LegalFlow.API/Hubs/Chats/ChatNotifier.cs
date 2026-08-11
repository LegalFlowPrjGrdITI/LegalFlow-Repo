using LegalFlow.API.Hubs;
using LegalFlow.Infrastructure.IRepository.SignalR;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.API.Hubs.Chats
{
    internal class ChatNotifier : IChatNotifier
    {
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IUserConnectionManager _connectionManager;

        public ChatNotifier(
            IHubContext<ChatHub> hubContext,
            IUserConnectionManager connectionManager)
        {
            _hubContext = hubContext;
            _connectionManager = connectionManager;
        }
        public async Task SendChatListUpdatedAsync(Guid userId)
        {
            var connections = _connectionManager.GetConnections(userId);

            if (!connections.Any())
                return;

            await _hubContext.Clients
                .Clients(connections)
                .SendAsync("ChatListUpdated");
        }

        public async Task SendMessageAsync(Guid userId, object message)
        {
            var connections = _connectionManager.GetConnections(userId);

            if (!connections.Any())
                return;

            await _hubContext.Clients
                .Clients(connections)
                .SendAsync("ReceiveMessage", message);
        }


        public async Task SendMessagesReadAsync(Guid userId, Guid conversationUserId)
        {
            var connections = _connectionManager.GetConnections(userId);

            if (!connections.Any())
                return;
            Console.WriteLine("-----------------------------------------------Ali 3");
            Console.WriteLine($"Connections = {connections.Count()}");

            await _hubContext.Clients
                .Clients(connections)
                .SendAsync("MessagesRead", conversationUserId);
            Console.WriteLine("MessagesRead Sent");

        }

        public async Task SendUserOfflineAsync(Guid userId, Guid targetUserId)
        {
            var connections =
           _connectionManager.GetConnections(targetUserId);

            if (!connections.Any())
                return;

            await _hubContext.Clients
                .Clients(connections)
                .SendAsync(
                    "UserOffline",
                    userId);
        }

        public async Task SendUserOnlineAsync(Guid userId, Guid targetUserId)
        {
            var connections =
            _connectionManager.GetConnections(targetUserId);

            if (!connections.Any())
                return;

            await _hubContext.Clients
                .Clients(connections)
                .SendAsync(
                    "UserOnline",
                    userId);
        }
    }
}
