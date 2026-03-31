namespace VardiyaAnalizor.Services;

public sealed class ClassificationOptions
{
    /// <summary>Gece vardiyası minimum süre.</summary>
    public TimeSpan MinNightShiftDuration { get; init; } = TimeSpan.FromHours(8);

    /// <summary>Gece vardiyası maksimum süre.</summary>
    public TimeSpan MaxNightShiftDuration { get; init; } = TimeSpan.FromHours(16);

    /// <summary>Gündüz mesai beklenen süre aralığı.</summary>
    public TimeSpan MinDayWorkDuration { get; init; } = TimeSpan.FromHours(7);
    public TimeSpan MaxDayWorkDuration { get; init; } = TimeSpan.FromHours(10);

    /// <summary>Gündüz başlayıp akşama uzayan vardiya aralığı.</summary>
    public TimeSpan MinLongDayShiftDuration { get; init; } = TimeSpan.FromHours(11);
    public TimeSpan MaxLongDayShiftDuration { get; init; } = TimeSpan.FromHours(13);

    /// <summary>Şüpheli kabul edilen alt/üst sınırlar.</summary>
    public TimeSpan MinAcceptableDuration { get; init; } = TimeSpan.FromHours(3);
    public TimeSpan MaxAcceptableDuration { get; init; } = TimeSpan.FromHours(18);

    /// <summary>Gece vardiyası giriş penceresi: 18:00–23:59</summary>
    public TimeOnly NightEntryStart { get; init; } = new(18, 0);
    public TimeOnly NightEntryEnd { get; init; } = new(23, 59);

    /// <summary>Gece vardiyası (sistemde "giriş" gibi görünen) sabah çıkış penceresi: 05:00–10:00</summary>
    public TimeOnly MorningExitStart { get; init; } = new(5, 0);
    public TimeOnly MorningExitEnd { get; init; } = new(10, 0);
}

