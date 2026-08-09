using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.LawFiles.Results
{
    public class AdminLawFileDto
    {
        public Guid Id { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
