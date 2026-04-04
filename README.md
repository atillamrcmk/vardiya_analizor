# 🏢 Vardiya Analizörü (Offline)

Kurum içi personel geçiş (parmak izi / kartlı sistem) verilerini analiz ederek vardiyalı çalışma düzenini doğru şekilde tespit etmek amacıyla geliştirilmiş offline çalışan bir Windows masaüstü uygulamasıdır.

---

## 📌 Problem

Kurumda kullanılan geçiş sistemlerinde, özellikle gece vardiyalarında önemli bir veri problemi oluşmaktadır:

- Personel akşam giriş yapar (örnek: 20:00)
- Gece 00:00 sonrası sistem yeni günü başlatır
- Personel sabah çıkış yaptığında (08:00), sistem bunu tekrar **giriş** olarak kaydeder

Bu durum:

- Vardiya kayıtlarının hatalı görünmesine  
- Puantaj hesaplamalarının yanlış yapılmasına  
- Manuel düzeltme ihtiyacına  

neden olmaktadır.

---

## 🎯 Çözüm

Bu uygulama, Excel verilerini analiz ederek:

- Gece vardiyalarını doğru şekilde tespit eder  
- Gündüz mesaisi ile vardiyalı çalışmayı ayırır  
- Hatalı yorumlanan kayıtları düzeltir  
- Eksik / şüpheli kayıtları belirler  

---

## ⚙️ Özellikler

- 📊 Excel verisi üzerinden vardiya analizi  
- 🔄 Günler arası veri eşleştirme  
- 🌙 Gece vardiyası tespiti (00:00 sonrası düzeltme)  
- 📋 Gündüz / vardiya / şüpheli ayrımı  
- 📤 Sonuçları Excel’e aktarma  
- 🔍 Personel bazlı filtreleme  
- 👥 Aktif personel listesi ile karşılaştırma  
- 🚫 Gün içinde kuruma giriş yapmayan personelleri tespit etme  
- 🖥️ Tamamen offline çalışma  

---

## 👥 Aktif Personel Karşılaştırması

Uygulama, isteğe bağlı olarak yüklenen aktif personel listesi ile geçiş raporunu karşılaştırır.

Bu sayede:

- Gün içinde kuruma giriş yapmayan personeller tespit edilir  
- Aktif listede olup raporda görünmeyen kişiler ayrı olarak listelenir  
- Eksik girişler kolayca analiz edilebilir  

👉 Bu özellik, günlük personel kontrolü ve operasyonel takip açısından önemli kolaylık sağlar.

---

## 📸 Ekran Görüntüleri

### 🔹 Ana ekran
![Ana Ekran](ana_ekran.png)

---

### 🔹 Excel rapor çıktısı
![Excel](ornek.png)

---

### 🔹 Filtreleme ve sekmeler
![Filtreler](filtreler.png)

---

### 🔹 Personel analiz ekranı
![Personel](personel.png)

---

## 🧠 Nasıl Çalışır?

Uygulama, klasik “giriş-çıkış” mantığıyla değil, **veri yorumlama mantığıyla** çalışır.

Örnek:

| Kayıt | Sistem Yorumu | Uygulama Yorumu |
|------|-------------|----------------|
| 20:00 | Giriş | Giriş |
| 08:00 | Giriş | Çıkış |

👉 Bu fark sayesinde vardiya doğru şekilde tespit edilir.

---

## 🛠️ Teknolojiler

- C#
- .NET 8
- WPF (MVVM)
- ClosedXML

---

## 🚀 Kurulum

Herhangi bir kurulum gerektirmez.

### Çalıştırmak için:
1. `.exe` dosyasını indirin  
2. Çift tıklayarak çalıştırın  

---

## 📦 Build

```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
