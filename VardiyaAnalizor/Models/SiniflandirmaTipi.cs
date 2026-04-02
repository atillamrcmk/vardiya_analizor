namespace VardiyaAnalizor.Models;

public enum SiniflandirmaTipi
{
    Vardiya = 1,
    Gunduz = 2,
    AcikKayit = 3,
    Supheli = 4,
    /// <summary>Son günde gündüz girişi var, çıkış henüz yok (iş yerinde varsayımı).</summary>
    Calisiyor = 5,
    /// <summary>Aktif personel listesinde olup raporun son günü için giriş kaydı bulunmayan.</summary>
    GirisYapmayan = 6
}

