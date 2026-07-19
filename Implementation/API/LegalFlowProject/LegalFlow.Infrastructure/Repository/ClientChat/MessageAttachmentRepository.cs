using LegalFlow.Entities.Models.Chat;
using LegalFlow.Infrastructure.IRepository.ClientChat;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.ClientChat
{
    public class MessageAttachmentRepository : GenericRepository<MessageAttachment>, IMessageAttachmentRepository
    {



        private readonly AppDbContext _context;
        public MessageAttachmentRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

    }
}
