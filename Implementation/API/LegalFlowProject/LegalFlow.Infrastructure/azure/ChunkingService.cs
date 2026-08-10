using LegalFlow.Infrastructure.IRepository.azure;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.azure
{
    public class ChunkingService : IChunkingService
    {
        public List<string> SplitToChunks(string text, int chunkSize = 500)
        {
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var chunks = new List<string>();

            for (int i = 0; i < words.Length; i += chunkSize)
            {
                var chunk = string.Join(' ', words.Skip(i).Take(chunkSize));
                chunks.Add(chunk);
            }

            return chunks;
        }
    }
}
