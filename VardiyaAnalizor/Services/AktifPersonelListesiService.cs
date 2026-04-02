using System.IO;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using VardiyaAnalizor.Helpers;

namespace VardiyaAnalizor.Services;

/// <summary>
/// Aktif personel listesi Excel'i (ör. SIRA NO + İSİM-SOYİSİM) okur.
/// </summary>
public sealed class AktifPersonelListesiService
{
    private static readonly Regex SiraOnly = new(@"^\d+\.?\s*$", RegexOptions.CultureInvariant);

    public (IReadOnlyList<string> Names, IReadOnlyList<string> Logs) Import(string filePath)
    {
        var logs = new List<string>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Aktif personel Excel dosyası bulunamadı.", filePath);

        using var stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite | FileShare.Delete);
        using var wb = new XLWorkbook(stream);
        var ws = wb.Worksheets.FirstOrDefault()
            ?? throw new InvalidOperationException("Aktif personel dosyasında çalışma sayfası yok.");

        var used = ws.RangeUsed();
        if (used is null)
            throw new InvalidOperationException("Aktif personel sayfasında veri yok.");

        var headerRowNum = used.FirstRow().RowNumber();
        var nameCol = DetectNameColumn(ws, headerRowNum);
        logs.Add($"Aktif personel: isim sütunu {nameCol} (satır {headerRowNum} başlık).");

        var firstDataRow = headerRowNum + 1;
        var lastRow = used.LastRow().RowNumber();

        for (var r = firstDataRow; r <= lastRow; r++)
        {
            var row = ws.Row(r);
            var raw = GetCellText(row, nameCol);
            var name = TextNormalize.NormalizePersonName(raw);
            if (string.IsNullOrWhiteSpace(name))
                continue;
            if (IsHeaderLike(name))
                continue;
            if (SiraOnly.IsMatch(name.Trim()))
                continue;

            names.Add(name);
        }

        var list = names.OrderBy(x => x, StringComparer.Create(TrCulture.Culture, ignoreCase: true)).ToList();
        logs.Add($"Aktif personel: {list.Count} tekil ad okundu.");

        return (list, logs);
    }

    private static bool IsHeaderLike(string name)
    {
        var n = name.Trim();
        if (n.Contains("İSİM", StringComparison.OrdinalIgnoreCase) && n.Contains("SOY", StringComparison.OrdinalIgnoreCase))
            return true;
        if (string.Equals(n, "SIRA NO", StringComparison.OrdinalIgnoreCase))
            return true;
        return false;
    }

    private static int DetectNameColumn(IXLWorksheet ws, int headerRowNum)
    {
        var row = ws.Row(headerRowNum);
        var lastCol = row.LastCellUsed()?.Address.ColumnNumber ?? 8;
        var max = Math.Min(lastCol, 20);

        for (var c = 1; c <= max; c++)
        {
            var h = row.Cell(c).GetString().Trim();
            if (h.Length == 0)
                continue;
            if (h.Contains("İSİM", StringComparison.OrdinalIgnoreCase))
                return c;
            if (h.Contains("SOY", StringComparison.OrdinalIgnoreCase) && h.Contains("AD", StringComparison.OrdinalIgnoreCase))
                return c;
            if (string.Equals(h, "Personel Adı Soyadı", StringComparison.OrdinalIgnoreCase))
                return c;
        }

        var c1 = row.Cell(1).GetString().Trim();
        var c2 = row.Cell(2).GetString().Trim();
        if (c1.Contains("SIRA", StringComparison.OrdinalIgnoreCase) && c2.Length > 0)
            return 2;

        return 1;
    }

    private static string GetCellText(IXLRow row, int col)
    {
        var cell = row.Cell(col);
        var s = cell.GetString();
        if (!string.IsNullOrWhiteSpace(s))
            return s;

        if (cell.DataType == XLDataType.DateTime)
            return cell.GetDateTime().ToString("dd.MM.yyyy HH:mm", TrCulture.Culture);

        if (cell.DataType == XLDataType.Number)
            return cell.Value.ToString() ?? string.Empty;

        return string.Empty;
    }
}
