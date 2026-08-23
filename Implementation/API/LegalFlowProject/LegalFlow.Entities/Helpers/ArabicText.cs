using System.Globalization;
using System.Text;

namespace LegalFlow.Entities.Helpers;

/// <summary>
/// تطبيع النص العربي قبل المطابقة النصية.
/// من غير التطبيع ده "المحكمه" مش هتطابق "المَحْكَمَة" ولا "محكمة"،
/// وده أهم سبب إن البحث الحرفي بيرجع نتايج ناقصة.
/// </summary>
public static class ArabicText
{
    private static readonly HashSet<string> StopWords = new(StringComparer.Ordinal)
    {
        "من", "في", "على", "عن", "الى", "او", "و", "مع", "عند", "الي",
        "ما", "اللي", "التي", "الذي", "دي", "ده", "دا", "هذا", "هذه",
        "بتاع", "بتاعه", "كان", "كانت", "يكون", "كل", "اي", "ايه",
        "عايز", "عاوز", "محتاج", "لو", "هو", "هي", "انا", "بحث", "ابحث",
        "the", "a", "an", "of", "in", "on", "for", "to", "and", "or"
    };

    /// <summary>
    /// بيشيل التشكيل والتطويل ويوحّد الألف والياء والتاء المربوطة والأرقام العربية.
    /// </summary>
    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var builder = new StringBuilder(text.Length);

        foreach (var raw in text.Normalize(NormalizationForm.FormKC))
        {
            var c = raw;

            // تشكيل وعلامات إضافية — بتتشال خالص
            if ((c >= 'ً' && c <= 'ٟ') || c == 'ٰ' || c == 'ـ')
                continue;

            c = c switch
            {
                'أ' or 'إ' or 'آ' or 'ٱ' or 'ٲ' or 'ٳ' => 'ا',
                'ى' or 'ئ' => 'ي',
                'ؤ' => 'و',
                'ة' => 'ه',
                'گ' => 'ك',
                'ﭘ' or 'پ' => 'ب',
                _ => c
            };

            // الأرقام العربية الهندية -> لاتيني
            if (c >= '٠' && c <= '٩')
                c = (char)(c - '٠' + '0');
            else if (c >= '۰' && c <= '۹')
                c = (char)(c - '۰' + '0');

            if (char.IsLetterOrDigit(c))
                builder.Append(char.ToLowerInvariant(c));
            else
                builder.Append(' ');
        }

        // ضغط المسافات
        return string.Join(' ', builder.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }

    /// <summary>
    /// بيرجّع كلمات البحث المفيدة بعد التطبيع وشيل حروف الجر والكلمات الحشو.
    /// لو كل الكلمات طلعت حشو بيرجّع الكلمات الأصلية عشان منرجعش قائمة فاضية.
    /// </summary>
    public static List<string> Tokenize(string? text)
    {
        var normalized = Normalize(text);

        if (normalized.Length == 0)
            return new List<string>();

        var all = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

        var meaningful = all
            .Where(t => t.Length >= 2 && !StopWords.Contains(t) && !StopWords.Contains(TrimAl(t)))
            .Select(TrimAl)
            .Where(t => t.Length >= 2)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        return meaningful.Count > 0 ? meaningful : all;
    }

    /// <summary>
    /// بيشيل "ال" التعريف عشان "المحكمة" تطابق "محكمة".
    /// </summary>
    private static string TrimAl(string token)
        => token.Length > 3 && token.StartsWith("ال", StringComparison.Ordinal)
            ? token[2..]
            : token;

    /// <summary>
    /// نسبة كلمات البحث اللي ظهرت جوه النص (0 لـ 1).
    /// </summary>
    public static double MatchRatio(IReadOnlyCollection<string> tokens, string normalizedHaystack)
    {
        if (tokens.Count == 0 || normalizedHaystack.Length == 0)
            return 0d;

        var hits = tokens.Count(token =>
            normalizedHaystack.Contains(token, StringComparison.Ordinal));

        return (double)hits / tokens.Count;
    }
}
