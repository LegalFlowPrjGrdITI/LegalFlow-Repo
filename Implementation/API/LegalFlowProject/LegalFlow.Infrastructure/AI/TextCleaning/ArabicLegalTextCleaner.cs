//using System.Text.RegularExpressions;

//namespace LegalFlow.Infrastructure.AI.TextCleaning;


//public class ArabicLegalTextCleaner : ITextCleaner
//{
//    // تشكيل: فتحة، ضمة، كسرة، سكون، تنوين، شدة... إلخ
//    private static readonly Regex TashkeelPattern =
//        new(@"[\u064B-\u065F\u0670\u06D6-\u06ED]", RegexOptions.Compiled);

//    // مسافات/أسطر متكررة
//    private static readonly Regex MultiWhitespace =
//        new(@"[ \t]+", RegexOptions.Compiled);

//    private static readonly Regex MultiNewlines =
//        new(@"\n{2,}", RegexOptions.Compiled);

//    // رموز تحكم غير مرئية (باستثناء \n و \t)
//    private static readonly Regex ControlChars =
//        new(@"[\u0000-\u0008\u000B\u000C\u000E-\u001F\u200B-\u200F\u202A-\u202E]", RegexOptions.Compiled);

//    public string Clean(string rawText)
//    {
//        if (string.IsNullOrWhiteSpace(rawText))
//            return string.Empty;

//        var text = rawText;

//        text = ControlChars.Replace(text, "");
//        text = NormalizeArabicLetters(text);
//        text = NormalizeArabicDigits(text);
//        text = TashkeelPattern.Replace(text, "");
//        text = MultiWhitespace.Replace(text, " ");
//        text = MultiNewlines.Replace(text, "\n");

//        return text.Trim();
//    }

//    private static string NormalizeArabicLetters(string text)
//    {
//        return text;
//        //.Replace('أ', 'ا')
//        //.Replace('إ', 'ا')
//        //.Replace('آ', 'ا')
//        //.Replace('ى', 'ي')
//        //.Replace('ة', 'ه');
//    }

//    private static string NormalizeArabicDigits(string text)
//    {
//        var sb = new StringBuilder(text.Length);
//        foreach (var c in text)
//        {
//            sb.Append(c switch
//            {
//                >= '٠' and <= '٩' => (char)(c - '٠' + '0'),
//                _ => c
//            });
//        }
//        return sb.ToString();
//    }
//}

using System.Text.RegularExpressions;

namespace LegalFlow.Infrastructure.AI.TextCleaning;

public class ArabicLegalTextCleaner : ITextCleaner
{
    // 1- التشكيل والتطويل (الكشيدة)
    private static readonly Regex TashkeelAndTatweelPattern =
        new(@"[\u064B-\u065F\u0670\u06D6-\u06ED\u0640]", RegexOptions.Compiled);

    // 2- المسافات المتكررة (Tab والمسافات العادية)
    private static readonly Regex MultiWhitespace =
        new(@"[ \t]+", RegexOptions.Compiled);

    // 3- السطور الفارغة المتكررة (أكثر من سطرين إلى سطر واحد)
    private static readonly Regex MultiNewlines =
        new(@"\n{3,}", RegexOptions.Compiled);

    // 4- محارف التحكم غير المرئية وأحرف الاتجاهات RTL/LTR
    private static readonly Regex ControlChars =
        new(@"[\u0000-\u0008\u000B\u000C\u000E-\u001F\u200B-\u200F\u202A-\u202E\uFEFF]", RegexOptions.Compiled);

    public string Clean(string rawText)
    {
        if (string.IsNullOrWhiteSpace(rawText))
            return string.Empty;

        // توحيد فاصل السطور لمنع وجود \r المعلقة
        var text = rawText.Replace("\r\n", "\n").Replace('\r', '\n');

        text = ControlChars.Replace(text, "");
        text = TashkeelAndTatweelPattern.Replace(text, ""); // إزالة التشكيل والكشيدة (ـ)
        text = NormalizeArabicDigits(text);               // توحيد الأرقام الشرقية والغربية
        text = MultiWhitespace.Replace(text, " ");
        text = MultiNewlines.Replace(text, "\n\n");          // الحفاظ على فصل الفقرات بسطر فارغ واحـد

        return text.Trim();
    }

    private static string NormalizeArabicDigits(string text)
    {
        var sb = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            sb.Append(c switch
            {
                // الأرقام العربية الهندية (٠-٩)
                >= '٠' and <= '٩' => (char)(c - '٠' + '0'),
                // الأرقام الفارسية/الأوردو (۰-۹)
                >= '۰' and <= '۹' => (char)(c - '۰' + '0'),
                _ => c
            });
        }
        return sb.ToString();
    }
}