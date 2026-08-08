using System;

namespace LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Models
{
    public class EditClaimCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string? Facts { get; set; }
        public string? Requests { get; set; }
        public decimal? Amount { get; set; }
    }
}
