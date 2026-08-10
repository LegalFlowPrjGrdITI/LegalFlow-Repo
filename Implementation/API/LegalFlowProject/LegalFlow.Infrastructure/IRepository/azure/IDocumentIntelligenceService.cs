using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.IRepository.azure
{
    public interface IDocumentIntelligenceService
    {
        Task<string> ExtractTextAsync(Stream fileStream);
    }
}
