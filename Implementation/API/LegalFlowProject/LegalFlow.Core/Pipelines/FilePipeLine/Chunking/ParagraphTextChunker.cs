using LegalFlow.Core.Pipelines.FilePipeLine.Chunking.Models;
using System.Text;
using System.Text.RegularExpressions;

namespace LegalFlow.Core.Pipelines.FilePipeLine.Chunking;

public sealed class ParagraphTextChunker : ITextChunker
{
    private readonly ChunkingOptions _options;

    public ParagraphTextChunker(ChunkingOptions options)
    {
        _options = options;
    }

    public Task<IReadOnlyList<TextChunk>> ChunkAsync(ChunkingContext context)
    {
        var paragraphs = SplitParagraphs(context.Text);

        var chunks = BuildChunks(paragraphs);

        var result = ApplyOverlap(chunks);

        return Task.FromResult(result);
    }

    private static List<string> SplitParagraphs(string text)
    {
        return text
            .Split(
                ["\r\n\r\n", "\n\n"],
                StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
    }

    private List<TextChunk> BuildChunks(List<string> paragraphs)
    {
        var chunks = new List<TextChunk>();

        var builder = new StringBuilder();

        var index = 0;

        foreach (var paragraph in paragraphs)
        {
            if (builder.Length == 0)
            {
                if (paragraph.Length > _options.MaxChunkLength)
                {
                    AddLargeParagraph(
                        paragraph,
                        chunks,
                        ref builder,
                        ref index);

                    continue;
                }
                continue;
            }

            if (builder.Length + paragraph.Length <= _options.MaxChunkLength)
            {
                builder.AppendLine();
                builder.AppendLine();
                if (paragraph.Length > _options.MaxChunkLength)
                {
                    AddLargeParagraph(
                        paragraph,
                        chunks,
                        ref builder,
                        ref index);

                    continue;
                }
            }
            else
            {
                chunks.Add(CreateChunk(index++, builder.ToString()));

                builder.Clear();

                if (paragraph.Length > _options.MaxChunkLength)
                {
                    AddLargeParagraph(
                        paragraph,
                        chunks,
                        ref builder,
                        ref index);

                    continue;
                }
            }
        }

        if (builder.Length > 0)
        {
            chunks.Add(CreateChunk(index, builder.ToString()));
        }

        return chunks;
    }
    private void AddLargeParagraph(
        string paragraph, List<TextChunk> chunks,
        ref StringBuilder builder, ref int index)
    {
        if (builder.Length > 0)
        {
            chunks.Add(CreateChunk(index++, builder.ToString()));
            builder.Clear();
        }

        var sentences = SplitSentences(paragraph);

        foreach (var sentence in sentences)
        {
            if (builder.Length == 0)
            {
                if (sentence.Length > _options.MaxChunkLength)
                {
                    foreach (var piece in SplitWords(sentence))
                    {
                        chunks.Add(CreateChunk(index++, piece));
                    }

                    continue;
                }
                continue;
            }

            if (builder.Length + sentence.Length <= _options.MaxChunkLength)
            {
                builder.Append(' ');
                if (sentence.Length > _options.MaxChunkLength)
                {
                    foreach (var piece in SplitWords(sentence))
                    {
                        chunks.Add(CreateChunk(index++, piece));
                    }

                    continue;
                }
            }
            else
            {
                chunks.Add(CreateChunk(index++, builder.ToString()));

                builder.Clear();

                if (sentence.Length > _options.MaxChunkLength)
                {
                    foreach (var piece in SplitWords(sentence))
                    {
                        chunks.Add(CreateChunk(index++, piece));
                    }

                    continue;
                }
            }
        }
    }
    private static List<string> SplitSentences(string paragraph)
    {
        return Regex.Split(
                paragraph,
                @"(?<=[\.!\?؟])\s+")
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
    }
    private IEnumerable<string> SplitWords(string sentence)
    {
        var words = sentence.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries);

        var builder = new StringBuilder();

        foreach (var word in words)
        {
            if (builder.Length == 0)
            {
                builder.Append(word);
                continue;
            }

            if (builder.Length + word.Length + 1 <= _options.MaxChunkLength)
            {
                builder.Append(' ');
                builder.Append(word);
            }
            else
            {
                yield return builder.ToString();

                builder.Clear();

                builder.Append(word);
            }
        }

        if (builder.Length > 0)
            yield return builder.ToString();
    }
    private static TextChunk CreateChunk(int index, string text)
    {
        return new TextChunk
        {
            Index = index,
            Text = text.Trim(),
            Metadata = new Dictionary<string, object>()

        };
    }
    private IReadOnlyList<TextChunk> ApplyOverlap(
    IReadOnlyList<TextChunk> chunks)
    {
        if (_options.OverlapSentences <= 0)
            return chunks;

        var result = new List<TextChunk>();

        for (int i = 0; i < chunks.Count; i++)
        {
            if (i == 0)
            {
                result.Add(chunks[i]);
                continue;
            }

            var previous = chunks[i - 1];
            var current = chunks[i];

            var overlap = previous.Text.Length <= _options.OverlapSentences
                ? previous.Text
                : previous.Text[^_options.OverlapSentences..];

            result.Add(new TextChunk
            {
                Index = current.Index,
                Text = overlap + Environment.NewLine + current.Text,
                Metadata = current.Metadata
            });
        }

        return result;
    }
}