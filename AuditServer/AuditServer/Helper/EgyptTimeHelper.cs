namespace AuditServer.Helpers;

/// <summary>
/// أداة موحدة للحصول على التاريخ والوقت الحالي بتوقيت مصر (يدعم التوقيت الشتوي والصيفي)
/// </summary>
public static class EgyptTimeHelper
{
    private static readonly TimeZoneInfo EgyptTimeZone = ResolveEgyptTimeZone();

    /// <summary>
    /// الوقت الحالي بتوقيت مصر
    /// </summary>
    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, EgyptTimeZone);

    /// <summary>
    /// تاريخ اليوم (الساعة 00:00:00) بتوقيت مصر
    /// </summary>
    public static DateTime Today => Now.Date;

    /// <summary>
    /// حساب المدة المتبقية حتى الساعة 12:00:05 منتصف الليل بتوقيت مصر
    /// </summary>
    public static TimeSpan GetDelayUntilNextMidnight()
    {
        var egyptNow = Now;
        var nextMidnight = egyptNow.Date.AddDays(1).AddSeconds(5);
        return nextMidnight - egyptNow;
    }

    private static TimeZoneInfo ResolveEgyptTimeZone()
    {
        // Linux / macOS / Docker يستخدم IANA ID، و Windows يستخدم Windows ID
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
        }
    }
}