using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.Services;

/// <summary>Aramaya uyan birleşik kayıtlardan tekil çalışma günleri ve toplam süre hesaplar.</summary>
public sealed class PersonelAramaOzetiService
{
    public PersonelAramaOzeti Hesapla(IReadOnlyList<ClassifiedRecord> filtrelenmisKayitlar, string aramaMetni)
    {
        var q = aramaMetni.Trim();
        if (q.Length == 0)
            return PersonelAramaOzeti.Bos;

        if (filtrelenmisKayitlar.Count == 0)
        {
            var bosSatir = $"«{q}» için eşleşen kayıt yok; çalışma günü ve süre hesaplanamadı.";
            return new PersonelAramaOzeti(q, 0, "—", "—", bosSatir);
        }

        var gunler = new HashSet<DateOnly>();
        foreach (var c in filtrelenmisKayitlar)
        {
            if (c.GirisDateTime is not null)
                gunler.Add(DateOnly.FromDateTime(c.GirisDateTime.Value));
            if (c.CikisDateTime is not null)
                gunler.Add(DateOnly.FromDateTime(c.CikisDateTime.Value));
        }

        var sorted = gunler.OrderBy(d => d).ToList();
        var gunSayisi = sorted.Count;
        string aralik;
        if (gunSayisi == 0)
            aralik = "—";
        else if (gunSayisi == 1)
            aralik = sorted[0].ToString("dd.MM.yyyy", TrCulture.Culture);
        else
            aralik = $"{sorted[0]:dd.MM.yyyy} – {sorted[^1]:dd.MM.yyyy}";

        TimeSpan toplam = TimeSpan.Zero;
        foreach (var c in filtrelenmisKayitlar)
        {
            if (c.ToplamSure is { } t)
                toplam += t;
        }

        var sureMetni = MesaiSureFormatter.FormatToplamSure(toplam);
        var ozet =
            $"Bu aramaya göre: {gunSayisi} tekil gün · Tarih aralığı: {aralik} · Toplam mesai (süre yazılan kayıtlar): {sureMetni}.";

        return new PersonelAramaOzeti(q, gunSayisi, aralik, sureMetni, ozet);
    }
}
