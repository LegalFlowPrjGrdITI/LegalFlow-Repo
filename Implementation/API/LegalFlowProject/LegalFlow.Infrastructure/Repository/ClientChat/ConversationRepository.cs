//using DocumentFormat.OpenXml.InkML;
//using LegalFlow.Entities.Models.Conversations;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace LegalFlow.Infrastructure.Repository.ClientChat
//{
//    public class ConversationRepository : GenericRepository<Conversation>, IConversationRepository
//    {
//        private readonly AppDbContext _context;

//        public ConversationRepository(AppDbContext context) : base(context) 
//        {
//            _context = context;
//        }

//        public async Task<Conversation?> GetConversationAsync(Guid clientId, Guid lawyerId, CancellationToken cancellationToken)
//        {
//            return await _context.Conversations
//            .FirstOrDefaultAsync(x =>
//                x.ClientId == clientId &&
//                x.LawyerId == lawyerId,
//                cancellationToken);

//        }
//    }
//}
