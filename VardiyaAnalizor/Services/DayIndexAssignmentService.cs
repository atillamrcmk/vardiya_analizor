using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.Services;

/// <summary>
/// Tüm dosyadaki satırlardan tekil takvim günlerini çıkarır; her kayda sıra indeksi (DayIndex) atar.
/// </summary>
public sealed class DayIndexAssignmentService
{
    public (IReadOnlyList<ParsedRecord> Records, IReadOnlyList<DateOnly> SortedDistinctDates) Assign(
        IReadOnlyList<ParsedRecord> records)
    {
        var dateSet = new HashSet<DateOnly>();
        foreach (var r in records)
        {
            if (r.GirisDateTime is not null)
                dateSet.Add(DateOnly.FromDateTime(r.GirisDateTime.Value));
            if (r.CikisDateTime is not null)
                dateSet.Add(DateOnly.FromDateTime(r.CikisDateTime.Value));
        }

        var sorted = dateSet.OrderBy(d => d).ToList();
        var list = records.Select(r => WithDayIndex(r, sorted)).ToList();
        return (list, sorted);
    }

    private static ParsedRecord WithDayIndex(ParsedRecord r, List<DateOnly> sorted)
    {
        DateOnly? primary = r.GirisDateTime is not null
            ? DateOnly.FromDateTime(r.GirisDateTime.Value)
            : r.CikisDateTime is not null
                ? DateOnly.FromDateTime(r.CikisDateTime.Value)
                : null;
        var idx = 0;
        if (primary is not null)
        {
            var i = sorted.IndexOf(primary.Value);
            idx = i >= 0 ? i : 0;
        }

        return new ParsedRecord
        {
            PersonelAdiSoyadi = r.PersonelAdiSoyadi,
            GirisDateTime = r.GirisDateTime,
            CikisDateTime = r.CikisDateTime,
            GirisKapisi = r.GirisKapisi,
            CikisKapisi = r.CikisKapisi,
            IcerideKalmaSuresiText = r.IcerideKalmaSuresiText,
            DayIndex = idx,
            ParseNotu = r.ParseNotu,
            SourceRaw = r.SourceRaw
        };
    }
}
