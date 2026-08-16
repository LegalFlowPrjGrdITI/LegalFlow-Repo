using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Common.Behaviors
{
    public interface IFileUploadRequest
    {
        long FileSizeInBytes { get; }
    }
}
