namespace VardiyaAnalizor.Services;

public sealed class ClassificationOptions
{
    /// <summary>Gece vardiyası minimum süre.</summary>
    public TimeSpan MinNightShiftDuration { get; init; } = TimeSpan.FromHours(5);

    /// <summary>Gece vardiyası maksimum süre.</summary>
    public TimeSpan MaxNightShiftDuration { get; init; } = TimeSpan.FromHours(16);

    /// <summary>Normal gündüz mesai alt sınırı (aynı gün).</summary>
    public TimeSpan MinDayWorkDuration { get; init; } = TimeSpan.FromHours(5);

    /// <summary>Aynı günde gündüz mesai üst sınırı (dahil). Bundan fazlası vardiya (gündüz uzun).</summary>
    public TimeSpan MaxGunduzSameDayDuration { get; init; } = TimeSpan.FromHours(10);

    public TimeSpan MaxLongDayShiftDuration { get; init; } = TimeSpan.FromHours(20);

    /// <summary>Şüpheli kabul edilen alt/üst sınırlar (aynı gün tek satır).</summary>
    public TimeSpan MinAcceptableDuration { get; init; } = TimeSpan.FromHours(2);
    public TimeSpan MaxAcceptableDuration { get; init; } = TimeSpan.FromHours(20);

    /// <summary>İki farklı günde giriş–çıkış (tek satır) için üst süre sınırı.</summary>
    public TimeSpan MaxCrossDayDuration { get; init; } = TimeSpan.FromHours(36);

    /// <summary>Gece vardiyası giriş penceresi: 18:00–23:59</summary>
    public TimeOnly NightEntryStart { get; init; } = new(18, 0);
    public TimeOnly NightEntryEnd { get; init; } = new(23, 59);

    /// <summary>Gece vardiyası (sistemde "giriş" gibi görünen) sabah çıkış penceresi: 05:00–11:00</summary>
    public TimeOnly MorningExitStart { get; init; } = new(5, 0);
    public TimeOnly MorningExitEnd { get; init; } = new(11, 0);
}

