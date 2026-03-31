# Vardiya Analizörü (Offline)

Bu proje, kurum içi personel parmak izi / geçiş Excel raporlarını (2 gün) offline analiz ederek personelleri:

- Vardiyalı
- Gündüz (aynı gün giriş/çıkış)
- Şüpheli / Eksik

olarak sınıflandırır ve sonuçları ekranda gösterir. Ayrıca sonuçları yeni bir Excel dosyasına aktarır.

## Gereksinimler

- Windows
- .NET SDK (8 veya üzeri). Proje `net8.0-windows` hedefler.

## Çalıştırma

```bash
dotnet run --project .\VardiyaAnalizor\VardiyaAnalizor.csproj
```

Uygulama açılınca:

1. **1. Gün Excel Seç**
2. **2. Gün Excel Seç**
3. **Analiz Et**
4. İsterseniz **Sonuçları Excel'e Aktar**

## Excel Formatı

Beklenen başlıklar (1. satır):

- Personel Adı Soyadı
- Giriş Tarihi
- Giriş Saati
- Giriş Kapısı
- Çıkış Tarihi
- Çıkış Saati
- Çıkış Kapısı
- İçeride Kalma Süresi

Not: Başlıklar bire bir uyuşmazsa uygulama uyarı log’u üretir; yine de okumaya çalışır.

## Kritik Kural (Gece vardiyası – sabah kayıt “giriş” görünür)

Bazı parmak izi/kart sistemleri **00:00 sonrası yeni gün** başlattığı için, kişi:

- Gün1 akşam **giriş** (örn. 20:00)
- Gün2 sabah sistemde tekrar **giriş** gibi görünen kayıt (örn. 08:00)

üretebilir. Bu uygulama bu sabah kaydını **çıkış olarak yorumlar** ve kaydı **vardiya** olarak birleştirir.

## Publish (Self-contained, Single-file EXE)

```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

Çıktı klasörü:

`.\VardiyaAnalizor\bin\Release\net8.0-windows\win-x64\publish\`

## Repo

- GitHub: `https://github.com/atillamrcmk/vardiya_analizor.git`

