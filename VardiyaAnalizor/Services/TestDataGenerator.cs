using System.IO;
using ClosedXML.Excel;
using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.Services;

public sealed class TestDataGenerator
{
    public void CreateSampleExcels(string outputFolder)
    {
        Directory.CreateDirectory(outputFolder);

        var gun1 = Path.Combine(outputFolder, "Gun1_Ornek.xlsx");
        var gun2 = Path.Combine(outputFolder, "Gun2_Ornek.xlsx");

        WriteDay(gun1, SourceDay.Gun1, new[]
        {
            // 1) Ahmet Yılmaz - vardiya adayı (giriş var, çıkış yok)
            new object?[] { "Ahmet Yılmaz", "30.03.2026", "20:00", "A Kapısı", "", "", "", "" },

            // 2) Mehmet Demir - gündüz
            new object?[] { "Mehmet Demir", "30.03.2026", "08:05", "Ana Kapı", "30.03.2026", "17:00", "Ana Kapı", "08:55" },

            // 3) Ali Can - vardiya adayı (giriş var, çıkış yok)
            new object?[] { "Ali Can", "30.03.2026", "19:50", "A Kapısı", "", "", "", "" },

            // 4) Eksik kayıt: sadece giriş
            new object?[] { "Eksik Personel", "30.03.2026", "09:10", "B Kapısı", "", "", "", "" },

            // 5) Bugün+yarın rutininde açık kayıt örneği (akşam başlar, çıkış yarın sabah)
            new object?[] { "Acik Vardiya", "30.03.2026", "20:00", "C Kapısı", "", "", "", "" },
        });

        WriteDay(gun2, SourceDay.Gun2, new[]
        {
            // 1) Ahmet Yılmaz - sabah kaydı sistemde "giriş" gibi görünür ama aslında çıkıştır
            new object?[] { "Ahmet Yılmaz", "31.03.2026", "08:00", "A Kapısı", "", "", "", "" },

            // 2) Mehmet Demir - gündüz ikinci gün
            new object?[] { "Mehmet Demir", "31.03.2026", "08:03", "Ana Kapı", "31.03.2026", "17:02", "Ana Kapı", "08:59" },

            // 3) Ali Can - sabah kaydı sistemde "giriş" gibi görünür ama aslında çıkıştır
            new object?[] { "Ali Can", "31.03.2026", "08:10", "A Kapısı", "", "", "", "" },

            // 4) Eksik kayıt: sadece (sistemde) giriş
            new object?[] { "Sadece Çıkış", "31.03.2026", "18:00", "B Kapısı", "", "", "", "" },

            // 5) Açık vardiya için bugün sabah dosyasında henüz kapanış yok (bu kişi yarın sabah kapanacak)
            // Bu satır burada yok; açık kayıt testini "dün akşam giriş var, bugün dosyasında kapanış yok" şeklinde görmek için eklenmedi.
        });
    }

    private static void WriteDay(string path, SourceDay day, IReadOnlyList<object?[]> rows)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(day.ToString());

        var headers = new[]
        {
            "Personel Adı Soyadı",
            "Giriş Tarihi",
            "Giriş Saati",
            "Giriş Kapısı",
            "Çıkış Tarihi",
            "Çıkış Saati",
            "Çıkış Kapısı",
            "İçeride Kalma Süresi"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        var r = 2;
        foreach (var row in rows)
        {
            for (var c = 0; c < headers.Length; c++)
            {
                ws.Cell(r, c + 1).Value = (row[c]?.ToString() ?? string.Empty).Trim();
            }
            r++;
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(1);
        ws.Range(1, 1, Math.Max(1, r - 1), headers.Length).SetAutoFilter();

        wb.SaveAs(path);
    }
}

