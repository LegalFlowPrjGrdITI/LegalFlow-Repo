using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Infrastructure.IRepository.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Commands
{
    public class MarkMessagesAsReadCommandHandler : ResponseHandler, IRequestHandler<MarkMessagesAsReadCommand, Response<string>>
    {
        private readonly ICurrentUserService currentUserService;
        private readonly IRepositoryManager repositoryManager;
        private readonly IChatNotifier chatNotifier;

        public MarkMessagesAsReadCommandHandler(ICurrentUserService currentUserService, IRepositoryManager repositoryManager, IStringLocalizer<SharedResources> stringLocalizer, IChatNotifier chatNotifier): base(stringLocalizer)
        {
            this.currentUserService = currentUserService;
            this.repositoryManager = repositoryManager;
            this.chatNotifier = chatNotifier;
        }
        public async Task<Response<string>> Handle(MarkMessagesAsReadCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = currentUserService.UserId;

            Guid clientId;
            Guid lawyerId;

            if (currentUserService.IsInRole("Lawyer"))
            {
                lawyerId = currentUserId;
                clientId = request.ReceiverId;
            }
            else
            {
                clientId = currentUserId;
                lawyerId = request.ReceiverId;
            }

            await repositoryManager.ClientMessageRepository.MarkMessagesAsReadAsync(clientId, lawyerId, currentUserId, cancellationToken);

            Console.WriteLine("-----------------------------------------------Ali 1: DB Updated");

            // 🎯 الإشعار يذهب إلى الشخص صاحب الرسائل (request.ReceiverId) 
            // ونخبره أن currentUserId هو من قرأها
            var targetUserToNotify = request.ReceiverId;

            await chatNotifier.SendMessagesReadAsync(targetUserToNotify, currentUserId);

            Console.WriteLine($"-----------------------------------------------Ali 2: MessagesRead Sent To {targetUserToNotify}");

            return Success("Messages marked as read.");
        }
    }
}
