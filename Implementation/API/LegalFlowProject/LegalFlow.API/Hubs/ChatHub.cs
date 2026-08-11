using LegalFlow.Infrastructure.IRepository.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LegalFlow.API.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IUserConnectionManager _userConnectionManager;

    public ChatHub(IUserConnectionManager userConnectionManager)
    {
        _userConnectionManager = userConnectionManager;
    }


    // =========================================================
    // CONNECTION
    // =========================================================

    public override async Task OnConnectedAsync()
    {
        var idClaim = Context.User?.FindFirst("Id");

        if (idClaim is null)
        {
            throw new HubException("User Id Claim Not Found.");
        }

        if (!Guid.TryParse(idClaim.Value, out var userId))
        {
            throw new HubException("Invalid User Id.");
        }

        _userConnectionManager.AddConnection(userId, Context.ConnectionId);

        // Notify users watching this user
        var watchers = _userConnectionManager.GetWatchers(userId);

        if (watchers.Any())
        {
            await Clients.Clients(watchers).SendAsync("UserOnline", userId);
        }

        await base.OnConnectedAsync();
    }


    // =========================================================
    // DISCONNECT
    // =========================================================

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var offlineUserId = _userConnectionManager.RemoveConnection(Context.ConnectionId);

        // Only notify when the user has no connections left.
        if (offlineUserId.HasValue)
        {
            var watchers = _userConnectionManager.GetWatchers(offlineUserId.Value);

            if (watchers.Any())
            {
                await Clients.Clients(watchers).SendAsync("UserOffline", offlineUserId.Value);
            }
        }

        await base.OnDisconnectedAsync(exception);
    }


    // =========================================================
    // ONLINE CHECK
    // =========================================================

    public async Task CheckUserOnline(Guid userId)
    {
        var isOnline = _userConnectionManager.IsOnline(userId);

        // إرسال النتيجة إلى المستدعي (Caller) بحدث UserOnlineStatus بدلاً من إرجاع bool مجرد
        await Clients.Caller.SendAsync("UserOnlineStatus", new
        {
            userId = userId,
            isOnline = isOnline
        });
    }


    // =========================================================
    // WATCH USER
    // =========================================================

    public async Task WatchUser(Guid targetUserId)
    {
        var currentUserId = GetCurrentUserId();

        _userConnectionManager.WatchUser(
            currentUserId,
            Context.ConnectionId,
            targetUserId);

        // Immediately send current status to caller
        var isOnline = _userConnectionManager.IsOnline(targetUserId);

        await Clients.Caller.SendAsync("UserOnlineStatus", new
        {
            userId = targetUserId,
            isOnline = isOnline
        });
    }


    // =========================================================
    // UNWATCH USER
    // =========================================================

    public Task UnwatchUser(Guid targetUserId)
    {
        _userConnectionManager.UnwatchUser(
            Context.ConnectionId,
            targetUserId);

        return Task.CompletedTask;
    }


    // =========================================================
    // TYPING
    // =========================================================

    public async Task Typing(Guid receiverId)
    {
        var senderId = GetCurrentUserId();

        Console.WriteLine($"⌨️ Typing -> From: {senderId} To: {receiverId}");

        var connections = _userConnectionManager.GetConnections(receiverId);

        Console.WriteLine($"Receiver Connections = {connections.Count}");

        if (!connections.Any())
        {
            Console.WriteLine("❌ Receiver is not connected");
            return;
        }

        await Clients.Clients(connections).SendAsync("UserTyping", senderId);
    }


    public async Task StopTyping(Guid receiverId)
    {
        var senderId = GetCurrentUserId();

        Console.WriteLine($"🛑 StopTyping -> From: {senderId} To: {receiverId}");

        var connections = _userConnectionManager.GetConnections(receiverId);

        if (!connections.Any())
        {
            return;
        }

        await Clients.Clients(connections).SendAsync("UserStoppedTyping", senderId);
    }


    // =========================================================
    // HELPER
    // =========================================================

    private Guid GetCurrentUserId()
    {
        var idClaim = Context.User?.FindFirst("Id");

        if (idClaim is null)
        {
            throw new HubException("User Id Claim Not Found.");
        }

        if (!Guid.TryParse(idClaim.Value, out var userId))
        {
            throw new HubException("Invalid User Id.");
        }

        return userId;
    }
}