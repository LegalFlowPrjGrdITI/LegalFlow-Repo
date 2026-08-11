using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.azure.Commands.Models
{
    public class UploadDocumentCommand : IRequest<UploadDocumentResult>
    {
        public IFormFile File { get; set; }
        public int DocumentId { get; set; }
    }

    public class UploadDocumentResult
    {
        public bool Success { get; set; }
        public int ChunksCount { get; set; }
        public string ExtractedText { get; set; }
    }
    public class UploadDocumentRequest
    {
        public IFormFile File { get; set; }
        public int DocumentId { get; set; }
    }
}
