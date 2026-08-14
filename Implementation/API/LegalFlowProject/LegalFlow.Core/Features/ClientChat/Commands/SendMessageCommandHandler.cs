using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Core.Bases;
using LegalFlow.Entities.Models.Chat;
using LegalFlow.Infrastructure.IRepository.Cloudinary;
using LegalFlow.Infrastructure.IRepository.SignalR;
using MediatR;
using Microsoft.Extensions.Localization;

namespace LegalFlow.Core.Features.Chat.Commands.SendMessage
{
    internal class SendMessageCommandHandler
        : ResponseHandler,
          IRequestHandler<
              SendMessageCommand,
              Response<ClientMessageResponse>>
    {
        private readonly ICurrentUserService currentUserService;
        private readonly IRepositoryManager repositoryManager;
        private readonly IChatNotifier chatNotifier;
        private readonly ICloudinaryService cloudinaryService;

        public SendMessageCommandHandler(
            ICurrentUserService currentUserService,
            IRepositoryManager repositoryManager,
            IChatNotifier chatNotifier,
            ICloudinaryService cloudinaryService,
            IStringLocalizer<SharedResources> stringLocalizer)
            : base(stringLocalizer)
        {
            this.currentUserService = currentUserService;
            this.repositoryManager = repositoryManager;
            this.chatNotifier = chatNotifier;
            this.cloudinaryService = cloudinaryService;
        }

        public async Task<Response<ClientMessageResponse>> Handle(
            SendMessageCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Unauthorized<ClientMessageResponse>(
                    "User is not authenticated.");

            var senderId = currentUserService.UserId;

            Guid clientId;
            Guid lawyerId;

            // ==========================================
            // Determine Client / Lawyer
            // ==========================================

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

            // ==========================================
            // Validate Message
            // ==========================================

            var hasText =
                !string.IsNullOrWhiteSpace(request.Text);

            var hasAttachments =
                request.Attachments is not null &&
                request.Attachments.Any();

            if (!hasText && !hasAttachments)
            {
                return BadRequest<ClientMessageResponse>(
                    "Message must contain text or at least one file.");
            }

            // ==========================================
            // Create Message
            // ==========================================

            var message = new ClientMessage(
                clientId,
                lawyerId,
                senderId,
                hasText ? request.Text : null);

            // ==========================================
            // Upload Attachments
            // ==========================================

            if (hasAttachments)
            {
                foreach (var file in request.Attachments!)
                {
                    if (file is null || file.Length == 0)
                        continue;

                    var uploadResult =
                        await cloudinaryService.UploadFileAsync(file);

                    var attachment =
                        new MessageAttachment(
                            fileName: file.FileName,
                            storedFileName: uploadResult.PublicId,
                            filePath: uploadResult.Url,
                            publicId: uploadResult.PublicId,
                            contentType: file.ContentType,
                            fileSize: file.Length);

                    message.AddAttachment(attachment);
                }
            }

            // ==========================================
            // Save Message + Attachments
            // ==========================================

            await repositoryManager
                .ClientMessageRepository
                .AddAsync(message);

            await repositoryManager.SaveChangesAsync();

            // ==========================================
            // Build Response
            // ==========================================

            var response = new ClientMessageResponse
            {
                Id = message.Id,

                SenderId =
                    message.SenderId,

                ClientId =
                    message.ClientId,

                LawyerId =
                    message.LawyerId,

                Text =
                    message.Text,

                CreatedAt =
                    message.CreatedAt,

                IsRead =
                    message.IsRead,

                Attachments =
                    message.Attachments
                        .Select(attachment =>
                            new MessageAttachmentResponse
                            {
                                Id = attachment.Id,

                                FileName =
                                    attachment.FileName,

                                FileUrl =
                                    attachment.FilePath,

                                ContentType =
                                    attachment.ContentType,

                                Size =
                                    attachment.FileSize
                            })
                        .ToList()
            };

            // ==========================================
            // SignalR
            // ==========================================

            await chatNotifier.SendMessageAsync(
                clientId,
                response);

            await chatNotifier.SendMessageAsync(
                lawyerId,
                response);

            await chatNotifier.SendChatListUpdatedAsync(
                clientId);

            await chatNotifier.SendChatListUpdatedAsync(
                lawyerId);

            return Success(response);
        }
    }
}