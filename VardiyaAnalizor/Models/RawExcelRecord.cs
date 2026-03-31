namespace VardiyaAnalizor.Models;

public sealed class RawExcelRecord
{
    public required string PersonelAdiSoyadi { get; init; }

    public string? GirisTarihiText { get; init; }
    public string? GirisSaatiText { get; init; }
    public string? GirisKapisi { get; init; }

    public string? CikisTarihiText { get; init; }
    public string? CikisSaatiText { get; init; }
    public string? CikisKapisi { get; init; }

    public string? IcerideKalmaSuresiText { get; init; }

    public SourceDay SourceDay { get; init; }
}

