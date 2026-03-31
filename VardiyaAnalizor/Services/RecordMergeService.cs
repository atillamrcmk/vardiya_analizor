using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.Services;

public sealed class RecordMergeService
{
    public IReadOnlyDictionary<string, List<ParsedRecord>> GroupByPerson(IReadOnlyList<ParsedRecord> all)
    {
        return all
            .GroupBy(r => TextNormalize.NormalizePersonName(r.PersonelAdiSoyadi), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.GirisDateTime ?? x.CikisDateTime ?? DateTime.MinValue).ToList(), StringComparer.OrdinalIgnoreCase);
    }
}

