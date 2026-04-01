using System.Globalization;

namespace VardiyaAnalizor.Helpers;

public static class DateTimeParseHelper
{
    /// <summary>Excel OA tarih serisi (örn. 45321) veya tarih+saaat birleşik seri.</summary>
    private static bool TryParseExcelOaDate(string dateText, out DateOnly date)
    {
        date = default;
        var normalized = dateText.Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var oa))
            return false;
        // Excel tarih aralığı (yaklaşık 1930–2170); saf saat kesri (0–1) hariç
        if (oa is < 20000 or > 100000)
            return false;
        try
        {
            var dt = DateTime.FromOADate(oa);
            date = DateOnly.FromDateTime(dt);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Excel saat: günün kesri (0 ile 1 arası, örn. 0,75 = 18:00).</summary>
    private static bool TryParseExcelTimeFraction(string timeText, out TimeOnly time)
    {
        time = default;
        var normalized = timeText.Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var frac))
            return false;
        if (frac is < 0 or >= 1)
            return false;
        time = TimeOnly.FromTimeSpan(TimeSpan.FromTicks((long)(frac * TimeSpan.TicksPerDay)));
        return true;
    }

    private static readonly string[] DateFormats =
    [
        "d.M.yyyy",
        "dd.MM.yyyy",
        "d/M/yyyy",
        "dd/MM/yyyy",
        "yyyy-MM-dd",
        "M/d/yyyy",
        "MM/dd/yyyy",
        // Excel metin / hücre birleşik tarih-saat: "31.03.2026 00:00:00"
        "dd.MM.yyyy HH:mm:ss",
        "d.M.yyyy H:mm:ss",
        "dd.MM.yyyy H:mm:ss",
        "d.M.yyyy HH:mm:ss"
    ];

    private static readonly string[] TimeFormats =
    [
        "H:mm",
        "HH:mm",
        "H:mm:ss",
        "HH:mm:ss",
        "dd.MM.yyyy HH:mm:ss",
        "d.M.yyyy H:mm:ss",
        "dd.MM.yyyy H:mm:ss",
        "d.M.yyyy HH:mm:ss"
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

        // "31.03.2026 00:00:00" gibi tam DateTime metni (DateOnly tek başına reddedebiliyor)
        if (DateTime.TryParse(dateText, TrCulture.Culture, DateTimeStyles.AllowWhiteSpaces, out var dt))
        {
            date = DateOnly.FromDateTime(dt);
            return true;
        }

        if (DateTime.TryParse(dateText, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dt))
        {
            date = DateOnly.FromDateTime(dt);
            return true;
        }

        if (TryParseExcelOaDate(dateText, out date))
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

        if (TryParseExcelTimeFraction(timeText, out time))
            return true;

        // Saat sütununda bazen tam tarih-saat gelir: "30.03.2026 17:08:01"
        if (DateTime.TryParse(timeText, TrCulture.Culture, DateTimeStyles.AllowWhiteSpaces, out var dt))
        {
            time = TimeOnly.FromDateTime(dt);
            return true;
        }

        if (DateTime.TryParse(timeText, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dt))
        {
            time = TimeOnly.FromDateTime(dt);
            return true;
        }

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

