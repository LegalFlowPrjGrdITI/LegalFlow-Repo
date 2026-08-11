namespace LegalFlow.Infrastructure.AI.Chunks;

using System;
using System.Collections.Generic;

using System.Text.RegularExpressions;



public class LawChunker
{
    // Regex مرن يرصد كافة أشكال المواد القانونية (أرقام عربية/إنجليزية أو نصوص)
    private static readonly Regex ArticleRegex = new(
        @"(?im)^\s*\(?\s*(?:مادة|المادة)\s+(?:\(\s*[0-9٠-٩]+\s*\)|[0-9٠-٩]+|[\u0600-\u06FF\s]+)\s*\)?",
        RegexOptions.Compiled | RegexOptions.Multiline);

    public List<string> ChunkByArticles(string text, int maxChars = 1200, int overlap = 150)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        var matches = ArticleRegex.Matches(text);

        // إذا لم يتم العثور على مواد، يتم التقطيع التلقائي بحسب الطول والـ Overlap
        if (matches.Count == 0)
            return SplitLargeText(text, maxChars, overlap);

        var chunks = new List<string>();

        // حفظ التمهيد/المقدمة إن وجدت قبل المادة الأولى
        if (matches[0].Index > 0)
        {
            var intro = text[..matches[0].Index].Trim();
            if (!string.IsNullOrWhiteSpace(intro))
                chunks.AddRange(SplitLargeText(intro, maxChars, overlap));
        }

        // استخراج كل مادة بنصها الكامل
        for (int i = 0; i < matches.Count; i++)
        {
            int start = matches[i].Index;
            int end = i == matches.Count - 1
                ? text.Length
                : matches[i + 1].Index;

            var article = text[start..end].Trim();

            if (article.Length <= maxChars)
            {
                chunks.Add(article);
            }
            else
            {
                chunks.AddRange(SplitLargeText(article, maxChars, overlap));
            }
        }

        return chunks;
    }

    private static List<string> SplitLargeText(string text, int maxChars, int overlap)
    {
        var result = new List<string>();

        if (string.IsNullOrWhiteSpace(text))
            return result;

        int start = 0;

        while (start < text.Length)
        {
            int length = Math.Min(maxChars, text.Length - start);
            result.Add(text.Substring(start, length));

            if (start + length >= text.Length)
                break;

            start += maxChars - overlap;
        }

        return result;
    }
}