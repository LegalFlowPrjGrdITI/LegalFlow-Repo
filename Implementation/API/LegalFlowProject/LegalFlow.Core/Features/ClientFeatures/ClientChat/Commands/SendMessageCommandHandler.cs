

using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Core.Features.ClientFeatures.ClientChat.Commands;
using LegalFlow.Entities.Models.Chat;
using LegalFlow.Infrastructure.IRepository.Cloudinary;
using LegalFlow.Infrastructure.IRepository.SignalR;


    internal class SendMessageCommandHandler
        : ResponseHandler,
          IRequestHandler<
              SendMessageCommand,
              Response<ChatMessageResponse>>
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

        public async Task<Response<ChatMessageResponse>> Handle(
            SendMessageCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Unauthorized<ChatMessageResponse>(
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
                return BadRequest<ChatMessageResponse>(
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

            if (hasAttachments && !cloudinaryService.IsConfigured)
            {
                if (!hasText)
                {
                    return BadRequest<ChatMessageResponse>(
                        "خدمة رفع الملفات غير مهيأة حاليًا، يمكنك إرسال رسالة نصية.");
                }

                // فيه نص — نبعت النص ونتجاهل المرفقات بدل ما نفشل الرسالة كلها
                hasAttachments = false;
            }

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

            // اسم المُرسِل — الفرونت بيعرضه في فقاعة الرسالة
            var senderName = await repositoryManager.UserRepository
                .GetTableNoTracking()
                .Where(u => u.Id == senderId)
                .Select(u => u.Name)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

            var response = new ChatMessageResponse
            {
                Id = message.Id,

                SenderId = message.SenderId,

                SenderName = senderName,

                Text = message.Text,

                CreatedOn = message.CreatedAt,

                IsRead = message.IsRead,

                Attachments = message.Attachments
                    .Select(attachment =>
                        new MessageAttachmentResponse
                        {
                            Id = attachment.Id,

                            FileName = attachment.FileName,

                            FileUrl = attachment.FilePath,

                            ContentType = attachment.ContentType,

                            Size = attachment.FileSize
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
