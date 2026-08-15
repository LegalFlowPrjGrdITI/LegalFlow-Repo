using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Infrastructure.Authentication;
using LegalFlow.Infrastructure.Repository.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Queries
{
    internal class GetChatMessagesQueryHandler :
        ResponseHandler, IRequestHandler<GetChatMessagesQuery, Response<List<ChatMessageResponse>>>
    {
        private readonly ICurrentUserService currentUserService;
        private readonly IRepositoryManager repositoryManager;
        private readonly IStringLocalizer<SharedResources> stringLocalizer;

        public GetChatMessagesQueryHandler(ICurrentUserService currentUserService, IRepositoryManager repositoryManager,IStringLocalizer<SharedResources> stringLocalizer):base(stringLocalizer)
        {
            this.currentUserService = currentUserService;
            this.repositoryManager = repositoryManager;
            this.stringLocalizer = stringLocalizer;
        }
        public async Task<Response<List<ChatMessageResponse>>> Handle(
    GetChatMessagesQuery request,
    CancellationToken cancellationToken)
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
            Console.WriteLine($"CurrentUser : {currentUserService.UserId}");
            Console.WriteLine($"Receiver    : {request.ReceiverId}");
            Console.WriteLine($"IsLawyer    : {currentUserService.IsInRole("Lawyer")}");
            Console.WriteLine($"ClientId    : {clientId}");
            Console.WriteLine($"LawyerId    : {lawyerId}");
            var messages = await repositoryManager.ClientMessageRepository
                .GetChatMessagesAsync(
                    clientId,
                    lawyerId,
                    cancellationToken);

            var response = messages.Select(x => new ChatMessageResponse
            {
                Id = x.Id,
                SenderId = x.SenderId,
                SenderName = x.Sender.Name,
                Text = x.Text,
                IsRead = x.IsRead,
                CreatedOn = x.CreatedAt,

                Attachments = x.Attachments
                    .Select(a => new MessageAttachmentResponse
                    {
                        Id = a.Id,
                        FileName = a.FileName,
                        FileUrl = a.FilePath,
                        ContentType = a.ContentType,
                        Size = a.FileSize
                    })
                    .ToList()
            }).ToList();

            return Success(response);
        }
    }
}
