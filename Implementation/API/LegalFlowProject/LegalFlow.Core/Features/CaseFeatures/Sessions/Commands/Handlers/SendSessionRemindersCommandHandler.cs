using LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models;
using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Handlers;

public class SendSessionRemindersCommandHandler : ResponseHandler,
    IRequestHandler<SendSessionRemindersCommand, Response<string>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMediator _mediator;

    public SendSessionRemindersCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager,
        IMediator mediator) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _mediator = mediator;
    }

    public async Task<Response<string>> Handle(SendSessionRemindersCommand request, CancellationToken cancellationToken)
    {
        var reminderWindow = DateTime.UtcNow.AddHours(24);

        var upcomingSessions = await _repositoryManager.SessionRepository
            .GetTableAsTracking()
            .Include(s => s.Case)
                .ThenInclude(c => c.CaseAssignments)
                    .ThenInclude(ca => ca.Lawyer)
               .Include(s => s.Case)
            .ThenInclude(c => c.CaseAssignments)
                .ThenInclude(ca => ca.Client)
            .Where(s => s.ReminderSent!=true
                 && s.StartAt > DateTime.UtcNow
                 && s.StartAt <= reminderWindow)
            .ToListAsync(cancellationToken);

        var sentCount = 0;

        foreach (var session in upcomingSessions)
        {
            var activeAssignments = session.Case.CaseAssignments
           .Where(ca => ca.Status == AssignmentStatus.Active || ca.Status == AssignmentStatus.Approved)
           .ToList();

            var lawyerEmails = activeAssignments
           .Where(ca => ca.RecipientType == RecipientType.Lawyer && ca.Lawyer != null)
           .Select(ca => ca.Lawyer.Email)
           .Where(e => !string.IsNullOrWhiteSpace(e))
           .Distinct();

            bool allSucceeded=true;
            foreach (var email in lawyerEmails)
            {
                var emailResult = await _mediator.Send(new SendEmailCommand
                {
                    Email = email!,
                    Subject = "تذكير بموعد جلسة قادمة",
                    Message = $"لديك جلسة بتاريخ {session.StartAt:yyyy-MM-dd HH:mm} " +
                $"للقضية رقم {session.Case.Number}. برجاء الاستعداد لها."
                }, cancellationToken);

                if (emailResult.Succeeded)
                    sentCount++;
                else
                    allSucceeded = false;
            }

            var clientEmails = activeAssignments
            .Where(ca => ca.RecipientType == RecipientType.Client && ca.Client != null)
            .Select(ca => ca.Client.Email)
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Distinct();

            foreach (var email in clientEmails)
            {
                var emailResult = await _mediator.Send(new SendEmailCommand
                {
                    Email = email!,
                    Subject = "تذكير بموعد جلستك القادمة",
                    Message = $"نود تذكيرك بأن لديك جلسة بتاريخ {session.StartAt:yyyy-MM-dd HH:mm} " +
                              $"في القضية رقم {session.Case.Number}. برجاء التواصل مع محاميك لأي استفسار."
                }, cancellationToken);
                if (emailResult.Succeeded)
                    sentCount++;
                else
                    allSucceeded = false;
            }

            session.ReminderSent = allSucceeded;
        }

        if (upcomingSessions.Any())
            await _repositoryManager.SaveChangesAsync();

        return Success($"تم إرسال {sentCount} تذكير لـ {upcomingSessions.Count} جلسة.");
    }
}