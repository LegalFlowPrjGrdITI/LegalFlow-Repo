using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Core.Features.Authentication.Commands.Models;
using LegalFlow.Core.Features.Chat.Commands.SendMessage;
using LegalFlow.Core.Features.ClientChat.Responses;
using LegalFlow.Entities.Models.Chat;
using LegalFlow.Infrastructure.IRepository.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientChat.Commands
{
    internal class SendMessageCommandHandler : ResponseHandler,IRequestHandler<SendMessageCommand, Response<ClientMessageResponse>>
    {
        private readonly ICurrentUserService currentUserService;
        private readonly IRepositoryManager repositoryManager;
        private readonly IStringLocalizer<SharedResources> stringLocalizer;
        private readonly IChatNotifier chatNotifier;

        public SendMessageCommandHandler(ICurrentUserService currentUserService,IRepositoryManager repositoryManager,IStringLocalizer<SharedResources> stringLocalizer,IChatNotifier chatNotifier) :

            base(stringLocalizer)
        {
            this.currentUserService = currentUserService;
            this.repositoryManager = repositoryManager;
            this.stringLocalizer = stringLocalizer;
            this.chatNotifier = chatNotifier;
        }
        public async Task<Response<ClientMessageResponse>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
        {

            var senderId = currentUserService.UserId;

            Guid clientId;
            Guid lawyerId;

            if (currentUserService.IsInRole("Lawyer"))
            {
                lawyerId = senderId;
                clientId = request.ReceiverId;
            }
            else
            {
                clientId = senderId;
                lawyerId = request.ReceiverId;
            }

            var message = new ClientMessage(
                clientId,
                lawyerId,
                senderId,
                request.Text);

            await repositoryManager.ClientMessageRepository.AddAsync(message);

            await repositoryManager.SaveChangesAsync();

            var response = new ClientMessageResponse
            {
                Id= message.Id,
                SenderId = message.SenderId,
                ClientId = message.ClientId,
                LawyerId = message.LawyerId,
                Text = message.Text!,
                CreatedAt = message.CreatedAt,
                IsRead = message.IsRead

            };

            await chatNotifier.SendMessageAsync(clientId, response);
            await chatNotifier.SendMessageAsync(lawyerId, response);
            await chatNotifier.SendChatListUpdatedAsync(clientId);
            await chatNotifier.SendChatListUpdatedAsync(lawyerId);

            return Success(response);
        }
    }
}
