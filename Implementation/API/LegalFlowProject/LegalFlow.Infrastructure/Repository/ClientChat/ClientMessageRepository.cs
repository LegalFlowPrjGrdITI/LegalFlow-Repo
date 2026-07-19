using LegalFlow.Entities.Models.Chat;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.ClientChat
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
                .Where(x =>
                    x.ClientId == clientId &&
                    x.LawyerId == lawyerId)
                .Include(x => x.Sender)
                .Include(x => x.Attachments)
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
        public async Task<List<ClientMessage>> GetChatListAsync(
    Guid currentUserId,
    bool isLawyer,
    CancellationToken cancellationToken = default)
        {
            var query = _context.ClientMessages.AsNoTracking();

            query = isLawyer
                ? query.Where(x => x.LawyerId == currentUserId)
                : query.Where(x => x.ClientId == currentUserId);

            return await query
                .Include(x => x.Client)
                .Include(x => x.Lawyer)
                .Include(x => x.Sender)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
