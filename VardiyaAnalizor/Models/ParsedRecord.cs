namespace VardiyaAnalizor.Models;

public sealed class ParsedRecord
{
    public required string PersonelAdiSoyadi { get; init; }

    public DateTime? GirisDateTime { get; init; }
    public DateTime? CikisDateTime { get; init; }

    public string? GirisKapisi { get; init; }
    public string? CikisKapisi { get; init; }

    public string? IcerideKalmaSuresiText { get; init; }

    public SourceDay SourceDay { get; init; }

    public string? ParseNotu { get; init; }

    public RawExcelRecord? SourceRaw { get; init; }
}

