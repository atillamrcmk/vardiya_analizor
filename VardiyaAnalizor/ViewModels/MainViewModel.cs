using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using Microsoft.Win32;
using VardiyaAnalizor.Helpers;
using VardiyaAnalizor.Models;
using VardiyaAnalizor.Services;

namespace VardiyaAnalizor.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly ExcelImportService _excelImportService = new();
    private readonly SameDayGirisOnlyPairingService _girisOnlyPairingService = new();
    private readonly DayIndexAssignmentService _dayIndexAssignmentService = new();
    private readonly RecordMergeService _recordMergeService = new();
    private readonly ClassificationService _classificationService = new();
    private readonly ExportService _exportService = new();
    private readonly LoggingService _loggingService = new();
    private readonly CalismaOzetiService _calismaOzetiService = new();
    private readonly PersonelAramaOzetiService _personelAramaOzetiService = new();

    private string? _excelFilePath;
    public string? ExcelFilePath
    {
        get => _excelFilePath;
        set
        {
            if (SetProperty(ref _excelFilePath, value))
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

    /// <summary>Filtrelenmiş görünümler (personel araması gridlere uygulanır).</summary>
    public ICollectionView TumKayitlarView { get; }
    public ICollectionView VardiyalilarView { get; }
    public ICollectionView GeceVardiyasiView { get; }
    public ICollectionView GunduzVardiyasiView { get; }
    public ICollectionView GunduzView { get; }
    public ICollectionView SupheliView { get; }
    public ICollectionView AcikKayitlarView { get; }

    private string _personelArama = string.Empty;
    public string PersonelArama
    {
        get => _personelArama;
        set
        {
            if (SetProperty(ref _personelArama, value ?? string.Empty))
                RefreshPersonelFilter();
        }
    }

    /// <summary>Arama kutusu ve Excel dışa aktarım özeti için metin.</summary>
    public string AramaDurumuMetni
    {
        get
        {
            var total = TumKayitlar.Count;
            if (total == 0)
                return "Önce «Analiz Et» ile dosyayı işleyin.";
            var q = PersonelArama.Trim();
            if (q.Length == 0)
                return $"Tüm kayıtlar gösteriliyor ({total} satır). Excel tüm personeli içerir.";
            var n = TumKayitlar.Count(MatchesPersonName);
            return $"Filtre «{q}»: tablolarda {n} / {total} satır. Excel'e aktar yalnızca bu {n} satırı (tüm sayfalarda) yazar.";
        }
    }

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

    public RelayCommand ExcelSecCommand { get; }
    public AsyncRelayCommand AnalizEtCommand { get; }
    public RelayCommand TemizleCommand { get; }
    public RelayCommand ExcelAktarCommand { get; }

    private DosyaCalismaOzeti _dosyaOzeti = DosyaCalismaOzeti.Bos;
    /// <summary>Dosyadaki tekil gün, toplam mesai ve personel özeti (analiz sonrası dolu).</summary>
    public DosyaCalismaOzeti DosyaOzeti
    {
        get => _dosyaOzeti;
        private set => SetProperty(ref _dosyaOzeti, value);
    }

    private PersonelAramaOzeti _personelAramaOzeti = PersonelAramaOzeti.Bos;
    /// <summary>Arama doluyken: tekil gün sayısı, tarih aralığı, toplam mesai (filtreye uyan kayıtlar).</summary>
    public PersonelAramaOzeti PersonelAramaOzeti
    {
        get => _personelAramaOzeti;
        private set => SetProperty(ref _personelAramaOzeti, value);
    }

    public Visibility PersonelAramaOzetVisibility =>
        PersonelAramaOzeti.Goster ? Visibility.Visible : Visibility.Collapsed;

    public MainViewModel()
    {
        TumKayitlarView = CreateClassifiedView(TumKayitlar);
        VardiyalilarView = CreateClassifiedView(Vardiyalilar);
        GeceVardiyasiView = CreateClassifiedView(GeceVardiyasi);
        GunduzVardiyasiView = CreateClassifiedView(GunduzVardiyasi);
        GunduzView = CreateClassifiedView(Gunduz);
        SupheliView = CreateClassifiedView(Supheli);
        AcikKayitlarView = CreateClassifiedView(AcikKayitlar);

        _loggingService.Info("Tek Excel dosyası seçin (içinde birden çok güne ait satırlar olabilir), ardından 'Analiz Et'.");

        ExcelSecCommand = new RelayCommand(SelectExcel);
        AnalizEtCommand = new AsyncRelayCommand(AnalyzeAsync, CanAnalyze);
        TemizleCommand = new RelayCommand(ClearAll);
        ExcelAktarCommand = new RelayCommand(Export, CanExport);
        DetayAcCommand = new RelayCommand(OpenDetail);
    }

    private void SelectExcel()
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            Title = "Personel Geçiş Raporu (Excel) Seç"
        };
        if (dlg.ShowDialog() == true)
        {
            ExcelFilePath = dlg.FileName;
            _loggingService.Info($"Dosya seçildi: {ExcelFilePath}");
        }
    }

    private bool CanAnalyze()
        => !string.IsNullOrWhiteSpace(ExcelFilePath);

    private bool CanExport()
        => TumKayitlar.Count > 0;

    private async Task AnalyzeAsync()
    {
        try
        {
            _loggingService.Info("Analiz başlatıldı.");
            await Task.Yield();

            ClearResultsOnly();

            if (string.IsNullOrWhiteSpace(ExcelFilePath))
                return;

            var imp = _excelImportService.Import(ExcelFilePath);
            foreach (var l in imp.Logs) _loggingService.Info(l);

            var allParsed = imp.Parsed.ToList();
            foreach (var p in allParsed)
                TumHamKayitlar.Add(p);

            var (pairedParsed, mergedPairCount) = _girisOnlyPairingService.Apply(allParsed);
            if (mergedPairCount > 0)
                _loggingService.Info(
                    $"Kapı kayıtları: {mergedPairCount} adet gün içi çift, ikinci geçiş giriş sütununda olsa bile çıkış kabul edilerek birleştirildi.");

            var (assigned, sortedDates) = _dayIndexAssignmentService.Assign(pairedParsed);

            if (sortedDates.Count < 2)
                _loggingService.Info(
                    "Uyarı: Dosyada en az iki farklı takvim günü görünmüyor. Gece ve iki günlük kapı eşleştirmeleri ancak ardışık günlerde çalışır; tek günlük satırlar yine de gündüz/vardiya olarak sınıflandırılabilir.");

            _loggingService.Info($"Tespit edilen tekil gün sayısı: {sortedDates.Count}.");

            var grouped = _recordMergeService.GroupByPerson(assigned);

            foreach (var kv in grouped)
            {
                var person = kv.Key;
                var recs = kv.Value;
                var classified = _classificationService.ClassifyPerson(person, recs, sortedDates);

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
            DosyaOzeti = _calismaOzetiService.Hesapla(sortedDates, TumKayitlar.ToList());
            _loggingService.Info(
                $"Dosya özeti: {DosyaOzeti.TekilGunSayisi} tekil gün | Tarih: {DosyaOzeti.TarihAraligiMetni} | Toplam mesai (süre yazılan kayıtlar): {DosyaOzeti.ToplamMesaiMetni} | {DosyaOzeti.BenzersizPersonelSayisi} farklı personel.");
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
            var filtre = PersonelArama.Trim();
            var filtreParam = filtre.Length > 0 ? filtre : null;
            var defaultName = filtre.Length > 0
                ? $"VardiyaAnaliz_Filtre_{SanitizeFileFragment(filtre)}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
                : $"VardiyaAnaliz_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

            var dlg = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                Title = filtreParam is null ? "Sonuçları Excel'e Aktar" : "Filtrelenmiş sonuçları Excel'e Aktar",
                FileName = defaultName
            };

            if (dlg.ShowDialog() != true)
                return;

            var tum = FilteredOrAll(TumKayitlar);
            if (tum.Count == 0 && filtreParam is not null)
            {
                _loggingService.Info("Arama filtresine uyan satır yok; Excel oluşturulmadı.");
                return;
            }

            _exportService.ExportToExcel(
                dlg.FileName,
                tum,
                FilteredOrAll(Vardiyalilar),
                FilteredOrAll(GeceVardiyasi),
                FilteredOrAll(GunduzVardiyasi),
                FilteredOrAll(AcikKayitlar),
                FilteredOrAll(Gunduz),
                FilteredOrAll(Supheli),
                personelFiltreNotu: filtreParam);
            var logExtra = filtreParam is null ? "tüm kayıtlar" : $"filtre: «{filtreParam}», {tum.Count} satır (TumKayitlar)";
            _loggingService.Info($"Excel'e aktarıldı: {dlg.FileName} ({logExtra})");
        }
        catch (Exception ex)
        {
            _loggingService.Error($"Excel'e aktarma hatası: {ex.Message}");
        }
    }

    private static string SanitizeFileFragment(string s)
    {
        var t = s.Trim();
        foreach (var c in Path.GetInvalidFileNameChars())
            t = t.Replace(c, '_');
        return t.Length > 48 ? t[..48] : t;
    }

    private List<ClassifiedRecord> FilteredOrAll(ObservableCollection<ClassifiedRecord> col)
        => col.Where(MatchesPersonName).ToList();

    private bool MatchesPersonName(ClassifiedRecord r) => MatchesPersonName(r.PersonelAdiSoyadi);

    private bool MatchesPersonName(string? personelAdi)
    {
        var q = PersonelArama.Trim();
        if (q.Length == 0)
            return true;
        if (string.IsNullOrEmpty(personelAdi))
            return false;
        return TrCulture.Culture.CompareInfo.IndexOf(personelAdi, q, CompareOptions.IgnoreCase) >= 0;
    }

    private void ClearAll()
    {
        ExcelFilePath = null;
        PersonelArama = string.Empty;
        _loggingService.Clear();
        _loggingService.Info("Temizlendi. Yeni Excel dosyası seçebilirsiniz.");
        ClearResultsOnly();
        RefreshCommands();
    }

    private void ClearResultsOnly()
    {
        DosyaOzeti = DosyaCalismaOzeti.Bos;
        TumHamKayitlar.Clear();
        TumKayitlar.Clear();
        Vardiyalilar.Clear();
        GeceVardiyasi.Clear();
        GunduzVardiyasi.Clear();
        AcikKayitlar.Clear();
        Gunduz.Clear();
        Supheli.Clear();
        RecalcStats();
        RefreshPersonelFilter();
    }

    private ListCollectionView CreateClassifiedView(ObservableCollection<ClassifiedRecord> source)
    {
        var v = new ListCollectionView(source);
        v.SortDescriptions.Add(new SortDescription(nameof(ClassifiedRecord.PersonelAdiSoyadi), ListSortDirection.Ascending));
        v.Filter = FilterClassified;
        return v;
    }

    private bool FilterClassified(object obj)
        => obj is ClassifiedRecord r && MatchesPersonName(r);

    private void RefreshPersonelFilter()
    {
        TumKayitlarView.Refresh();
        VardiyalilarView.Refresh();
        GeceVardiyasiView.Refresh();
        GunduzVardiyasiView.Refresh();
        GunduzView.Refresh();
        SupheliView.Refresh();
        AcikKayitlarView.Refresh();
        OnPropertyChanged(nameof(AramaDurumuMetni));
        RefreshPersonelAramaOzeti();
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
        OnPropertyChanged(nameof(AramaDurumuMetni));
        RefreshPersonelAramaOzeti();
        RefreshCommands();
    }

    private void RefreshPersonelAramaOzeti()
    {
        var q = PersonelArama.Trim();
        if (q.Length == 0 || TumKayitlar.Count == 0)
            PersonelAramaOzeti = PersonelAramaOzeti.Bos;
        else
        {
            var list = TumKayitlar.Where(MatchesPersonName).ToList();
            PersonelAramaOzeti = _personelAramaOzetiService.Hesapla(list, q);
        }

        OnPropertyChanged(nameof(PersonelAramaOzetVisibility));
    }

    private void RefreshCommands()
    {
        AnalizEtCommand.RaiseCanExecuteChanged();
        ExcelAktarCommand.RaiseCanExecuteChanged();
    }

    private void OpenDetail()
    {
    }
}
