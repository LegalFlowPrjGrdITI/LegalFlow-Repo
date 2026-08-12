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
//}using System.Text;
using System.Text.RegularExpressions;

namespace LegalFlow.Infrastructure.AI.TextCleaning;

public class ArabicLegalTextCleaner : ITextCleaner
{
    // 1- محارف التحكم غير المرئية وأحرف الاتجاهات RTL/LTR الشاملة (تغطي U+202C و U+2028 و U+2029)
    private static readonly Regex ControlAndDirectionalChars =
        new(@"[\u0000-\u0008\u000B\u000C\u000E-\u001F\u200B-\u200F\u202A-\u202E\u2028\u2029\uFEFF]", RegexOptions.Compiled);

    // 2- التشكيل والتطويل (الكشيدة)
    private static readonly Regex TashkeelAndTatweelPattern =
        new(@"[\u064B-\u065F\u0670\u06D6-\u06ED\u0640]", RegexOptions.Compiled);

    // 3- دمج الأسطر المنكسرة عشوائياً داخل الجملة الواحدة (مع استثناء الفواصل بين الفقرات)
    private static readonly Regex SingleNewlineInsideParagraph =
        new(@"(?<!\n)\n(?!\n)", RegexOptions.Compiled);

    // 4- المسافات المتكررة (Tab والمسافات العادية)
    private static readonly Regex MultiWhitespace =
        new(@"[ \t]+", RegexOptions.Compiled);

    // 5- السطور الفارغة المتكررة (أكثر من سطرين ترجع لسطر فارغ واحد فقط بين الفقرات)
    private static readonly Regex MultiNewlines =
        new(@"\n{3,}", RegexOptions.Compiled);

    // 6- ضبط المسافات حول علامات الترقيم والأقواس
    private static readonly Regex SpaceBeforePunctuation =
        new(@"\s+([،؛:؟\.!])", RegexOptions.Compiled);
    private static readonly Regex SpaceAfterOpenBracket =
        new(@"([\(\[\{])\s+", RegexOptions.Compiled);
    private static readonly Regex SpaceBeforeCloseBracket =
        new(@"\s+([\)\}\]])", RegexOptions.Compiled);

    public string Clean(string rawText)
    {
        if (string.IsNullOrWhiteSpace(rawText))
            return string.Empty;

        // 1. توحيد الفواصل لمنع وجود \r المعلقة
        var text = rawText.Replace("\r\n", "\n").Replace('\r', '\n');

        // 2. إزالة جميع رموز الاتجاهات الخفية (U+202C وغيره)
        text = ControlAndDirectionalChars.Replace(text, "");

        // 3. إزالة التشكيل والتطويل (ـ)
        text = TashkeelAndTatweelPattern.Replace(text, "");

        // 4. توحيد الأرقام الشرقية والغربية إلى الأرقام القياسية
        text = NormalizeArabicDigits(text);

        // 5. دمج الأسطر المقطوعة عشوائياً داخل الجملة الواحدة
        text = SingleNewlineInsideParagraph.Replace(text, " ");

        // 6. تنظيم المسافات والسطور المتكررة
        text = MultiWhitespace.Replace(text, " ");
        text = MultiNewlines.Replace(text, "\n\n");

        // 7. تحسين شكل الترقيم والأقواس
        text = SpaceBeforePunctuation.Replace(text, "$1");
        text = SpaceAfterOpenBracket.Replace(text, "$1");
        text = SpaceBeforeCloseBracket.Replace(text, "$1");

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