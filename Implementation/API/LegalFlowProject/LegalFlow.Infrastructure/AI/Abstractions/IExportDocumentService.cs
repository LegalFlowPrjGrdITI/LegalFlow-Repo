using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.AI.Abstractions
{
     public interface IExportDocumentService
    {
        Task<byte[]> ExportPdfAsync(List<ExportSection> sections);

        Task<byte[]> ExportWordAsync(List<ExportSection> sections);
    }
}
