using LegalFlow.Application.Common.Interfaces;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Queries
{
    internal class GetChatListQueryHandler
        : ResponseHandler, IRequestHandler<GetChatListQuery, Response<List<ChatListResponse>>>
    {
        private readonly ICurrentUserService currentUserService;
        private readonly IRepositoryManager repositoryManager;

        public GetChatListQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            ICurrentUserService currentUserService,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            this.currentUserService = currentUserService;
            this.repositoryManager = repositoryManager;
        }

        public async Task<Response<List<ChatListResponse>>> Handle(
            GetChatListQuery request,
            CancellationToken cancellationToken)
        {
            var currentUserId = currentUserService.UserId;
            var isLawyer = currentUserService.IsInRole("Lawyer");

            var rows = await repositoryManager.ClientMessageRepository
                .GetChatListAsync(
                    currentUserId,
                    isLawyer,
                    cancellationToken);

            var response = rows.Select(row => new ChatListResponse
            {
                UserId = row.OtherUserId,

                Name = row.Name,

                ImageUrl = row.ImageUrl,

                // رسالة بمرفق بس منغير نص — نعرض اسم الملف بدل سطر فاضي
                LastMessage = !string.IsNullOrWhiteSpace(row.LastMessage)
                    ? row.LastMessage
                    : row.HasAttachments
                        ? $"📎 {row.LastAttachmentFileName ?? "ملف مرفق"}"
                        : string.Empty,

                LastMessageAt = row.LastMessageAt,

                LastMessageFromMe = row.LastMessageFromMe,

                UnreadCount = row.UnreadCount,

                HasAttachments = row.HasAttachments,

                LastAttachmentFileName = row.LastAttachmentFileName
            }).ToList();

            return Success(response);
        }
    }
}
