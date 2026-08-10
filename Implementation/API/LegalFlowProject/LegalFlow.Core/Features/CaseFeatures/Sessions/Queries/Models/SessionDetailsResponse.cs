using LegalFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Sessions.Queries.Models
{
    public class SessionDetailsResponse
    {
        public Guid Id { get; set; }

        public string Number { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;


        public DateOnly Date { get; set; }


        public DateTime StartAt { get; set; }

        public DateTime EndAt { get; set; }


        public SessionType Type { get; set; }

        public SessionStatus Status { get; set; }


        public string? Notes { get; set; }

        public string? Location { get; set; }


        public Guid CaseId { get; set; }

        public string CaseNumber { get; set; } = string.Empty;

        public string CaseTitle { get; set; } = string.Empty;
    }
}