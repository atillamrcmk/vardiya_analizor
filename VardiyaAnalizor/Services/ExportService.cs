using ClosedXML.Excel;
using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.Services;

public sealed class ExportService
{
    private const string KurumAdi = "Aziziye 2 Nolu Y Tipi Kapalı Ceza İnfaz Kurumu";

    /// <param name="personelFiltreNotu">Doluysa Excel özet satırına yazılır; satırlar zaten filtrelenmiş listelerden gelmelidir.</param>
    public void ExportToExcel(
        string filePath,
        IReadOnlyList<ClassifiedRecord> tumKayitlar,
        IReadOnlyList<ClassifiedRecord> vardiyalilar,
        IReadOnlyList<ClassifiedRecord> geceVardiyasi,
        IReadOnlyList<ClassifiedRecord> gunduzVardiyasi,
        IReadOnlyList<ClassifiedRecord> acikKayitlar,
        IReadOnlyList<ClassifiedRecord> gunduz,
        IReadOnlyList<ClassifiedRecord> supheli,
        IReadOnlyList<ClassifiedRecord> calisiyor,
        IReadOnlyList<ClassifiedRecord> girisYapmayan,
        string? personelFiltreNotu = null)
    {
        using var wb = new XLWorkbook();

        var vardiyaPersonelSayisi = CountDistinctPersons(vardiyalilar);
        var gunduzPersonelSayisi = CountDistinctPersons(gunduz);

        WriteSheet(wb, "TumKayitlar", tumKayitlar, vardiyaPersonelSayisi, gunduzPersonelSayisi, personelFiltreNotu);
        WriteSheet(wb, "Vardiyalilar", vardiyalilar, vardiyaPersonelSayisi, gunduzPersonelSayisi, personelFiltreNotu);
        WriteSheet(wb, "GeceVardiyasi", geceVardiyasi, vardiyaPersonelSayisi, gunduzPersonelSayisi, personelFiltreNotu);
        WriteSheet(wb, "GunduzVardiyasi", gunduzVardiyasi, vardiyaPersonelSayisi, gunduzPersonelSayisi, personelFiltreNotu);
        WriteSheet(wb, "AcikKayitlar", acikKayitlar, vardiyaPersonelSayisi, gunduzPersonelSayisi, personelFiltreNotu);
        WriteSheet(wb, "Gunduz", gunduz, vardiyaPersonelSayisi, gunduzPersonelSayisi, personelFiltreNotu);
        WriteSheet(wb, "Calisiyor", calisiyor, vardiyaPersonelSayisi, gunduzPersonelSayisi, personelFiltreNotu);
        WriteSheet(wb, "GirisYapmayan", girisYapmayan, vardiyaPersonelSayisi, gunduzPersonelSayisi, personelFiltreNotu);
        WriteSheet(wb, "Supheli", supheli, vardiyaPersonelSayisi, gunduzPersonelSayisi, personelFiltreNotu);

        wb.SaveAs(filePath);
    }

    private static void WriteSheet(
        XLWorkbook wb,
        string sheetName,
        IReadOnlyList<ClassifiedRecord> data,
        int vardiyaPersonelSayisi,
        int gunduzPersonelSayisi,
        string? personelFiltreNotu)
    {
        var ws = wb.Worksheets.Add(sheetName);

        // Kurumsal ibare + üretim zamanı
        ws.Cell(1, 1).Value = KurumAdi;
        ws.Cell(2, 1).Value = $"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}";
        var ozet = $"Özet (bu rapor için): Vardiya Personeli: {vardiyaPersonelSayisi} | Gündüz Personeli: {gunduzPersonelSayisi}";
        if (!string.IsNullOrWhiteSpace(personelFiltreNotu))
            ozet += $" | Personel filtresi aktif: «{personelFiltreNotu}» (yalnızca eşleşen satırlar)";
        ws.Cell(3, 1).Value = ozet;
        ws.Range(1, 1, 1, 10).Merge();
        ws.Range(2, 1, 2, 10).Merge();
        ws.Range(3, 1, 3, 10).Merge();
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Cell(2, 1).Style.Font.FontSize = 11;
        ws.Cell(2, 1).Style.Font.FontColor = XLColor.DimGray;
        ws.Cell(3, 1).Style.Font.FontSize = 11;
        ws.Cell(3, 1).Style.Font.FontColor = XLColor.DimGray;

        var headers = new[]
        {
            "Personel Adı Soyadı",
            "Giriş",
            "Çıkış",
            "Giriş Kapısı",
            "Çıkış Kapısı",
            "Toplam Süre",
            "Sınıflandırma",
            "Vardiya Türü",
            "Açıklama",
            "Kaynak"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            ws.Cell(5, i + 1).Value = headers[i];
            ws.Cell(5, i + 1).Style.Font.Bold = true;
            ws.Cell(5, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        var tr = StringComparer.Create(TrCulture.Culture, ignoreCase: true);
        var ordered = data
            .OrderBy(x => x.PersonelAdiSoyadi, tr)
            .ThenBy(x => x.GirisDateTime ?? x.CikisDateTime ?? DateTime.MinValue)
            .ToList();

        var row = 6;
        foreach (var r in ordered)
        {
            ws.Cell(row, 1).Value = r.PersonelAdiSoyadi;
            ws.Cell(row, 2).Value = r.GirisDateTime?.ToString("dd.MM.yyyy HH:mm", TrCulture.Culture) ?? "";
            ws.Cell(row, 3).Value = r.CikisDateTime?.ToString("dd.MM.yyyy HH:mm", TrCulture.Culture) ?? "";
            ws.Cell(row, 4).Value = r.GirisKapisi ?? "";
            ws.Cell(row, 5).Value = r.CikisKapisi ?? "";
            ws.Cell(row, 6).Value = r.ToplamSure is null ? "" : $"{(int)r.ToplamSure.Value.TotalHours:00}:{r.ToplamSure.Value.Minutes:00}";
            ws.Cell(row, 7).Value = r.SiniflandirmaTipi.ToString();
            ws.Cell(row, 8).Value = r.VardiyaTuru?.ToString() ?? "";
            ws.Cell(row, 9).Value = r.Aciklama ?? "";
            ws.Cell(row, 10).Value = r.SourceInfo ?? "";
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(5);
        ws.Range(5, 1, Math.Max(5, row - 1), headers.Length).SetAutoFilter();
    }

    private static int CountDistinctPersons(IReadOnlyList<ClassifiedRecord> list)
    {
        var tr = StringComparer.Create(TrCulture.Culture, ignoreCase: true);
        return list
            .Select(x => x.PersonelAdiSoyadi?.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(tr)
            .Count();
    }
}

