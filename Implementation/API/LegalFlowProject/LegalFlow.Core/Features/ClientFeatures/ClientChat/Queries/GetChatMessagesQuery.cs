public sealed record GetChatMessagesQuery(
    Guid ReceiverId)
    : IRequest<Response<List<ChatMessageResponse>>>;