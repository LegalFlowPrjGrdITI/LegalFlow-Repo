using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.IRepository.azure
{
    public interface IVectorStoreService
    {
        Task StoreAsync(int documentId, int chunkIndex, string text, float[] vector);
    }
}
