namespace LegalFlow.Core.Features.Sessions.Commands.Models
{
    public class AddSessionCommand : IRequest<Response<string>>
    {
        public Guid CaseId { get; set; }
        public string Number { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public string? Notes { get; set; }
    }
}