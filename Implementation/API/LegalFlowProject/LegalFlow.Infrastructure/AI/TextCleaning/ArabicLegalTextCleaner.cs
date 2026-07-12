using LegalFlow.Infrastructure.AI.Abstractions;
using System.Text;
using System.Text.RegularExpressions;

namespace LegalFlow.Infrastructure.AI.TextCleaning;


public class ArabicLegalTextCleaner : ITextCleaner
{
    // تشكيل: فتحة، ضمة، كسرة، سكون، تنوين، شدة... إلخ
    private static readonly Regex TashkeelPattern =
        new(@"[\u064B-\u065F\u0670\u06D6-\u06ED]", RegexOptions.Compiled);

    // مسافات/أسطر متكررة
    private static readonly Regex MultiWhitespace =
        new(@"[ \t]+", RegexOptions.Compiled);

    private static readonly Regex MultiNewlines =
        new(@"\n{2,}", RegexOptions.Compiled);

    // رموز تحكم غير مرئية (باستثناء \n و \t)
    private static readonly Regex ControlChars =
        new(@"[\u0000-\u0008\u000B\u000C\u000E-\u001F\u200B-\u200F\u202A-\u202E]", RegexOptions.Compiled);

    public string Clean(string rawText)
    {
        if (string.IsNullOrWhiteSpace(rawText))
            return string.Empty;

        var text = rawText;

        text = ControlChars.Replace(text, "");
        text = NormalizeArabicLetters(text);
        text = NormalizeArabicDigits(text);
        text = TashkeelPattern.Replace(text, "");
        text = MultiWhitespace.Replace(text, " ");
        text = MultiNewlines.Replace(text, "\n");

        return text.Trim();
    }

    private static string NormalizeArabicLetters(string text)
    {
        return text
            .Replace('أ', 'ا')
            .Replace('إ', 'ا')
            .Replace('آ', 'ا')
            .Replace('ى', 'ي')   // ألف مقصورة -> ياء (اختياري حسب دقة البحث المطلوبة)
            .Replace('ة', 'ه');  // تاء مربوطة -> هاء (اختياري - راجع الملاحظة تحت)
    }

    private static string NormalizeArabicDigits(string text)
    {
        var sb = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            sb.Append(c switch
            {
                >= '٠' and <= '٩' => (char)(c - '٠' + '0'),
                _ => c
            });
        }
        return sb.ToString();
    }
}