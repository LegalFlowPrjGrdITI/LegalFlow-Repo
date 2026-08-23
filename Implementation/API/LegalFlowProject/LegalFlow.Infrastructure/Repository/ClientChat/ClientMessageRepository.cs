using LegalFlow.Entities.Models.Chat;
using LegalFlow.Infrastructure.IRepository.ClientChat;

namespace LegalFlow.Infrastructure.Repository.ClientChatك
{
    internal class ClientMessageRepository : GenericRepository<ClientMessage>, IClientMessageRepository
    {
        private readonly AppDbContext _context;

        public ClientMessageRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<ClientMessage>> GetChatMessagesAsync(
        Guid clientId,
        Guid lawyerId,
        CancellationToken cancellationToken = default)
        {
            return await _context.ClientMessages
                .AsNoTracking()
                .Include(x => x.Sender)
                .Include(x => x.Attachments)
                .Where(x =>
                    x.ClientId == clientId &&
                    x.LawyerId == lawyerId)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<ClientMessage?> GetByIdWithAttachmentsAsync(
            Guid messageId,
            CancellationToken cancellationToken = default)
        {
            return await _context.ClientMessages
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(
                    x => x.Id == messageId,
                    cancellationToken);
        }

        public async Task<ClientMessage?> GetLastMessageAsync(
            Guid clientId,
            Guid lawyerId,
            CancellationToken cancellationToken = default)
        {
            return await _context.ClientMessages
                .AsNoTracking()
                .Where(x =>
                    x.ClientId == clientId &&
                    x.LawyerId == lawyerId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<int> GetUnreadCountAsync(
            Guid clientId,
            Guid lawyerId,
            Guid receiverId,
            CancellationToken cancellationToken = default)
        {
            return await _context.ClientMessages
                .AsNoTracking()
                .CountAsync(x =>
                    x.ClientId == clientId &&
                    x.LawyerId == lawyerId &&
                    !x.IsRead &&
                    x.SenderId != receiverId,
                    cancellationToken);
        }
        public async Task MarkMessagesAsReadAsync(Guid clientId, Guid lawyerId, Guid currentUserId, CancellationToken cancellationToken = default)
        {
            await _context.ClientMessages
                .Where(x => x.ClientId == clientId && x.LawyerId == lawyerId && !x.IsRead && x.SenderId != currentUserId)
                .ExecuteUpdateAsync(update => update.SetProperty(x => x.IsRead, true).SetProperty(x => x.ReadAt, DateTime.UtcNow), cancellationToken);
        }
        /// <summary>
        /// إجمالي غير المقروء عبر كل المحادثات — بيغذّي البادج اللي جنب "المحادثات".
        /// </summary>
        public async Task<int> GetTotalUnreadCountAsync(
            Guid currentUserId,
            bool isLawyer,
            CancellationToken cancellationToken = default)
        {
            var query = _context.ClientMessages.AsNoTracking();

            query = isLawyer
                ? query.Where(x => x.LawyerId == currentUserId)
                : query.Where(x => x.ClientId == currentUserId);

            return await query.CountAsync(
                x => !x.IsRead && x.SenderId != currentUserId,
                cancellationToken);
        }

        /// <summary>
        /// قائمة المحادثات: آخر رسالة لكل طرف + عدد الرسايل غير المقروءة.
        /// التجميع بيتم في SQL — قبل كده كل رسايل المستخدم كانت بتتحمّل في الذاكرة
        /// وعدد غير المقروء مكانش بيتحسب أصلاً.
        /// </summary>
        public async Task<List<ChatListRow>> GetChatListAsync(
            Guid currentUserId,
            bool isLawyer,
            CancellationToken cancellationToken = default)
        {
            var query = _context.ClientMessages.AsNoTracking();

            query = isLawyer
                ? query.Where(x => x.LawyerId == currentUserId)
                : query.Where(x => x.ClientId == currentUserId);

            // 1) لكل زوج (عميل/محامي): وقت آخر رسالة + عدد غير المقروء
            var summaries = await query
                .GroupBy(x => new { x.ClientId, x.LawyerId })
                .Select(g => new
                {
                    g.Key.ClientId,
                    g.Key.LawyerId,
                    LastMessageAt = g.Max(m => m.CreatedAt),
                    UnreadCount = g.Count(m => !m.IsRead && m.SenderId != currentUserId)
                })
                .ToListAsync(cancellationToken);

            if (summaries.Count == 0)
                return new List<ChatListRow>();

            // 2) نجيب آخر رسالة نفسها لكل زوج
            var lastMessageDates = summaries
                .Select(s => s.LastMessageAt)
                .ToList();

            var lastMessages = await query
                .Where(m => lastMessageDates.Contains(m.CreatedAt))
                .Include(m => m.Client)
                .Include(m => m.Lawyer)
                .Include(m => m.Attachments)
                .ToListAsync(cancellationToken);

            var rows = new List<ChatListRow>();

            foreach (var summary in summaries)
            {
                var last = lastMessages.FirstOrDefault(m =>
                    m.ClientId == summary.ClientId &&
                    m.LawyerId == summary.LawyerId &&
                    m.CreatedAt == summary.LastMessageAt);

                if (last is null)
                    continue;

                var other = isLawyer
                    ? (Entities.Models.Auth.User?)last.Client
                    : last.Lawyer;

                var attachmentName = last.Attachments
                    .Select(a => a.FileName)
                    .FirstOrDefault();

                rows.Add(new ChatListRow
                {
                    OtherUserId = isLawyer ? summary.ClientId : summary.LawyerId,

                    Name = other?.Name ?? "مستخدم محذوف",

                    ImageUrl = other?.ImageUrl,

                    LastMessage = last.Text,

                    LastMessageAt = last.CreatedAt,

                    LastMessageFromMe = last.SenderId == currentUserId,

                    UnreadCount = summary.UnreadCount,

                    HasAttachments = last.Attachments.Count > 0,

                    LastAttachmentFileName = attachmentName
                });
            }

            return rows
                .OrderByDescending(r => r.LastMessageAt)
                .ToList();
        }
    }
}
