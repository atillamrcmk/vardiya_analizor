using System.IO;
using ClosedXML.Excel;

namespace VardiyaAnalizor.Services;

public sealed class TestDataGenerator
{
    /// <summary>İki günlük örnek veriyi tek xlsx içinde üretir (çok günlük tek dosya senaryosu).</summary>
    public void CreateSampleExcels(string outputFolder)
    {
        Directory.CreateDirectory(outputFolder);

        var combined = Path.Combine(outputFolder, "Ornek_CokGunlu.xlsx");

        var rows = new[]
        {
            // Ahmet Yılmaz - gece vardiyası (30 akşam + 31 sabah giriş=çıkış)
            new object?[] { "Ahmet Yılmaz", "30.03.2026", "20:00", "A Kapısı", "", "", "", "" },
            new object?[] { "Ahmet Yılmaz", "31.03.2026", "08:00", "A Kapısı", "", "", "", "" },

            new object?[] { "Mehmet Demir", "30.03.2026", "08:05", "Ana Kapı", "30.03.2026", "17:00", "Ana Kapı", "08:55" },
            new object?[] { "Mehmet Demir", "31.03.2026", "08:03", "Ana Kapı", "31.03.2026", "17:02", "Ana Kapı", "08:59" },

            new object?[] { "Ali Can", "30.03.2026", "19:50", "A Kapısı", "", "", "", "" },
            new object?[] { "Ali Can", "31.03.2026", "08:10", "A Kapısı", "", "", "", "" },

            new object?[] { "Eksik Personel", "30.03.2026", "09:10", "B Kapısı", "", "", "", "" },
            new object?[] { "Acik Vardiya", "30.03.2026", "20:00", "C Kapısı", "", "", "", "" },
            new object?[] { "Sadece Çıkış", "31.03.2026", "18:00", "B Kapısı", "", "", "", "" },
        };

        WriteWorksheet(combined, rows);
    }

    private static void WriteWorksheet(string path, IReadOnlyList<object?[]> rows)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Rapor");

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
