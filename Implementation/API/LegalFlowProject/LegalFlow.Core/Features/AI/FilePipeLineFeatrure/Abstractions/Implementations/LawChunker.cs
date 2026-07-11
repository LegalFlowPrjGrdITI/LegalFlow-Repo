using System.Text.RegularExpressions;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Implementations;

public class LawChunker
{
    private static readonly Regex ArticlePattern =
        new(@"(?=(مادة|المادة)\s*\(?\d+\)?)", RegexOptions.Compiled);

    public List<string> ChunkByArticles(string text, int maxChars = 1200, int overlap = 150)
    {
        var parts = ArticlePattern.Split(text)
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim())
            .ToList();

        var chunks = new List<string>();
        foreach (var part in parts)
        {
            if (part.Length <= maxChars)
            {
                chunks.Add(part);
                continue;
            }

            int start = 0;
            while (start < part.Length)
            {
                int len = Math.Min(maxChars, part.Length - start);
                chunks.Add(part.Substring(start, len));
                start += maxChars - overlap;
            }
        }
        return chunks;
    }
}