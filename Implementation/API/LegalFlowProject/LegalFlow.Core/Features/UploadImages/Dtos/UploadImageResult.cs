using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.UploadImages.Dtos
{
    public sealed class UploadImageResult
    {
        public string Url { get; set; } = string.Empty;
        public string PublicId { get; set; } = string.Empty;
    }
}
