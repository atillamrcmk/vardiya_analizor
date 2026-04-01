using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.Services;

/// <summary>
/// İki (veya çok) kapılı sistemlerde çıkışın bazen yine "giriş" sütununda düşmesi durumunda:
/// aynı kişi, aynı takvim günü için ardışık "yalnızca giriş" kayıtlarını (t1, t2, ...) sırayla
/// (giriş, çıkış), (giriş, çıkış), ... şeklinde tek satırlık mesaiye dönüştürür.
/// </summary>
public sealed class SameDayGirisOnlyPairingService
{
    private static readonly TimeSpan MinGap = TimeSpan.FromMinutes(1);

    /// <returns>Birleştirilmiş kayıtlar ve kaç adet (giriş+giriş) çiftinin tek mesaiye indirgendiği.</returns>
    public (IReadOnlyList<ParsedRecord> Records, int MergedPairCount) Apply(IReadOnlyList<ParsedRecord> records)
    {
        var complete = new List<ParsedRecord>();
        var girisOnly = new List<ParsedRecord>();
        var rest = new List<ParsedRecord>();

        foreach (var r in records)
        {
            if (r.GirisDateTime is not null && r.CikisDateTime is not null)
                complete.Add(r);
            else if (r.GirisDateTime is not null && r.CikisDateTime is null)
                girisOnly.Add(r);
            else
                rest.Add(r);
        }

        var mergedPairCount = 0;
        var merged = new List<ParsedRecord>();

        foreach (var g in girisOnly.GroupBy(
                     r =>
                         $"{TextNormalize.NormalizePersonName(r.PersonelAdiSoyadi)}\u001F{r.GirisDateTime!.Value.Date:yyyy-MM-dd}",
                     StringComparer.OrdinalIgnoreCase))
        {
            var ordered = g.OrderBy(r => r.GirisDateTime).ToList();
            var i = 0;
            while (i < ordered.Count)
            {
                if (i + 1 < ordered.Count)
                {
                    var a = ordered[i];
                    var b = ordered[i + 1];
                    var gap = b.GirisDateTime!.Value - a.GirisDateTime!.Value;
                    if (gap >= MinGap && b.GirisDateTime > a.GirisDateTime)
                    {
                        merged.Add(MergeAdjacentPassages(a, b));
                        mergedPairCount++;
                        i += 2;
                        continue;
                    }
                }

                merged.Add(ordered[i]);
                i++;
            }
        }

        var all = new List<ParsedRecord>(complete.Count + merged.Count + rest.Count);
        all.AddRange(complete);
        all.AddRange(merged);
        all.AddRange(rest);
        return (all, mergedPairCount);
    }

    private static ParsedRecord MergeAdjacentPassages(ParsedRecord first, ParsedRecord second)
    {
        string? note = first.ParseNotu;
        if (!string.IsNullOrWhiteSpace(second.ParseNotu))
            note = string.IsNullOrWhiteSpace(note) ? second.ParseNotu : $"{note} | {second.ParseNotu}";

        return new ParsedRecord
        {
            PersonelAdiSoyadi = first.PersonelAdiSoyadi,
            GirisDateTime = first.GirisDateTime,
            CikisDateTime = second.GirisDateTime,
            GirisKapisi = first.GirisKapisi,
            CikisKapisi = second.GirisKapisi ?? first.GirisKapisi,
            IcerideKalmaSuresiText = null,
            DayIndex = first.DayIndex,
            ParseNotu = note,
            SourceRaw = first.SourceRaw
        };
    }
}
