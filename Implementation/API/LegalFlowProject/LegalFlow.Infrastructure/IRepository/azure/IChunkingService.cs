using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.IRepository.azure
{
    public interface IChunkingService
    {
        List<string> SplitToChunks(string text, int chunkSize = 500);
    }
}
