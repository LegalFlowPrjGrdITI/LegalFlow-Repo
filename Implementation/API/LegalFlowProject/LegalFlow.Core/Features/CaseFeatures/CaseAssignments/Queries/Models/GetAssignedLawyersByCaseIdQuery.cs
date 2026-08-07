using System;
using System.Collections.Generic;
using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Queries.Models
{
    public class GetAssignedLawyersByCaseIdQuery : IRequest<Response<List<AssignedLawyerResponse>>>
    {
        public Guid CaseId { get; set; }
        public GetAssignedLawyersByCaseIdQuery(Guid caseId) => CaseId = caseId;
    }

    public class AssignedLawyerResponse
    {
        public Guid AssignmentId { get; set; }
        public Guid LawyerId { get; set; }
        public string LawyerName { get; set; } = string.Empty;
        public string? LawyerEmail { get; set; }
        public string? LawyerPhone { get; set; }
        public string? BarNumber { get; set; }
        public string? OfficeName { get; set; }
        public AssignmentStatus Status { get; set; }
        public bool Approved { get; set; }
        public DateTime AssignedAt { get; set; }
    }
}
