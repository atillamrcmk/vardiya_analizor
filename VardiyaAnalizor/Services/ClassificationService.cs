using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;

namespace VardiyaAnalizor.Services;

public sealed class ClassificationService
{
    private readonly ClassificationOptions _options;

    public ClassificationService(ClassificationOptions? options = null)
    {
        _options = options ?? new ClassificationOptions();
    }

    public IReadOnlyList<ClassifiedRecord> ClassifyPerson(string personName, IReadOnlyList<ParsedRecord> records)
    {
        var result = new List<ClassifiedRecord>();

        // ParseNotu olanları her durumda "şüpheli" adayları olarak ayrıca işaretleyelim,
        // ama mümkünse yine de kayıt üretmeye çalışacağız.
        var recs = records.OrderBy(r => r.SourceDay).ThenBy(r => r.GirisDateTime ?? r.CikisDateTime ?? DateTime.MinValue).ToList();

        // 1) Aynı satırda aynı gün giriş+çıkış -> gündüz veya (gündüz başlayan) vardiya
        var used = new HashSet<ParsedRecord>();
        foreach (var r in recs)
        {
            if (r.GirisDateTime is not null && r.CikisDateTime is not null && r.GirisDateTime.Value.Date == r.CikisDateTime.Value.Date)
            {
                used.Add(r);
                var duration = r.CikisDateTime.Value - r.GirisDateTime.Value;
                var parseSuspicious = !string.IsNullOrWhiteSpace(r.ParseNotu);
                var durationSuspicious = duration < _options.MinAcceptableDuration || duration > _options.MaxAcceptableDuration;

                var tip = SiniflandirmaTipi.Supheli;
                var aciklama = "Aynı gün giriş/çıkış var.";

                if (!durationSuspicious && !parseSuspicious)
                {
                    if (duration >= _options.MinDayWorkDuration && duration <= _options.MaxDayWorkDuration)
                    {
                        tip = SiniflandirmaTipi.Gunduz;
                        aciklama = "Aynı gün giriş/çıkış (gündüz mesai).";
                    }
                    else if (duration >= _options.MinLongDayShiftDuration && duration <= _options.MaxLongDayShiftDuration)
                    {
                        tip = SiniflandirmaTipi.Vardiya;
                        aciklama = "Aynı gün başlayıp akşama uzayan çalışma (vardiya).";
                    }
                    else
                    {
                        tip = SiniflandirmaTipi.Supheli;
                        aciklama = $"Aynı gün giriş/çıkış var ama süre beklenen aralıkta değil: {duration:hh\\:mm}.";
                    }
                }
                else
                {
                    tip = SiniflandirmaTipi.Supheli;
                    aciklama = durationSuspicious
                        ? $"Aynı gün giriş/çıkış var ama süre şüpheli: {duration:hh\\:mm}."
                        : "Aynı gün giriş/çıkış var ama tarih/saat parse notu mevcut.";
                }
                result.Add(new ClassifiedRecord
                {
                    PersonelAdiSoyadi = personName,
                    GirisDateTime = r.GirisDateTime,
                    CikisDateTime = r.CikisDateTime,
                    GirisKapisi = r.GirisKapisi,
                    CikisKapisi = r.CikisKapisi,
                    ToplamSure = duration,
                    SiniflandirmaTipi = tip,
                    VardiyaTuru = tip == SiniflandirmaTipi.Vardiya ? VardiyaTuru.Gunduz : null,
                    Aciklama = aciklama,
                    SourceInfo = $"{r.SourceDay}",
                    SourceRecords = new[] { r }
                });
            }
        }

        // 2) Gece vardiyası (kritik kural): Gün1 akşam giriş + Gün2 sabah "giriş" (aslında çıkış)
        // Not: Parmak izi sistemi 00:00 sonrası yeni gün başlattığı için sabah kaydı "giriş" sütunlarında gelebilir.
        var gun1EveningEntries = recs
            .Where(r => r.SourceDay == SourceDay.Gun1 && r.GirisDateTime is not null && r.CikisDateTime is null)
            .Where(r => IsWithin(r.GirisDateTime!.Value.TimeOfDay, _options.NightEntryStart, _options.NightEntryEnd))
            .ToList();

        var gun2MorningEntriesAsExit = recs
            .Where(r => r.SourceDay == SourceDay.Gun2 && r.GirisDateTime is not null && r.CikisDateTime is null)
            .Where(r => IsWithin(r.GirisDateTime!.Value.TimeOfDay, _options.MorningExitStart, _options.MorningExitEnd))
            .ToList();

        var matchedGun2Morning = new HashSet<ParsedRecord>();
        foreach (var g1 in gun1EveningEntries)
        {
            var g1In = g1.GirisDateTime!.Value;

            ParsedRecord? best = null;
            TimeSpan bestDelta = TimeSpan.MaxValue;

            foreach (var g2 in gun2MorningEntriesAsExit)
            {
                if (matchedGun2Morning.Contains(g2))
                    continue;

                var g2AsOut = g2.GirisDateTime!.Value; // kritik: sabah "giriş" -> çıkış gibi yorumlanır
                var delta = g2AsOut - g1In;
                if (delta <= TimeSpan.Zero)
                    continue;

                if (delta < bestDelta)
                {
                    bestDelta = delta;
                    best = g2;
                }
            }

            if (best is null)
                continue;

            matchedGun2Morning.Add(best);
            used.Add(g1);
            used.Add(best);

            var parseNote = AppendNotes(g1.ParseNotu, best.ParseNotu);
            var suspiciousDuration = bestDelta < _options.MinNightShiftDuration || bestDelta > _options.MaxNightShiftDuration;
            var suspicious = suspiciousDuration || !string.IsNullOrWhiteSpace(parseNote) ||
                            bestDelta < _options.MinAcceptableDuration || bestDelta > _options.MaxAcceptableDuration;

            result.Add(new ClassifiedRecord
            {
                PersonelAdiSoyadi = personName,
                GirisDateTime = g1In,
                CikisDateTime = best.GirisDateTime, // sabah "giriş" zamanı çıkış olarak yazılır
                GirisKapisi = g1.GirisKapisi,
                CikisKapisi = best.CikisKapisi ?? best.GirisKapisi,
                ToplamSure = bestDelta,
                SiniflandirmaTipi = suspicious ? SiniflandirmaTipi.Supheli : SiniflandirmaTipi.Vardiya,
                VardiyaTuru = suspicious ? null : VardiyaTuru.Gece,
                Aciklama = suspicious
                    ? $"Gece vardiyası aday eşleşti (Gün2 sabah kaydı çıkış sayıldı) ama süre/parse şüpheli: {bestDelta:hh\\:mm}."
                    : "Gece vardiyası: Gün1 akşam giriş + Gün2 sabah kaydı (sistemde giriş görünse bile çıkış sayıldı).",
                SourceInfo = "Gun1 (Giriş) + Gun2 (Sabah kaydı=Çıkış)",
                SourceRecords = new[] { g1, best }
            });
        }

        // 3) Klasik vardiya: Gun1 giriş var çıkış yok + Gun2 çıkış var (giriş yok/boş) -> birleştir
        var gun1Candidates = recs.Where(r => r.SourceDay == SourceDay.Gun1 && r.GirisDateTime is not null && r.CikisDateTime is null).ToList();
        var gun2Candidates = recs.Where(r => r.SourceDay == SourceDay.Gun2 && r.CikisDateTime is not null && r.GirisDateTime is null).ToList();

        // Aynı kişi için birden fazla aday varsa "en mantıklı" eşleştirmeyi seçelim (en kısa pozitif fark).
        // Eşleşmeyenler şüpheliye düşer.
        var matchedGun2 = new HashSet<ParsedRecord>();

        foreach (var g1 in gun1Candidates)
        {
            if (g1.GirisDateTime is null)
                continue;

            ParsedRecord? best = null;
            TimeSpan bestDelta = TimeSpan.MaxValue;

            foreach (var g2 in gun2Candidates)
            {
                if (matchedGun2.Contains(g2))
                    continue;
                if (g2.CikisDateTime is null)
                    continue;

                var delta = g2.CikisDateTime.Value - g1.GirisDateTime.Value;
                if (delta <= TimeSpan.Zero)
                    continue;

                if (delta < bestDelta)
                {
                    bestDelta = delta;
                    best = g2;
                }
            }

            if (best is null)
                continue;

            matchedGun2.Add(best);
            used.Add(g1);
            used.Add(best);

            var suspiciousDuration = bestDelta < _options.MinAcceptableDuration || bestDelta > _options.MaxAcceptableDuration;
            var parseNote = AppendNotes(g1.ParseNotu, best.ParseNotu);

            result.Add(new ClassifiedRecord
            {
                PersonelAdiSoyadi = personName,
                GirisDateTime = g1.GirisDateTime,
                CikisDateTime = best.CikisDateTime,
                GirisKapisi = g1.GirisKapisi,
                CikisKapisi = best.CikisKapisi,
                ToplamSure = bestDelta,
                SiniflandirmaTipi = suspiciousDuration || !string.IsNullOrWhiteSpace(parseNote) ? SiniflandirmaTipi.Supheli : SiniflandirmaTipi.Vardiya,
                VardiyaTuru = (suspiciousDuration || !string.IsNullOrWhiteSpace(parseNote)) ? null : GuessVardiyaTuru(g1.GirisDateTime, best.CikisDateTime),
                Aciklama = suspiciousDuration
                    ? $"Gün1 giriş + Gün2 çıkış eşleşti ama süre şüpheli: {bestDelta:hh\\:mm}."
                    : "Gün1 giriş + Gün2 çıkış eşleştirildi (vardiya).",
                SourceInfo = $"Gun1 + Gun2",
                SourceRecords = new[] { g1, best }
            });
        }

        // 4) Kalanlar: eksik/şüpheli
        foreach (var r in recs)
        {
            if (used.Contains(r))
                continue;

            if (IsOpenRecordCandidate(r, out var openReason))
            {
                result.Add(new ClassifiedRecord
                {
                    PersonelAdiSoyadi = personName,
                    GirisDateTime = r.GirisDateTime,
                    CikisDateTime = null,
                    GirisKapisi = r.GirisKapisi,
                    CikisKapisi = null,
                    ToplamSure = null,
                    SiniflandirmaTipi = SiniflandirmaTipi.AcikKayit,
                    VardiyaTuru = GuessOpenRecordVardiyaTuru(r),
                    Aciklama = openReason,
                    SourceInfo = $"{r.SourceDay}",
                    SourceRecords = new[] { r }
                });
                continue;
            }

            var reason = BuildSuspiciousReason(r);
            result.Add(new ClassifiedRecord
            {
                PersonelAdiSoyadi = personName,
                GirisDateTime = r.GirisDateTime,
                CikisDateTime = r.CikisDateTime,
                GirisKapisi = r.GirisKapisi,
                CikisKapisi = r.CikisKapisi,
                ToplamSure = (r.GirisDateTime is not null && r.CikisDateTime is not null) ? r.CikisDateTime - r.GirisDateTime : null,
                SiniflandirmaTipi = SiniflandirmaTipi.Supheli,
                VardiyaTuru = null,
                Aciklama = reason,
                SourceInfo = $"{r.SourceDay}",
                SourceRecords = new[] { r }
            });
        }

        return result
            .OrderByDescending(r => r.SiniflandirmaTipi == SiniflandirmaTipi.Vardiya)
            .ThenByDescending(r => r.SiniflandirmaTipi == SiniflandirmaTipi.Gunduz)
            .ThenByDescending(r => r.SiniflandirmaTipi == SiniflandirmaTipi.AcikKayit)
            .ThenBy(r => r.GirisDateTime ?? r.CikisDateTime ?? DateTime.MinValue)
            .ToList();
    }

    private static bool IsWithin(TimeSpan value, TimeOnly start, TimeOnly end)
    {
        // TimeSpan -> TimeOnly (gün taşması yok varsayımı)
        var t = TimeOnly.FromTimeSpan(value);
        return t >= start && t <= end;
    }

    private VardiyaTuru? GuessVardiyaTuru(DateTime? giris, DateTime? cikis)
    {
        if (giris is null || cikis is null)
            return null;

        var inTime = TimeOnly.FromDateTime(giris.Value);
        var outTime = TimeOnly.FromDateTime(cikis.Value);

        // Eğer giriş akşam penceresinde ve çıkış sabah penceresinde ise gece vardiyası diyelim.
        if (inTime >= _options.NightEntryStart && inTime <= _options.NightEntryEnd &&
            outTime >= _options.MorningExitStart && outTime <= _options.MorningExitEnd &&
            cikis.Value.Date > giris.Value.Date)
        {
            return VardiyaTuru.Gece;
        }

        return VardiyaTuru.Gunduz;
    }

    private bool IsOpenRecordCandidate(ParsedRecord r, out string reason)
    {
        reason = string.Empty;

        if (r.GirisDateTime is null || r.CikisDateTime is not null)
            return false;

        // Parse notu varsa daha temkinli davranalım: açık yerine şüpheliye gitsin.
        if (!string.IsNullOrWhiteSpace(r.ParseNotu))
            return false;

        var t = TimeOnly.FromDateTime(r.GirisDateTime.Value);

        // Sabah rutini için: “bugün+önceki gün” analizi yapılır.
        // Bu durumda özellikle bugün akşam başlayan vardiyalar (18:00+) doğal olarak çıkışsızdır.
        if (t >= _options.NightEntryStart && t <= _options.NightEntryEnd)
        {
            reason = "Açık kayıt: Akşam başlayan vardiya giriş kaydı var, çıkış henüz oluşmamış olabilir (yarın sabah dosyasında kapanır).";
            return true;
        }

        // İsteğe bağlı: sabah başlayan ama çıkışsız görünen kayıtlar da “açık” olabilir.
        // Şimdilik yalnızca akşam penceresini açık olarak kabul ediyoruz.
        return false;
    }

    private VardiyaTuru? GuessOpenRecordVardiyaTuru(ParsedRecord r)
    {
        if (r.GirisDateTime is null) return null;
        var t = TimeOnly.FromDateTime(r.GirisDateTime.Value);
        if (t >= _options.NightEntryStart && t <= _options.NightEntryEnd)
            return VardiyaTuru.Gece;
        return null;
    }

    private static string BuildSuspiciousReason(ParsedRecord r)
    {
        var reasons = new List<string>();
        if (!string.IsNullOrWhiteSpace(r.ParseNotu))
            reasons.Add(r.ParseNotu!);

        var hasIn = r.GirisDateTime is not null;
        var hasOut = r.CikisDateTime is not null;

        if (hasIn && !hasOut) reasons.Add("Sadece giriş var, eşleşen çıkış yok.");
        if (!hasIn && hasOut) reasons.Add("Sadece çıkış var, eşleşen giriş yok.");
        if (!hasIn && !hasOut) reasons.Add("Giriş/çıkış tarih-saat boş veya okunamadı.");

        if (hasIn && hasOut)
        {
            var d = r.CikisDateTime!.Value - r.GirisDateTime!.Value;
            if (d <= TimeSpan.Zero) reasons.Add("Çıkış, girişten önce görünüyor.");
        }

        return reasons.Count == 0 ? "Şüpheli kayıt." : string.Join(" | ", reasons);
    }

    private static string? AppendNotes(string? a, string? b)
        => string.IsNullOrWhiteSpace(a) ? b : (string.IsNullOrWhiteSpace(b) ? a : $"{a} | {b}");
}

