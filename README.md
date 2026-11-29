# YMH219-NotepadApp — Not Defteri Uygulaması

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında geliştirilen, notları bilgisayarda kalıcı olarak saklayan C# / .NET Windows Forms tabanlı masaüstü **Not Defteri Uygulaması**dır. Uygulama, dosya işlemleri (`System.IO`) ve JSON serileştirme (`System.Text.Json`) kullanarak verileri kalıcı hâle getirir; program kapatılıp tekrar açıldığında tüm notlar otomatik olarak geri yüklenir.

---

## Kullanılan Teknolojiler ve NuGet Paketleri

* **Programlama Dili:** C#
* **Platform / Framework:** .NET 8.0 (`net8.0-windows`) — Windows Forms (WinForms)
* **Geliştirme Ortamı (IDE):** Visual Studio 2022
* **Serileştirme:** `System.Text.Json` (.NET yerleşik kütüphanesi — harici NuGet paketi gerektirmez)
* **Dosya İşlemleri:** `System.IO` (`File`, `StreamReader`, `StreamWriter`, `Path`, `Directory`)
* **Harici NuGet Paketi:** Yok (tüm bağımlılıklar .NET SDK ile birlikte gelir)

---

## Kurulum ve Çalıştırma Adımları

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADINIZ/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.sln` dosyasını **Visual Studio 2022** ile açın.
   *(Bilgisayarınızda .NET 8.0 yerine .NET 6.0 veya .NET 9.0 yüklüyse `YMH219-NotepadApp.csproj` içindeki `<TargetFramework>` değerini kendi sürümünüze göre güncelleyebilirsiniz.)*
3. Üst menüden **Build > Build Solution** (`Ctrl + Shift + B`) ile projeyi derleyin.
4. **F5** (veya **Start**) tuşuna basarak uygulamayı başlatın.

Alternatif olarak komut satırından çalıştırmak için:
```bash
cd YMH219-NotepadApp
dotnet run --project YMH219-NotepadApp
```

---

## Uygulamanın Temel Özellikleri

### Zorunlu Özellikler
* **Not Yönetimi (CRUD):** Başlık ve içerikten oluşan yeni not ekleme, tüm notları listeleme, mevcut notları düzenleme ve onaylı silme.
* **JSON Serileştirme ve Otomatik Yükleme:** Notlar `List<Not>` koleksiyonu üzerinden `System.Text.Json` ile `notlar.json` dosyasına kaydedilir ve uygulama açıldığında otomatik geri yüklenir.
* **Tarih Takibi:** Her not için **oluşturma tarihi** (`OlusturmaTarihi`) ve **son düzenleme tarihi** (`DuzenlemeTarihi`) otomatik tutulur ve ekranda gösterilir.
* **Düz Metin (.txt) Dışa Aktarma:** Seçili not `SaveFileDialog` ve `StreamWriter` kullanılarak biçimli bir `.txt` dosyası olarak dışa aktarılabilir.
* **Nesne Tabanlı Mimari:** `Not` (Model), `NotDosyaServisi` (Dosya/Serileştirme Servisi) ve `MainForm` (Kullanıcı Arayüzü) sınıfları ayrıştırılmıştır.
* **Kapsamlı Hata Yönetimi:** Veri dosyasının bulunmaması, boş olması, JSON yapısının bozulması (bozuk dosya otomatik yedeklenir) veya erişim/IO hatalarında uygulama çökmeden kullanıcıya anlaşılır uyarılar verir.

### İsteğe Bağlı Geliştirmeler (Ek Özellikler)
* **Anlık Arama ve Kategori Filtreleme:** Başlık veya içerik üzerinden anlık arama ve kategoriye göre filtreleme.
* **Otomatik Kaydetme:** Her ekleme, güncelleme veya silme işleminden sonra otomatik JSON kaydı (isteğe bağlı açılıp kapatılabilir).
* **Kategori Desteği:** Notları *Genel, Ders, İş, Kişisel, Önemli* gibi kategorilerle (veya özel kategori adıyla) gruplama.
* **Zengin Metin Biçimlendirme (`RichTextBox`):** Kalın, italik, altı çizili, yazı boyutu ve metin rengi biçimlendirme (RTF biçimi de JSON içinde saklanır).
* **`.txt` İçe Aktarma & Durum Çubuğu:** Dışarıdaki `.txt` dosyalarını not olarak içe aktarma; anlık not, karakter ve kelime sayısı takibi.

---

## Ekran Görüntüleri

> *(Not: Projeyi çalıştırdıktan sonra ekran görüntülerini `screenshots/` klasörüne `ekran1.png` ve `ekran2.png` adıyla kaydedin.)*

### 1. Ana Ekran ve Not Düzenleme
![Ana Ekran](screenshots/ekran1.png)

### 2. Arama / Kategori Filtreleme ve .txt Dışa Aktarma
![Arama ve Dışa Aktarma](screenshots/ekran2.png)

---

## Bilinen Sınırlamalar / Geliştirme Notları

* Uygulama yalnızca Windows işletim sistemi (Windows Forms) üzerinde çalışacak şekilde tasarlanmıştır.
* Zengin metin biçimlendirmeleri `RtfIcerik` alanında, arama ve `.txt` dışa aktarma işlemleri ise düz metin `Icerik` alanında tutulur.
* Çok büyük görsellerin `RichTextBox` içine yapıştırılması JSON dosya boyutunu artırabilir; metin odaklı notlar için optimize edilmiştir.
* Gelecek sürümlerde şifreli not desteği, karanlık tema (Dark Mode) ve bulut senkronizasyonu eklenebilir.

---

## Öğrenci Bilgileri

* **Ad Soyad:** Shuja Ahmad Tariq 
* **Öğrenci Numarası:** 240541608
* **Ders:** Nesne Tabanlı Programlama (YMH 219)
