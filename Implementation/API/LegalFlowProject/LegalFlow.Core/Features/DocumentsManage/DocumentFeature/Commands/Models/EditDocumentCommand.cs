using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models
{
    public class EditDocumentCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public Guid? DocumentCategoryId { get; set; }
        public bool IsConfidential { get; set; }
    }
}
