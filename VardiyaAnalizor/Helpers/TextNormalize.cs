namespace VardiyaAnalizor.Helpers;

public static class TextNormalize
{
    public static string? NullIfWhiteSpace(string? s)
    {
        if (string.IsNullOrWhiteSpace(s))
            return null;
        return s.Trim();
    }

    public static string NormalizePersonName(string? s)
    {
        var t = NullIfWhiteSpace(s) ?? string.Empty;
        // Kurumsal raporlarda bazen çift boşluk / sekme geliyor
        while (t.Contains("  ", StringComparison.Ordinal))
            t = t.Replace("  ", " ", StringComparison.Ordinal);
        return t.Trim();
    }
}

