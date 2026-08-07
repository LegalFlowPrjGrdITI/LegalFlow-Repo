using System;
using System.Collections.Generic;
using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Queries.Models
{
    public class GetAssignedClientsByCaseIdQuery : IRequest<Response<List<AssignedClientResponse>>>
    {
        public Guid CaseId { get; set; }
        public GetAssignedClientsByCaseIdQuery(Guid caseId) => CaseId = caseId;
    }

    public class AssignedClientResponse
    {
        public Guid AssignmentId { get; set; }
        public Guid ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string? ClientEmail { get; set; }
        public string? ClientPhone { get; set; }
        public AssignmentStatus Status { get; set; }
        public bool Approved { get; set; }
        public DateTime AssignedAt { get; set; }
    }
}
