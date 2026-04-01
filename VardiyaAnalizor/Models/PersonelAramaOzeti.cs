namespace VardiyaAnalizor.Models;

/// <summary>Personel aramasına göre tekil günler ve toplam mesai.</summary>
public sealed class PersonelAramaOzeti
{
    public static PersonelAramaOzeti Bos { get; } = new();

    private PersonelAramaOzeti()
    {
        AramaMetni = "";
        TekilGunSayisi = 0;
        TarihAraligiMetni = "";
        ToplamMesaiMetni = "";
        OzetMetni = "";
    }

    public PersonelAramaOzeti(string aramaMetni, int tekilGunSayisi, string tarihAraligiMetni, string toplamMesaiMetni, string ozetMetni)
    {
        AramaMetni = aramaMetni;
        TekilGunSayisi = tekilGunSayisi;
        TarihAraligiMetni = tarihAraligiMetni;
        ToplamMesaiMetni = toplamMesaiMetni;
        OzetMetni = ozetMetni;
    }

    public string AramaMetni { get; }
    public int TekilGunSayisi { get; }
    public string TarihAraligiMetni { get; }
    public string ToplamMesaiMetni { get; }
    /// <summary>Tek satırda gösterim (arama kutusu altı).</summary>
    public string OzetMetni { get; }

    public bool Goster => OzetMetni.Length > 0;
}
