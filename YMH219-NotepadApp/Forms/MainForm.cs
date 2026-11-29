using System.Diagnostics;
using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;

namespace YMH219_NotepadApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly NotDosyaServisi _dosyaServisi;
        private List<Not> _notlar = new();
        private Not? _aktifNot = null;
        private bool _degisiklikVar = false;
        private bool _arayuzYukleniyor = false;

        private static readonly string[] VarsayilanKategoriler =
        {
            "Genel",
            "Ders",
            "İş",
            "Kişisel",
            "Önemli"
        };

        public MainForm()
        {
            InitializeComponent();
            _dosyaServisi = new NotDosyaServisi();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            KategorileriDoldur();
            NotlariDosyadanYukle(baslangicYuklemesi: true);
        }

        #region Veri Yükleme ve Kaydetme

        private void NotlariDosyadanYukle(bool baslangicYuklemesi = false)
        {
            var (yuklenenNotlar, uyari) = _dosyaServisi.NotlariYukle();
            _notlar = yuklenenNotlar;

            KategorileriGuncelle();
            NotListesiniGuncelle();
            YeniNotModunaGec(onayIste: false);

            if (!string.IsNullOrWhiteSpace(uyari))
            {
                DurumGuncelle(uyari);
                if (!baslangicYuklemesi || uyari.Contains("bozuk") || uyari.Contains("hata") || uyari.Contains("izni"))
                {
                    MessageBox.Show(uyari, "Bilgi / Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                DurumGuncelle($"{_notlar.Count} not başarıyla yüklendi.");
            }
        }

        private bool TumNotlariDiskeKaydet(bool mesajGoster = false)
        {
            try
            {
                _dosyaServisi.NotlariKaydet(_notlar);
                DurumGuncelle($"Veriler diske kaydedildi ({DateTime.Now:HH:mm:ss}).");
                if (mesajGoster)
                {
                    MessageBox.Show("Tüm notlar JSON dosyasına kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Notlar diske kaydedilirken bir hata oluştu:\n{ex.Message}",
                    "Kaydetme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                DurumGuncelle("Kaydetme hatası oluştu.");
                return false;
            }
        }

        #endregion

        #region Liste, Arama ve Kategori Yönetimi

        private void KategorileriDoldur()
        {
            _arayuzYukleniyor = true;

            cmbKategori.Items.Clear();
            cmbKategori.Items.AddRange(VarsayilanKategoriler);
            cmbKategori.Text = "Genel";

            cmbKategoriFiltre.Items.Clear();
            cmbKategoriFiltre.Items.Add("Tümü");
            cmbKategoriFiltre.Items.AddRange(VarsayilanKategoriler);
            cmbKategoriFiltre.SelectedIndex = 0;

            _arayuzYukleniyor = false;
        }

        private void KategorileriGuncelle()
        {
            _arayuzYukleniyor = true;

            string? seciliFiltre = cmbKategoriFiltre.SelectedItem?.ToString();
            string mevcutEditorKategorisi = cmbKategori.Text;

            var tumKategoriler = VarsayilanKategoriler
                .Concat(_notlar.Select(n => n.Kategori).Where(k => !string.IsNullOrWhiteSpace(k)))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            cmbKategori.Items.Clear();
            foreach (var kat in tumKategoriler)
            {
                cmbKategori.Items.Add(kat);
            }
            cmbKategori.Text = string.IsNullOrWhiteSpace(mevcutEditorKategorisi) ? "Genel" : mevcutEditorKategorisi;

            cmbKategoriFiltre.Items.Clear();
            cmbKategoriFiltre.Items.Add("Tümü");
            foreach (var kat in tumKategoriler)
            {
                cmbKategoriFiltre.Items.Add(kat);
            }

            int idx = seciliFiltre is not null ? cmbKategoriFiltre.Items.IndexOf(seciliFiltre) : 0;
            cmbKategoriFiltre.SelectedIndex = idx >= 0 ? idx : 0;

            _arayuzYukleniyor = false;
        }

        private void NotListesiniGuncelle(Guid? secilecekNotId = null)
        {
            _arayuzYukleniyor = true;

            string aramaMetni = txtArama.Text.Trim();
            string seciliKategori = cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tümü";

            IEnumerable<Not> filtrelenmis = _notlar;

            if (!string.Equals(seciliKategori, "Tümü", StringComparison.CurrentCultureIgnoreCase))
            {
                filtrelenmis = filtrelenmis.Where(n =>
                    string.Equals(n.Kategori, seciliKategori, StringComparison.CurrentCultureIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(aramaMetni))
            {
                filtrelenmis = filtrelenmis.Where(n =>
                    n.Baslik.Contains(aramaMetni, StringComparison.CurrentCultureIgnoreCase) ||
                    n.Icerik.Contains(aramaMetni, StringComparison.CurrentCultureIgnoreCase));
            }

            var siraliListe = filtrelenmis
                .OrderByDescending(n => n.DuzenlemeTarihi)
                .ToList();

            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (var not in siraliListe)
            {
                lstNotlar.Items.Add(not);
            }
            lstNotlar.EndUpdate();

            if (secilecekNotId.HasValue)
            {
                for (int i = 0; i < lstNotlar.Items.Count; i++)
                {
                    if (lstNotlar.Items[i] is Not item && item.Id == secilecekNotId.Value)
                    {
                        lstNotlar.SelectedIndex = i;
                        break;
                    }
                }
            }

            lblNotSayisi.Text = siraliListe.Count == _notlar.Count
                ? $"Toplam: {_notlar.Count} not"
                : $"Gösterilen: {siraliListe.Count} / {_notlar.Count} not";

            _arayuzYukleniyor = false;
        }

        private void FiltreDegisti(object? sender, EventArgs e)
        {
            if (_arayuzYukleniyor) return;
            NotListesiniGuncelle(_aktifNot?.Id);
        }

        #endregion

        #region Not CRUD İşlemleri

        private void YeniNotModunaGec(bool onayIste = true)
        {
            if (onayIste && !KaydedilmemisDegisiklikKontrolu())
            {
                return;
            }

            _arayuzYukleniyor = true;
            _aktifNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            cmbKategori.Text = "Genel";
            rtbIcerik.Clear();
            rtbIcerik.Font = new Font("Segoe UI", 11F);
            rtbIcerik.ForeColor = SystemColors.WindowText;
            lblTarihBilgisi.Text = "Yeni not oluşturuluyor — Kaydetmek için 'Notu Kaydet / Güncelle' butonuna basın.";
            _degisiklikVar = false;
            _arayuzYukleniyor = false;

            KarakterSayisiniGuncelle();
            txtBaslik.Focus();
            DurumGuncelle("Yeni not modu.");
        }

        private bool MevcutNotuKaydet()
        {
            string baslik = txtBaslik.Text.Trim();
            string icerik = rtbIcerik.Text;
            string rtf = rtbIcerik.Rtf ?? string.Empty;
            string kategori = string.IsNullOrWhiteSpace(cmbKategori.Text) ? "Genel" : cmbKategori.Text.Trim();

            if (string.IsNullOrWhiteSpace(baslik))
            {
                MessageBox.Show("Lütfen not için bir başlık girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(icerik))
            {
                MessageBox.Show("Not içeriği boş olamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rtbIcerik.Focus();
                return false;
            }

            if (_aktifNot is null)
            {
                var yeniNot = new Not(baslik, icerik, kategori, rtf);
                _notlar.Add(yeniNot);
                _aktifNot = yeniNot;
                DurumGuncelle($"'{yeniNot.Baslik}' notu eklendi.");
            }
            else
            {
                _aktifNot.Guncelle(baslik, icerik, kategori, rtf);
                DurumGuncelle($"'{_aktifNot.Baslik}' notu güncellendi.");
            }

            _degisiklikVar = false;
            KategorileriGuncelle();
            NotListesiniGuncelle(_aktifNot.Id);
            TarihBilgisiniGuncelle(_aktifNot);

            if (chkOtomatikKaydet.Checked)
            {
                return TumNotlariDiskeKaydet(mesajGoster: false);
            }

            return true;
        }

        private void BtnYeniNot_Click(object? sender, EventArgs e)
        {
            YeniNotModunaGec(onayIste: true);
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (MevcutNotuKaydet() && !chkOtomatikKaydet.Checked)
            {
                TumNotlariDiskeKaydet(mesajGoster: false);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            Not? silinecekNot = lstNotlar.SelectedItem as Not ?? _aktifNot;
            if (silinecekNot is null)
            {
                MessageBox.Show("Silmek için lütfen listeden bir not seçin.", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var onay = MessageBox.Show(
                $"'{silinecekNot.Baslik}' başlıklı notu kalıcı olarak silmek istediğinizden emin misiniz?",
                "Not Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
            {
                return;
            }

            _notlar.Remove(silinecekNot);
            KategorileriGuncelle();
            NotListesiniGuncelle();
            YeniNotModunaGec(onayIste: false);

            if (chkOtomatikKaydet.Checked)
            {
                TumNotlariDiskeKaydet(mesajGoster: false);
            }

            DurumGuncelle($"'{silinecekNot.Baslik}' notu silindi.");
        }

        private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_arayuzYukleniyor) return;
            if (lstNotlar.SelectedItem is not Not seciliNot) return;
            if (_aktifNot is not null && _aktifNot.Id == seciliNot.Id) return;

            if (!KaydedilmemisDegisiklikKontrolu())
            {
                _arayuzYukleniyor = true;
                if (_aktifNot is not null)
                {
                    lstNotlar.SelectedItem = _aktifNot;
                }
                else
                {
                    lstNotlar.ClearSelected();
                }
                _arayuzYukleniyor = false;
                return;
            }

            NotuEditoreYukle(seciliNot);
        }

        private void NotuEditoreYukle(Not not)
        {
            _arayuzYukleniyor = true;

            _aktifNot = not;
            txtBaslik.Text = not.Baslik;
            cmbKategori.Text = not.Kategori;

            try
            {
                if (!string.IsNullOrWhiteSpace(not.RtfIcerik))
                {
                    rtbIcerik.Rtf = not.RtfIcerik;
                }
                else
                {
                    rtbIcerik.Text = not.Icerik;
                }
            }
            catch
            {
                rtbIcerik.Text = not.Icerik;
            }

            TarihBilgisiniGuncelle(not);
            _degisiklikVar = false;
            _arayuzYukleniyor = false;

            KarakterSayisiniGuncelle();
            DurumGuncelle($"'{not.Baslik}' seçildi.");
        }

        #endregion

        #region .txt Dışa / İçe Aktarma ve Menü Olayları

        private void BtnTxtDisaAktar_Click(object? sender, EventArgs e)
        {
            Not? disaAktarilacak = _aktifNot;

            if (disaAktarilacak is null)
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(rtbIcerik.Text))
                {
                    MessageBox.Show("Dışa aktarmak için bir not seçin veya yazın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                disaAktarilacak = new Not(
                    string.IsNullOrWhiteSpace(txtBaslik.Text) ? "Basliksiz_Not" : txtBaslik.Text,
                    rtbIcerik.Text,
                    cmbKategori.Text
                );
            }

            string guvenliDosyaAdi = GecersizKarakterleriTemizle(disaAktarilacak.Baslik);

            using var saveDialog = new SaveFileDialog
            {
                Title = "Notu Düz Metin (.txt) Olarak Dışa Aktar",
                Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
                FileName = $"{guvenliDosyaAdi}.txt",
                DefaultExt = "txt"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                _dosyaServisi.NotuTxtOlarakDisaAktar(disaAktarilacak, saveDialog.FileName);
                DurumGuncelle($"Not dışa aktarıldı: {Path.GetFileName(saveDialog.FileName)}");
                MessageBox.Show(
                    $"Not başarıyla dışa aktarıldı:\n{saveDialog.FileName}",
                    "Dışa Aktarma Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Dışa aktarma sırasında hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void MiTxtIceAktar_Click(object? sender, EventArgs e)
        {
            using var openDialog = new OpenFileDialog
            {
                Title = "Düz Metin (.txt) Dosyasından Not İçe Aktar",
                Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"
            };

            if (openDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                Not yeniNot = _dosyaServisi.TxtDosyasindanNotIceAktar(openDialog.FileName);
                _notlar.Add(yeniNot);
                KategorileriGuncelle();
                NotListesiniGuncelle(yeniNot.Id);
                NotuEditoreYukle(yeniNot);

                if (chkOtomatikKaydet.Checked)
                {
                    TumNotlariDiskeKaydet(mesajGoster: false);
                }

                DurumGuncelle($"'{yeniNot.Baslik}' içe aktarıldı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Dosya içe aktarılırken hata oluştu:\n{ex.Message}",
                    "İçe Aktarma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void MiYenidenYukle_Click(object? sender, EventArgs e)
        {
            if (!KaydedilmemisDegisiklikKontrolu()) return;
            NotlariDosyadanYukle(baslangicYuklemesi: false);
        }

        private void MiVeriKlasoru_Click(object? sender, EventArgs e)
        {
            try
            {
                string? klasor = Path.GetDirectoryName(_dosyaServisi.DosyaYolu);
                if (!string.IsNullOrWhiteSpace(klasor) && Directory.Exists(klasor))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = klasor,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klasör açılamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MiHakkinda_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "YMH219 - Not Defteri Uygulaması\n\n" +
                "Ders: Nesne Tabanlı Programlama (YMH 219)\n" +
                "Teknolojiler: C# / .NET Windows Forms, System.IO, System.Text.Json\n\n" +
                $"Veri Dosyası:\n{_dosyaServisi.DosyaYolu}",
                "Hakkında",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        #endregion

        #region Zengin Metin Biçimlendirme

        private void YaziTipiStiliDegistir(FontStyle stil)
        {
            Font mevcutFont = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
            FontStyle yeniStil = mevcutFont.Style ^ stil;
            rtbIcerik.SelectionFont = new Font(mevcutFont, yeniStil);
            _degisiklikVar = true;
            rtbIcerik.Focus();
        }

        private void TscmbYaziBoyutu_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_arayuzYukleniyor) return;
            if (tscmbYaziBoyutu.SelectedItem is null) return;
            if (!float.TryParse(tscmbYaziBoyutu.SelectedItem.ToString(), out float yeniBoyut)) return;

            Font mevcutFont = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
            rtbIcerik.SelectionFont = new Font(mevcutFont.FontFamily, yeniBoyut, mevcutFont.Style);
            _degisiklikVar = true;
            rtbIcerik.Focus();
        }

        private void TsbtnRenk_Click(object? sender, EventArgs e)
        {
            using var colorDialog = new ColorDialog
            {
                Color = rtbIcerik.SelectionColor
            };

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                rtbIcerik.SelectionColor = colorDialog.Color;
                _degisiklikVar = true;
            }
            rtbIcerik.Focus();
        }

        private void TsbtnBicimTemizle_Click(object? sender, EventArgs e)
        {
            rtbIcerik.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Regular);
            rtbIcerik.SelectionColor = SystemColors.WindowText;
            _degisiklikVar = true;
            rtbIcerik.Focus();
        }

        #endregion

        #region Yardımcı Metotlar ve Kapanış Kontrolü

        private void EditorMetniDegisti(object? sender, EventArgs e)
        {
            if (_arayuzYukleniyor) return;
            _degisiklikVar = true;
            KarakterSayisiniGuncelle();
        }

        private void ChkOtomatikKaydet_CheckedChanged(object? sender, EventArgs e)
        {
            if (miOtomatikKaydet.Checked != chkOtomatikKaydet.Checked)
            {
                miOtomatikKaydet.Checked = chkOtomatikKaydet.Checked;
            }
        }

        private void MiOtomatikKaydet_CheckedChanged(object? sender, EventArgs e)
        {
            if (chkOtomatikKaydet.Checked != miOtomatikKaydet.Checked)
            {
                chkOtomatikKaydet.Checked = miOtomatikKaydet.Checked;
            }
        }

        private bool KaydedilmemisDegisiklikKontrolu()
        {
            if (!_degisiklikVar) return true;

            var sonuc = MessageBox.Show(
                "Kaydedilmemiş değişiklikler var. Kaydetmek ister misiniz?",
                "Kaydedilmemiş Değişiklikler",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                return MevcutNotuKaydet();
            }

            return sonuc == DialogResult.No;
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!KaydedilmemisDegisiklikKontrolu())
            {
                e.Cancel = true;
                return;
            }

            // Kapanışta son durumun mutlaka diske yazıldığından emin ol
            if (_notlar.Count > 0 || File.Exists(_dosyaServisi.DosyaYolu))
            {
                TumNotlariDiskeKaydet(mesajGoster: false);
            }
        }

        private void TarihBilgisiniGuncelle(Not not)
        {
            lblTarihBilgisi.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}   |   Son Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}";
        }

        private void KarakterSayisiniGuncelle()
        {
            string metin = rtbIcerik.Text;
            int karakterSayisi = metin.Length;
            int kelimeSayisi = string.IsNullOrWhiteSpace(metin)
                ? 0
                : metin.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

            lblKarakterSayisi.Text = $"{karakterSayisi} karakter | {kelimeSayisi} kelime";
        }

        private void DurumGuncelle(string mesaj)
        {
            lblDurum.Text = mesaj;
        }

        private static string GecersizKarakterleriTemizle(string dosyaAdi)
        {
            char[] gecersizler = Path.GetInvalidFileNameChars();
            string temiz = new string(dosyaAdi.Where(c => !gecersizler.Contains(c)).ToArray()).Trim();
            return string.IsNullOrWhiteSpace(temiz) ? "not" : temiz;
        }

        #endregion
    }
}