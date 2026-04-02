using System.IO;
using ClosedXML.Excel;
using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.Services;

public sealed class ExcelImportService
{
    private static readonly string[] ExpectedHeaders =
    [
        "Personel Adı Soyadı",
        "Giriş Tarihi",
        "Giriş Saati",
        "Giriş Kapısı",
        "Çıkış Tarihi",
        "Çıkış Saati",
        "Çıkış Kapısı",
        "İçeride Kalma Süresi"
    ];

    public (IReadOnlyList<RawExcelRecord> Raw, IReadOnlyList<ParsedRecord> Parsed, IReadOnlyList<string> Logs)
        Import(string filePath)
    {
        var logs = new List<string>();
        var raw = new List<RawExcelRecord>();
        var parsed = new List<ParsedRecord>();

        try
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Excel dosyası bulunamadı.", filePath);

            // Excel dosyası başka süreçte (ör. Microsoft Excel) açıkken de okunabilsin diye paylaşımlı açılış
            using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
            using var wb = new XLWorkbook(stream);
            var ws = wb.Worksheets.FirstOrDefault();
            if (ws is null)
                throw new InvalidOperationException("Excel dosyasında çalışma sayfası bulunamadı.");

            var used = ws.RangeUsed();
            if (used is null)
                throw new InvalidOperationException("Excel sayfasında veri bulunamadı.");

            // RangeUsed().FirstRow() -> IXLRangeRow; Excel başlığı için worksheet row kullanalım.
            var headerRowNumber = used.FirstRow().RowNumber();
            var headerRow = ws.Row(headerRowNumber);
            ValidateHeaders(headerRow, logs);

            var firstDataRowNumber = headerRow.RowNumber() + 1;
            var lastRowNumber = used.LastRow().RowNumber();

            for (var r = firstDataRowNumber; r <= lastRowNumber; r++)
            {
                var row = ws.Row(r);

                var name = TextNormalize.NormalizePersonName(GetCellText(row, 1));
                if (string.IsNullOrWhiteSpace(name))
                    continue;

                var rawRecord = new RawExcelRecord
                {
                    PersonelAdiSoyadi = name,
                    GirisTarihiText = TextNormalize.NullIfWhiteSpace(GetCellText(row, 2)),
                    GirisSaatiText = TextNormalize.NullIfWhiteSpace(GetCellText(row, 3)),
                    GirisKapisi = TextNormalize.NullIfWhiteSpace(GetCellText(row, 4)),
                    CikisTarihiText = TextNormalize.NullIfWhiteSpace(GetCellText(row, 5)),
                    CikisSaatiText = TextNormalize.NullIfWhiteSpace(GetCellText(row, 6)),
                    CikisKapisi = TextNormalize.NullIfWhiteSpace(GetCellText(row, 7)),
                    IcerideKalmaSuresiText = TextNormalize.NullIfWhiteSpace(GetCellText(row, 8))
                };
                raw.Add(rawRecord);

                parsed.Add(Parse(rawRecord));
            }

            logs.Add($"{raw.Count} satır okundu.");
        }
        catch (Exception ex)
        {
            logs.Add($"Hata: Excel okuma başarısız. {ex.Message}");
            throw;
        }

        return (raw, parsed, logs);
    }

    private static void ValidateHeaders(IXLRow headerRow, List<string> logs)
    {
        for (var i = 0; i < ExpectedHeaders.Length; i++)
        {
            var col = i + 1;
            var actual = headerRow.Cell(col).GetString().Trim();
            var expected = ExpectedHeaders[i];

            if (HeadersMatch(actual, expected))
                continue;

            logs.Add($"Uyarı: Başlık {col}. sütunda beklenen '{expected}', gelen '{actual}'.");
        }
    }

    private static bool HeadersMatch(string actual, string expected)
    {
        if (string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
            return true;

        // Bazı raporlarda "İçeride" yerine "İçerde" yazılıyor (aynı sütun anlamı)
        if (string.Equals(expected, "İçeride Kalma Süresi", StringComparison.Ordinal) &&
            string.Equals(actual, "İçerde Kalma Süresi", StringComparison.OrdinalIgnoreCase))
            return true;

        return false;
    }

    private static string GetCellText(IXLRow row, int col)
    {
        var cell = row.Cell(col);

        // ClosedXML hücre tipleri: tarih/saat numeric olabilir, metin olabilir
        // GetString() çoğu durumda yeterli; ama numeric tarih/saatte boş dönebiliyor.
        var s = cell.GetString();
        if (!string.IsNullOrWhiteSpace(s))
            return s;

        if (cell.DataType == XLDataType.DateTime)
            return cell.GetDateTime().ToString("dd.MM.yyyy HH:mm", TrCulture.Culture);

        if (cell.DataType == XLDataType.Number)
        {
            // Excel time/day fraction vs. date serial number -> stringe çevirip parser'a bırakıyoruz
            return cell.Value.ToString() ?? string.Empty;
        }

        return string.Empty;
    }

    private static ParsedRecord Parse(RawExcelRecord raw)
    {
        string? note = null;

        DateOnly? girisDate = null;
        if (DateTimeParseHelper.TryParseDate(raw.GirisTarihiText, out var gd))
            girisDate = gd;
        else if (!string.IsNullOrWhiteSpace(raw.GirisTarihiText))
            note = Append(note, $"Giriş tarihi parse edilemedi: '{raw.GirisTarihiText}'");

        TimeOnly? girisTime = null;
        if (DateTimeParseHelper.TryParseTime(raw.GirisSaatiText, out var gt))
            girisTime = gt;
        else if (!string.IsNullOrWhiteSpace(raw.GirisSaatiText))
            note = Append(note, $"Giriş saati parse edilemedi: '{raw.GirisSaatiText}'");

        DateOnly? cikisDate = null;
        if (DateTimeParseHelper.TryParseDate(raw.CikisTarihiText, out var cd))
            cikisDate = cd;
        else if (!string.IsNullOrWhiteSpace(raw.CikisTarihiText))
            note = Append(note, $"Çıkış tarihi parse edilemedi: '{raw.CikisTarihiText}'");

        TimeOnly? cikisTime = null;
        if (DateTimeParseHelper.TryParseTime(raw.CikisSaatiText, out var ct))
            cikisTime = ct;
        else if (!string.IsNullOrWhiteSpace(raw.CikisSaatiText))
            note = Append(note, $"Çıkış saati parse edilemedi: '{raw.CikisSaatiText}'");

        var girisDt = DateTimeParseHelper.Combine(girisDate, girisTime);
        var cikisDt = DateTimeParseHelper.Combine(cikisDate, cikisTime);

        return new ParsedRecord
        {
            PersonelAdiSoyadi = raw.PersonelAdiSoyadi,
            GirisDateTime = girisDt,
            CikisDateTime = cikisDt,
            GirisKapisi = raw.GirisKapisi,
            CikisKapisi = raw.CikisKapisi,
            IcerideKalmaSuresiText = raw.IcerideKalmaSuresiText,
            DayIndex = 0,
            ParseNotu = note,
            SourceRaw = raw
        };
    }

    private static string Append(string? note, string add)
        => string.IsNullOrWhiteSpace(note) ? add : $"{note} | {add}";
}

