using LegalFlow.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientChat.Commands
{
    public class MarkMessagesAsReadCommandHandler : ResponseHandler, IRequestHandler<MarkMessagesAsReadCommand, Response<string>>
    {
        private readonly ICurrentUserService currentUserService;
        private readonly IRepositoryManager repositoryManager;

        public MarkMessagesAsReadCommandHandler(ICurrentUserService currentUserService, IRepositoryManager repositoryManager, IStringLocalizer<SharedResources> stringLocalizer): base(stringLocalizer)
        {
            this.currentUserService = currentUserService;
            this.repositoryManager = repositoryManager;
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

            await repositoryManager.ClientMessageRepository.MarkMessagesAsReadAsync(clientId,lawyerId,currentUserId,cancellationToken);

            return Success("Messages marked as read.");
        }
    }
}
