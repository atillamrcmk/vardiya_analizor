using System.Globalization;

namespace VardiyaAnalizor.Helpers;

public static class DateTimeParseHelper
{
    private static readonly string[] DateFormats =
    [
        "d.M.yyyy",
        "dd.MM.yyyy",
        "d/M/yyyy",
        "dd/MM/yyyy",
        "yyyy-MM-dd",
        "M/d/yyyy",
        "MM/dd/yyyy"
    ];

    private static readonly string[] TimeFormats =
    [
        "H:mm",
        "HH:mm",
        "H:mm:ss",
        "HH:mm:ss"
    ];

    public static bool TryParseDate(string? dateText, out DateOnly date)
    {
        date = default;
        dateText = TextNormalize.NullIfWhiteSpace(dateText);
        if (dateText is null)
            return false;

        if (DateOnly.TryParseExact(dateText, DateFormats, TrCulture.Culture, DateTimeStyles.AllowWhiteSpaces, out date))
            return true;

        // Son çare: TR kültürü serbest parse
        if (DateOnly.TryParse(dateText, TrCulture.Culture, DateTimeStyles.AllowWhiteSpaces, out date))
            return true;

        return false;
    }

    public static bool TryParseTime(string? timeText, out TimeOnly time)
    {
        time = default;
        timeText = TextNormalize.NullIfWhiteSpace(timeText);
        if (timeText is null)
            return false;

        if (TimeOnly.TryParseExact(timeText, TimeFormats, TrCulture.Culture, DateTimeStyles.AllowWhiteSpaces, out time))
            return true;

        if (TimeOnly.TryParse(timeText, TrCulture.Culture, DateTimeStyles.AllowWhiteSpaces, out time))
            return true;

        return false;
    }

    public static DateTime? Combine(DateOnly? date, TimeOnly? time)
    {
        if (date is null || time is null)
            return null;
        return date.Value.ToDateTime(time.Value);
    }

    public static bool IsSameDay(DateTime? a, DateTime? b)
    {
        if (a is null || b is null) return false;
        return a.Value.Date == b.Value.Date;
    }
}

