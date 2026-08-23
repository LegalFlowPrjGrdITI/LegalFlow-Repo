using LegalFlow.Entities.Models.Chat;
using LegalFlow.Infrastructure.IRepository.ClientChat;

public interface IClientMessageRepository : IGenericRepository<ClientMessage>
{
    Task<List<ClientMessage>> GetChatMessagesAsync(
        Guid clientId,
        Guid lawyerId,
        CancellationToken cancellationToken = default);

    Task<ClientMessage?> GetByIdWithAttachmentsAsync(
        Guid messageId,
        CancellationToken cancellationToken = default);

    Task<ClientMessage?> GetLastMessageAsync(
        Guid clientId,
        Guid lawyerId,
        CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(
        Guid clientId,
        Guid lawyerId,
        Guid receiverId,
        CancellationToken cancellationToken = default);
    Task MarkMessagesAsReadAsync(
    Guid clientId,
    Guid lawyerId,
    Guid currentUserId,
    CancellationToken cancellationToken = default);

    /// <summary>إجمالي الرسايل غير المقروءة في كل محادثات المستخدم.</summary>
    Task<int> GetTotalUnreadCountAsync(
        Guid currentUserId,
        bool isLawyer,
        CancellationToken cancellationToken = default);

    Task<List<ChatListRow>> GetChatListAsync(
    Guid currentUserId,
    bool isLawyer,
    CancellationToken cancellationToken = default);

}