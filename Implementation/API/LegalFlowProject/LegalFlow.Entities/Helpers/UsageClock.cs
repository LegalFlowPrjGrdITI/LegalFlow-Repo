namespace LegalFlow.Entities.Helpers;

/// <summary>
/// الحدود اليومية بتتجدد منتصف الليل بتوقيت مصر (مش UTC).
/// كل حسابات "يوم الاستخدام" لازم تعدي من هنا عشان تفضل متسقة.
/// </summary>
public static class UsageClock
{
    private static readonly TimeZoneInfo EgyptTimeZone = ResolveEgyptTimeZone();

    /// <summary>اللحظة الحالية بتوقيت مصر</summary>
    public static DateTime NowLocal =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, EgyptTimeZone);

    /// <summary>يوم الاستخدام الحالي بتوقيت مصر — ده المفتاح المستخدم في UserDailyUsage</summary>
    public static DateOnly Today =>
        DateOnly.FromDateTime(NowLocal);

    /// <summary>
    /// موعد تجديد الحدود = منتصف الليل الجاي بتوقيت مصر، مرجّع بالـ UTC.
    /// </summary>
    public static DateTime NextResetUtc()
    {
        var nextLocalMidnight = NowLocal.Date.AddDays(1);

        return TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(nextLocalMidnight, DateTimeKind.Unspecified),
            EgyptTimeZone);
    }

    private static TimeZoneInfo ResolveEgyptTimeZone()
    {
        // ويندوز بيستخدم "Egypt Standard Time" ولينكس بيستخدم "Africa/Cairo"
        foreach (var id in new[] { "Egypt Standard Time", "Africa/Cairo" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
                // نجرب اللي بعده
            }
            catch (InvalidTimeZoneException)
            {
                // نجرب اللي بعده
            }
        }

        // آخر حل: UTC+2 ثابت (توقيت مصر الشتوي)
        return TimeZoneInfo.CreateCustomTimeZone(
            "LegalFlow.Egypt",
            TimeSpan.FromHours(2),
            "Egypt",
            "Egypt");
    }
}
