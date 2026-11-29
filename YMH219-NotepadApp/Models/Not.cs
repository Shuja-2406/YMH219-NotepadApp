namespace YMH219_NotepadApp.Models
{
    /// <summary>
    /// Uygulamadaki her bir notu temsil eden model sınıfı.
    /// </summary>
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public string? RtfIcerik { get; set; }
        public string Kategori { get; set; } = "Genel";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        /// <summary>
        /// JSON serileştirme/deserileştirme için parametresiz yapıcı metot.
        /// </summary>
        public Not()
        {
        }

        /// <summary>
        /// Yeni bir not oluşturmak için parametreli yapıcı metot.
        /// </summary>
        public Not(string baslik, string icerik, string kategori = "Genel", string? rtfIcerik = null)
        {
            Id = Guid.NewGuid();
            Baslik = baslik.Trim();
            Icerik = icerik;
            RtfIcerik = rtfIcerik;
            Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        /// <summary>
        /// Mevcut notun alanlarını günceller ve düzenleme tarihini yeniler.
        /// </summary>
        public void Guncelle(string baslik, string icerik, string kategori, string? rtfIcerik = null)
        {
            Baslik = baslik.Trim();
            Icerik = icerik;
            RtfIcerik = rtfIcerik;
            Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
            DuzenlemeTarihi = DateTime.Now;
        }

        /// <summary>
        /// ListBox içinde notun okunaklı görünmesini sağlar.
        /// </summary>
        public override string ToString()
        {
            string gorunenBaslik = string.IsNullOrWhiteSpace(Baslik) ? "(Başlıksız Not)" : Baslik;
            return $"[{Kategori}] {gorunenBaslik} — {DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }
    }
}
