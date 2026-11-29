using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services
{
    /// <summary>
    /// Notların JSON dosyasına serileştirilmesi, dosyadan okunması ve .txt
    /// biçiminde dışa/içe aktarılması işlemlerini yöneten servis sınıfı.
    /// </summary>
    public class NotDosyaServisi
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public string DosyaYolu { get; }

        public NotDosyaServisi(string? ozelDosyaYolu = null)
        {
            DosyaYolu = string.IsNullOrWhiteSpace(ozelDosyaYolu)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notlar.json")
                : ozelDosyaYolu;
        }

        /// <summary>
        /// Not listesini JSON dosyasından okur ve List&lt;Not&gt; olarak döndürür.
        /// Dosya yoksa veya bozuksa uygulama çökmez; bilgilendirme/uyarı mesajı döndürülür.
        /// </summary>
        public (List<Not> Notlar, string? UyariMesaji) NotlariYukle()
        {
            if (!File.Exists(DosyaYolu))
            {
                return (new List<Not>(), "Kayıtlı not dosyası bulunamadı. Yeni bir not listesi başlatıldı.");
            }

            try
            {
                string jsonIcerik;
                using (var okuyucu = new StreamReader(DosyaYolu, Encoding.UTF8))
                {
                    jsonIcerik = okuyucu.ReadToEnd();
                }

                if (string.IsNullOrWhiteSpace(jsonIcerik))
                {
                    return (new List<Not>(), "Not dosyası boş. Boş liste ile başlandı.");
                }

                var notlar = JsonSerializer.Deserialize<List<Not>>(jsonIcerik, JsonAyarlari);
                if (notlar is null)
                {
                    return (new List<Not>(), "Not verisi çözümlenemedi. Boş liste ile başlandı.");
                }

                // Eksik veya varsayılan alanları güvenli biçimde normalize et
                foreach (var not in notlar)
                {
                    if (not.Id == Guid.Empty)
                    {
                        not.Id = Guid.NewGuid();
                    }
                    if (string.IsNullOrWhiteSpace(not.Kategori))
                    {
                        not.Kategori = "Genel";
                    }
                }

                return (notlar, null);
            }
            catch (JsonException ex)
            {
                string yedekBilgisi = BozukDosyayiYedekle();
                return (
                    new List<Not>(),
                    $"Not dosyası bozuk olduğu için okunamadı ({ex.Message}).{yedekBilgisi} Yeni bir liste ile başlandı."
                );
            }
            catch (UnauthorizedAccessException ex)
            {
                return (new List<Not>(), $"Not dosyasına erişim izni yok: {ex.Message}");
            }
            catch (IOException ex)
            {
                return (new List<Not>(), $"Dosya okuma hatası oluştu: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (new List<Not>(), $"Beklenmeyen bir yükleme hatası oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Not listesini JSON biçiminde diske güvenli (geçici dosya üzerinden) olarak kaydeder.
        /// </summary>
        public void NotlariKaydet(List<Not> notlar)
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrWhiteSpace(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            string jsonIcerik = JsonSerializer.Serialize(notlar, JsonAyarlari);
            string geciciDosyaYolu = DosyaYolu + ".tmp";

            using (var yazici = new StreamWriter(geciciDosyaYolu, false, Encoding.UTF8))
            {
                yazici.Write(jsonIcerik);
            }

            File.Move(geciciDosyaYolu, DosyaYolu, overwrite: true);
        }

        /// <summary>
        /// Seçili bir notu düz metin (.txt) dosyası olarak dışa aktarır.
        /// </summary>
        public void NotuTxtOlarakDisaAktar(Not not, string hedefDosyaYolu)
        {
            using var yazici = new StreamWriter(hedefDosyaYolu, false, Encoding.UTF8);
            yazici.WriteLine($"Başlık          : {not.Baslik}");
            yazici.WriteLine($"Kategori        : {not.Kategori}");
            yazici.WriteLine($"Oluşturma Tarihi: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
            yazici.WriteLine($"Son Düzenleme   : {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}");
            yazici.WriteLine(new string('-', 60));
            yazici.WriteLine();
            yazici.Write(not.Icerik);
        }

        /// <summary>
        /// Mevcut bir .txt dosyasını okuyarak yeni bir Not nesnesine dönüştürür.
        /// </summary>
        public Not TxtDosyasindanNotIceAktar(string kaynakDosyaYolu)
        {
            if (!File.Exists(kaynakDosyaYolu))
            {
                throw new FileNotFoundException("İçe aktarılmak istenen dosya bulunamadı.", kaynakDosyaYolu);
            }

            string icerik;
            using (var okuyucu = new StreamReader(kaynakDosyaYolu, Encoding.UTF8))
            {
                icerik = okuyucu.ReadToEnd();
            }

            string baslik = Path.GetFileNameWithoutExtension(kaynakDosyaYolu);
            return new Not(baslik, icerik, "Genel");
        }

        private string BozukDosyayiYedekle()
        {
            try
            {
                string? klasor = Path.GetDirectoryName(DosyaYolu);
                string zamanDamgasi = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string yedekAd = $"notlar_bozuk_{zamanDamgasi}.json";
                string yedekYol = string.IsNullOrWhiteSpace(klasor)
                    ? yedekAd
                    : Path.Combine(klasor, yedekAd);

                File.Copy(DosyaYolu, yedekYol, overwrite: true);
                return $" Bozuk dosya '{yedekAd}' olarak yedeklendi.";
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
