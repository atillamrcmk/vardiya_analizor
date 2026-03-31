using System.Collections.ObjectModel;
using Microsoft.Win32;
using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;
using VardiyaAnalizor.Services;

namespace VardiyaAnalizor.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly ExcelImportService _excelImportService = new();
    private readonly RecordMergeService _recordMergeService = new();
    private readonly ClassificationService _classificationService = new();
    private readonly ExportService _exportService = new();
    private readonly LoggingService _loggingService = new();

    private string? _gun1FilePath;
    public string? Gun1FilePath
    {
        get => _gun1FilePath;
        set
        {
            if (SetProperty(ref _gun1FilePath, value))
                RefreshCommands();
        }
    }

    private string? _gun2FilePath;
    public string? Gun2FilePath
    {
        get => _gun2FilePath;
        set
        {
            if (SetProperty(ref _gun2FilePath, value))
                RefreshCommands();
        }
    }

    public ObservableCollection<string> LogLines => _loggingService.Lines;

    public ObservableCollection<ParsedRecord> TumHamKayitlar { get; } = new();
    public ObservableCollection<ClassifiedRecord> TumKayitlar { get; } = new();
    public ObservableCollection<ClassifiedRecord> Vardiyalilar { get; } = new();
    public ObservableCollection<ClassifiedRecord> GeceVardiyasi { get; } = new();
    public ObservableCollection<ClassifiedRecord> GunduzVardiyasi { get; } = new();
    public ObservableCollection<ClassifiedRecord> AcikKayitlar { get; } = new();
    public ObservableCollection<ClassifiedRecord> Gunduz { get; } = new();
    public ObservableCollection<ClassifiedRecord> Supheli { get; } = new();

    public RelayCommand DetayAcCommand { get; }

    private int _toplamKayitSayisi;
    public int ToplamKayitSayisi
    {
        get => _toplamKayitSayisi;
        set => SetProperty(ref _toplamKayitSayisi, value);
    }

    private int _vardiyaSayisi;
    public int VardiyaSayisi
    {
        get => _vardiyaSayisi;
        set => SetProperty(ref _vardiyaSayisi, value);
    }

    private int _gunduzSayisi;
    public int GunduzSayisi
    {
        get => _gunduzSayisi;
        set => SetProperty(ref _gunduzSayisi, value);
    }

    private int _supheliSayisi;
    private int _geceVardiyaSayisi;
    public int GeceVardiyaSayisi
    {
        get => _geceVardiyaSayisi;
        set => SetProperty(ref _geceVardiyaSayisi, value);
    }

    private int _gunduzVardiyaSayisi;
    public int GunduzVardiyaSayisi
    {
        get => _gunduzVardiyaSayisi;
        set => SetProperty(ref _gunduzVardiyaSayisi, value);
    }

    private int _acikKayitSayisi;
    public int AcikKayitSayisi
    {
        get => _acikKayitSayisi;
        set => SetProperty(ref _acikKayitSayisi, value);
    }
    public int SupheliSayisi
    {
        get => _supheliSayisi;
        set => SetProperty(ref _supheliSayisi, value);
    }

    public RelayCommand Gun1SecCommand { get; }
    public RelayCommand Gun2SecCommand { get; }
    public AsyncRelayCommand AnalizEtCommand { get; }
    public RelayCommand TemizleCommand { get; }
    public RelayCommand ExcelAktarCommand { get; }

    public MainViewModel()
    {
        _loggingService.Info("Örnek kullanım: 1. gün ve 2. gün Excel dosyalarını seçin, ardından 'Analiz Et' butonuna basın.");

        Gun1SecCommand = new RelayCommand(SelectGun1);
        Gun2SecCommand = new RelayCommand(SelectGun2);
        AnalizEtCommand = new AsyncRelayCommand(AnalyzeAsync, CanAnalyze);
        TemizleCommand = new RelayCommand(ClearAll);
        ExcelAktarCommand = new RelayCommand(Export, CanExport);
        DetayAcCommand = new RelayCommand(OpenDetail);
    }

    private void SelectGun1()
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            Title = "1. Gün Excel Dosyasını Seç"
        };
        if (dlg.ShowDialog() == true)
        {
            Gun1FilePath = dlg.FileName;
            _loggingService.Info($"1. gün dosyası seçildi: {Gun1FilePath}");
        }
    }

    private void SelectGun2()
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            Title = "2. Gün Excel Dosyasını Seç"
        };
        if (dlg.ShowDialog() == true)
        {
            Gun2FilePath = dlg.FileName;
            _loggingService.Info($"2. gün dosyası seçildi: {Gun2FilePath}");
        }
    }

    private bool CanAnalyze()
        => !string.IsNullOrWhiteSpace(Gun1FilePath) && !string.IsNullOrWhiteSpace(Gun2FilePath);

    private bool CanExport()
        => TumKayitlar.Count > 0;

    private async Task AnalyzeAsync()
    {
        try
        {
            _loggingService.Info("Analiz başlatıldı.");
            await Task.Yield();

            ClearResultsOnly();

            if (string.IsNullOrWhiteSpace(Gun1FilePath) || string.IsNullOrWhiteSpace(Gun2FilePath))
                return;

            var imp1 = _excelImportService.Import(Gun1FilePath, SourceDay.Gun1);
            foreach (var l in imp1.Logs) _loggingService.Info(l);

            var imp2 = _excelImportService.Import(Gun2FilePath, SourceDay.Gun2);
            foreach (var l in imp2.Logs) _loggingService.Info(l);

            var allParsed = imp1.Parsed.Concat(imp2.Parsed).ToList();
            foreach (var p in allParsed)
                TumHamKayitlar.Add(p);

            var grouped = _recordMergeService.GroupByPerson(allParsed);

            foreach (var kv in grouped)
            {
                var person = kv.Key;
                var recs = kv.Value;
                var classified = _classificationService.ClassifyPerson(person, recs);

                foreach (var c in classified)
                {
                    TumKayitlar.Add(c);
                    switch (c.SiniflandirmaTipi)
                    {
                        case SiniflandirmaTipi.Vardiya:
                            Vardiyalilar.Add(c);
                            if (c.VardiyaTuru == VardiyaTuru.Gece) GeceVardiyasi.Add(c);
                            else if (c.VardiyaTuru == VardiyaTuru.Gunduz) GunduzVardiyasi.Add(c);
                            break;
                        case SiniflandirmaTipi.Gunduz:
                            Gunduz.Add(c);
                            break;
                        case SiniflandirmaTipi.AcikKayit:
                            AcikKayitlar.Add(c);
                            break;
                        default:
                            Supheli.Add(c);
                            break;
                    }
                }
            }

            RecalcStats();
            _loggingService.Info("Analiz tamamlandı.");
        }
        catch (Exception ex)
        {
            _loggingService.Error($"Analiz sırasında hata oluştu: {ex.Message}");
            _loggingService.Error(ex.ToString());
        }
        finally
        {
            RefreshCommands();
        }
    }

    private void Export()
    {
        try
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                Title = "Sonuçları Excel'e Aktar",
                FileName = $"VardiyaAnaliz_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (dlg.ShowDialog() != true)
                return;

            _exportService.ExportToExcel(
                dlg.FileName,
                TumKayitlar.ToList(),
                Vardiyalilar.ToList(),
                GeceVardiyasi.ToList(),
                GunduzVardiyasi.ToList(),
                AcikKayitlar.ToList(),
                Gunduz.ToList(),
                Supheli.ToList());
            _loggingService.Info($"Excel'e aktarıldı: {dlg.FileName}");
        }
        catch (Exception ex)
        {
            _loggingService.Error($"Excel'e aktarma hatası: {ex.Message}");
        }
    }

    private void ClearAll()
    {
        Gun1FilePath = null;
        Gun2FilePath = null;
        _loggingService.Clear();
        _loggingService.Info("Temizlendi. 1. gün ve 2. gün dosyalarını yeniden seçebilirsiniz.");
        ClearResultsOnly();
        RefreshCommands();
    }

    private void ClearResultsOnly()
    {
        TumHamKayitlar.Clear();
        TumKayitlar.Clear();
        Vardiyalilar.Clear();
        GeceVardiyasi.Clear();
        GunduzVardiyasi.Clear();
        AcikKayitlar.Clear();
        Gunduz.Clear();
        Supheli.Clear();
        RecalcStats();
    }

    private void RecalcStats()
    {
        ToplamKayitSayisi = TumKayitlar.Count;
        VardiyaSayisi = Vardiyalilar.Count;
        GeceVardiyaSayisi = GeceVardiyasi.Count;
        GunduzVardiyaSayisi = GunduzVardiyasi.Count;
        AcikKayitSayisi = AcikKayitlar.Count;
        GunduzSayisi = Gunduz.Count;
        SupheliSayisi = Supheli.Count;
        RefreshCommands();
    }

    private void RefreshCommands()
    {
        AnalizEtCommand.RaiseCanExecuteChanged();
        ExcelAktarCommand.RaiseCanExecuteChanged();
    }

    private void OpenDetail()
    {
        // Bu komut XAML code-behind tarafından seçili kaydı parametre olarak set ederek çağrılacak.
        // Basitlik için seçimi Window tarafında yakalıyoruz.
    }
}

