using VardiyaAnalizor.Helpers;

namespace VardiyaAnalizor.Models;

/// <summary>Dosyadaki tekil günler, toplam mesai ve personel özeti.</summary>
public sealed class DosyaCalismaOzeti
{
    public static DosyaCalismaOzeti Bos { get; } = new();

    private DosyaCalismaOzeti()
    {
        TekilGunSayisi = 0;
        ToplamMesai = TimeSpan.Zero;
        BenzersizPersonelSayisi = 0;
        TarihAraligiMetni = "—";
        ToplamMesaiMetni = "—";
    }

    public DosyaCalismaOzeti(int tekilGunSayisi, TimeSpan toplamMesai, int benzersizPersonelSayisi, string tarihAraligiMetni)
    {
        TekilGunSayisi = tekilGunSayisi;
        ToplamMesai = toplamMesai;
        BenzersizPersonelSayisi = benzersizPersonelSayisi;
        TarihAraligiMetni = tarihAraligiMetni;
        ToplamMesaiMetni = MesaiSureFormatter.FormatToplamSure(toplamMesai);
    }

    public int TekilGunSayisi { get; }
    public TimeSpan ToplamMesai { get; }
    public int BenzersizPersonelSayisi { get; }
    public string TarihAraligiMetni { get; }
    public string ToplamMesaiMetni { get; }
}
