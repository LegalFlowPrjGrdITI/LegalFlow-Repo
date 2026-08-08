
using System;
using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models
{
    public class EditSessionCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateOnly Date { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public string? Location { get; set; }
        public SessionType Type { get; set; }
        public SessionStatus Status { get; set; } = SessionStatus.Scheduled;
    }

    //﻿using LegalFlow.Entities.Enums;
    //using System;
    //using System.Collections.Generic;
    //using System.Text;

    namespace LegalFlow.Core.Features.Sessions.Commands.Models
    {
        public class EditSessionCommand : IRequest<Response<string>>
        {

            public Guid Id { get; set; }


            public Guid CaseId { get; set; }


            public string Number { get; set; } = string.Empty;


            public string Title { get; set; } = string.Empty;


            public SessionType Type { get; set; }


            public string? Notes { get; set; }


            public string? Location { get; set; }


            public SessionStatus Status { get; set; }


            public DateOnly Date { get; set; }


            public DateTime StartAt { get; set; }


            public DateTime EndAt { get; set; }

        }


    }
}