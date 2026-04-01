using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.Services;

/// <summary>
/// Excel dosyasındaki tekil takvim günleri ve sınıflandırılmış kayıtların toplam mesai süresini hesaplar.
/// Toplam mesai: süresi bilinen tüm birleşik kayıtların (ToplamSure) toplamıdır (çok personel / çok vardiya = toplam kişi-saat).
/// </summary>
public sealed class CalismaOzetiService
{
    public DosyaCalismaOzeti Hesapla(IReadOnlyList<DateOnly> tekilGunler, IReadOnlyList<ClassifiedRecord> tumKayitlar)
    {
        if (tekilGunler.Count == 0 && tumKayitlar.Count == 0)
            return DosyaCalismaOzeti.Bos;

        TimeSpan toplam = TimeSpan.Zero;
        foreach (var c in tumKayitlar)
        {
            if (c.ToplamSure is { } t)
                toplam += t;
        }

        var tr = StringComparer.Create(TrCulture.Culture, ignoreCase: true);
        var personel = tumKayitlar
            .Select(x => x.PersonelAdiSoyadi.Trim())
            .Where(s => s.Length > 0)
            .Distinct(tr)
            .Count();

        var aralik = "";
        if (tekilGunler.Count == 0)
            aralik = "—";
        else if (tekilGunler.Count == 1)
            aralik = tekilGunler[0].ToString("dd.MM.yyyy", TrCulture.Culture);
        else
        {
            var a = tekilGunler[0];
            var b = tekilGunler[^1];
            aralik = $"{a:dd.MM.yyyy} – {b:dd.MM.yyyy}";
        }

        return new DosyaCalismaOzeti(tekilGunler.Count, toplam, personel, aralik);
    }
}
