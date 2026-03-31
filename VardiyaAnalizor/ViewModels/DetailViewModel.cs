using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.ViewModels;

public sealed class DetailViewModel : ObservableObject
{
    public string PersonelAdiSoyadi { get; }
    public string Summary { get; }
    public IReadOnlyList<ParsedRecord> SourceRecords { get; }

    public DetailViewModel(ClassifiedRecord record)
    {
        PersonelAdiSoyadi = record.PersonelAdiSoyadi;
        var inTxt = record.GirisDateTime?.ToString("dd.MM.yyyy HH:mm", TrCulture.Culture) ?? "-";
        var outTxt = record.CikisDateTime?.ToString("dd.MM.yyyy HH:mm", TrCulture.Culture) ?? "-";
        var dur = record.ToplamSure is null ? "-" : $"{(int)record.ToplamSure.Value.TotalHours:00}:{record.ToplamSure.Value.Minutes:00}";
        Summary = $"{record.SiniflandirmaTipi} | Giriş: {inTxt} | Çıkış: {outTxt} | Süre: {dur} | {record.Aciklama}";
        SourceRecords = record.SourceRecords;
    }
}

