using LegalFlow.API.Hubs;
using LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Models;
using LegalFlow.Entities.Enums;
using LegalFlow.Entities.Models;
using Microsoft.AspNetCore.SignalR;


namespace LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Handlers
{
    public class UpdateCaseStatusCommandHandler : ResponseHandler, IRequestHandler<UpdateCaseStatusCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IHubContext<NotificationHub> _hubContext;

        public UpdateCaseStatusCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager,
            IHubContext<NotificationHub> hubContext) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
            _hubContext = hubContext;
        }

        public async Task<Response<string>> Handle(UpdateCaseStatusCommand request, CancellationToken cancellationToken)
        {
            var existingCase = await _repositoryManager.CaseRepository.GetTableAsTracking()
                .Include(c => c.CaseAssignments)
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (existingCase == null) return NotFound<string>();

            var oldStatus = existingCase.Status;
            existingCase.Status = request.Status;
            existingCase.UpdatedAt = DateTime.UtcNow;

            if (oldStatus == Entities.Enums.CaseStatus.Draft && request.Status == CaseStatus.Active)
            {
                var clientId = existingCase.CaseAssignments
                    .Where(ca => ca.RecipientType == RecipientType.Client)
                    .Select(ca => ca.ClientId) 
                    .FirstOrDefault();

                if (clientId != null && clientId != Guid.Empty)
                {
                    var clientNotification = new Notification
                    {
                        EventType = EventType.Create,
                        RecipientType = RecipientType.Client,
                        ReferenceType = ReferenceType.Case,
                        ReferenceId = existingCase.Id,
                        Title = "قضية جديدة في انتظار موافقتك",
                        Body = $"قام المكتب بنشر القضية رقم {existingCase.Number} باسمك. برجاء الدخول للموافقة.",
                        IsRead = false,
                        TriggeredByUserId = existingCase.CreatedByUserId,
                        RecipientId = clientId.Value
                    };

                    await _repositoryManager.NotificationRepository.AddAsync(clientNotification);
                    await _repositoryManager.CaseRepository.SaveChangesAsync();

                    await _hubContext.Clients.User(clientId.Value.ToString())
                        .SendAsync("ReceiveNotification", new
                        {
                            id = clientNotification.Id,
                            title = clientNotification.Title,
                            body = clientNotification.Body,
                            createdAt = clientNotification.CreatedAt
                        });
                }
            }
            else
            {
                 await _repositoryManager.CaseRepository.SaveChangesAsync();
            }

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }
    }
}