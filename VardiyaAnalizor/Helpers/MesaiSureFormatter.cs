namespace VardiyaAnalizor.Helpers;

public static class MesaiSureFormatter
{
    public static string FormatToplamSure(TimeSpan ts)
    {
        if (ts <= TimeSpan.Zero)
            return "0 saat";
        var h = (int)ts.TotalHours;
        var m = ts.Minutes;
        if (m == 0)
            return $"{h} saat";
        return $"{h} saat {m} dk";
    }
}
