namespace VardiyaAnalizor.Models;

public sealed class ClassifiedRecord
{
    public required string PersonelAdiSoyadi { get; init; }

    public DateTime? GirisDateTime { get; init; }
    public DateTime? CikisDateTime { get; init; }

    public string? GirisKapisi { get; init; }
    public string? CikisKapisi { get; init; }

    public TimeSpan? ToplamSure { get; init; }

    public SiniflandirmaTipi SiniflandirmaTipi { get; init; }

    public VardiyaTuru? VardiyaTuru { get; init; }

    public string? Aciklama { get; init; }

    /// <summary>
    /// Kaydın hangi ham/parsel kayıtlardan türediği (ör. "Gun1 satır 12 + Gun2 satır 8").
    /// </summary>
    public string? SourceInfo { get; init; }

    public IReadOnlyList<ParsedRecord> SourceRecords { get; init; } = Array.Empty<ParsedRecord>();
}

