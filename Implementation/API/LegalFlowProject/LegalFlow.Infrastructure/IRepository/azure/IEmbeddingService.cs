using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.IRepository.azure
{
    public interface IEmbeddingService
    {
        Task<float[]> GetEmbeddingAsync(string text);
    }
}
