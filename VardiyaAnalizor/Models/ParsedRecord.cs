namespace VardiyaAnalizor.Models;

public sealed class ParsedRecord
{
    public required string PersonelAdiSoyadi { get; init; }

    public DateTime? GirisDateTime { get; init; }
    public DateTime? CikisDateTime { get; init; }

    public string? GirisKapisi { get; init; }
    public string? CikisKapisi { get; init; }

    public string? IcerideKalmaSuresiText { get; init; }

    /// <summary>Dosyadaki tekil gün listesindeki sıra (0 tabanlı). Tek dosyada çok günlük veri için kullanılır.</summary>
    public int DayIndex { get; init; }

    /// <summary>1 tabanlı gün sıra numarası (görüntüleme).</summary>
    public int GunEtiketi => DayIndex + 1;

    public string? ParseNotu { get; init; }

    public RawExcelRecord? SourceRaw { get; init; }
}

