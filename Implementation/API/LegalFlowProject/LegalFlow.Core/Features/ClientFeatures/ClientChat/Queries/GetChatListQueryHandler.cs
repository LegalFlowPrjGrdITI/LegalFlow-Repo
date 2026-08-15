using LegalFlow.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Queries
{
    internal class GetChatListQueryHandler : ResponseHandler, IRequestHandler<GetChatListQuery, Response<List<ChatListResponse>>>
    {
        private readonly ICurrentUserService currentUserService;
        private readonly IRepositoryManager repositoryManager;

        public GetChatListQueryHandler(IStringLocalizer<SharedResources> stringLocalizer, ICurrentUserService currentUserService, IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            this.currentUserService = currentUserService;
            this.repositoryManager = repositoryManager;
        }
        public async Task<Response<List<ChatListResponse>>> Handle(GetChatListQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = currentUserService.UserId;
            var isLawyer = currentUserService.IsInRole("Lawyer");

            var chats = await repositoryManager.ClientMessageRepository
                .GetChatListAsync(
                    currentUserId,
                    isLawyer,
                    cancellationToken);

            var chatList = chats.GroupBy(x => new { x.ClientId, x.LawyerId }).Select(g => g.First()); 
            var response = chatList.Select(x => new ChatListResponse
            {
                UserId = isLawyer
                    ? x.ClientId
                    : x.LawyerId,

                Name = isLawyer
                    ? x.Client.Name
                    : x.Lawyer.Name,
                ImageUrl = isLawyer
                    ? x.Client.ImageUrl
                    : x.Lawyer.ImageUrl,
                

                LastMessage = x.Text!,

                LastMessageAt = x.CreatedAt,

                LastMessageFromMe = x.SenderId == currentUserId,
                HasAttachments = x.Attachments.Any(),

                LastAttachmentFileName = x.Attachments.Select(a => a.FileName).FirstOrDefault(),


            }).ToList();

            return Success(response);
        }
    }
}
