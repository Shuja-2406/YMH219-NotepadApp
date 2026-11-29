namespace YMH219_NotepadApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private MenuStrip menuStrip = null!;
        private ToolStripMenuItem menuDosya = null!;
        private ToolStripMenuItem miYeniNot = null!;
        private ToolStripMenuItem miKaydet = null!;
        private ToolStripMenuItem miYenidenYukle = null!;
        private ToolStripSeparator miSep1 = null!;
        private ToolStripMenuItem miTxtDisaAktar = null!;
        private ToolStripMenuItem miTxtIceAktar = null!;
        private ToolStripMenuItem miVeriKlasoru = null!;
        private ToolStripSeparator miSep2 = null!;
        private ToolStripMenuItem miCikis = null!;

        private ToolStripMenuItem menuDuzen = null!;
        private ToolStripMenuItem miNotSil = null!;
        private ToolStripMenuItem miOtomatikKaydet = null!;

        private ToolStripMenuItem menuYardim = null!;
        private ToolStripMenuItem miHakkinda = null!;

        private SplitContainer splitContainerMain = null!;

        // Sol panel kontrolleri
        private Panel pnlSolUst = null!;
        private Label lblArama = null!;
        private TextBox txtArama = null!;
        private Label lblKategoriFiltre = null!;
        private ComboBox cmbKategoriFiltre = null!;
        private ListBox lstNotlar = null!;
        private Panel pnlSolAlt = null!;
        private Button btnYeniNot = null!;
        private Button btnSil = null!;

        // Sağ panel kontrolleri
        private Panel pnlSagUst = null!;
        private Label lblBaslik = null!;
        private TextBox txtBaslik = null!;
        private Label lblKategori = null!;
        private ComboBox cmbKategori = null!;
        private Label lblTarihBilgisi = null!;

        private ToolStrip toolStripFormat = null!;
        private ToolStripButton tsbtnKalin = null!;
        private ToolStripButton tsbtnItalik = null!;
        private ToolStripButton tsbtnAltiCizili = null!;
        private ToolStripSeparator tsSep1 = null!;
        private ToolStripLabel tslblBoyut = null!;
        private ToolStripComboBox tscmbYaziBoyutu = null!;
        private ToolStripSeparator tsSep2 = null!;
        private ToolStripButton tsbtnRenk = null!;
        private ToolStripButton tsbtnBicimTemizle = null!;

        private RichTextBox rtbIcerik = null!;

        private Panel pnlSagAlt = null!;
        private Button btnKaydet = null!;
        private Button btnTxtDisaAktar = null!;
        private CheckBox chkOtomatikKaydet = null!;

        // Durum çubuğu
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblDurum = null!;
        private ToolStripStatusLabel lblNotSayisi = null!;
        private ToolStripStatusLabel lblKarakterSayisi = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip = new MenuStrip();
            this.menuDosya = new ToolStripMenuItem();
            this.miYeniNot = new ToolStripMenuItem();
            this.miKaydet = new ToolStripMenuItem();
            this.miYenidenYukle = new ToolStripMenuItem();
            this.miSep1 = new ToolStripSeparator();
            this.miTxtDisaAktar = new ToolStripMenuItem();
            this.miTxtIceAktar = new ToolStripMenuItem();
            this.miVeriKlasoru = new ToolStripMenuItem();
            this.miSep2 = new ToolStripSeparator();
            this.miCikis = new ToolStripMenuItem();

            this.menuDuzen = new ToolStripMenuItem();
            this.miNotSil = new ToolStripMenuItem();
            this.miOtomatikKaydet = new ToolStripMenuItem();

            this.menuYardim = new ToolStripMenuItem();
            this.miHakkinda = new ToolStripMenuItem();

            this.splitContainerMain = new SplitContainer();

            this.pnlSolUst = new Panel();
            this.lblArama = new Label();
            this.txtArama = new TextBox();
            this.lblKategoriFiltre = new Label();
            this.cmbKategoriFiltre = new ComboBox();
            this.lstNotlar = new ListBox();
            this.pnlSolAlt = new Panel();
            this.btnYeniNot = new Button();
            this.btnSil = new Button();

            this.pnlSagUst = new Panel();
            this.lblBaslik = new Label();
            this.txtBaslik = new TextBox();
            this.lblKategori = new Label();
            this.cmbKategori = new ComboBox();
            this.lblTarihBilgisi = new Label();

            this.toolStripFormat = new ToolStrip();
            this.tsbtnKalin = new ToolStripButton();
            this.tsbtnItalik = new ToolStripButton();
            this.tsbtnAltiCizili = new ToolStripButton();
            this.tsSep1 = new ToolStripSeparator();
            this.tslblBoyut = new ToolStripLabel();
            this.tscmbYaziBoyutu = new ToolStripComboBox();
            this.tsSep2 = new ToolStripSeparator();
            this.tsbtnRenk = new ToolStripButton();
            this.tsbtnBicimTemizle = new ToolStripButton();

            this.rtbIcerik = new RichTextBox();

            this.pnlSagAlt = new Panel();
            this.btnKaydet = new Button();
            this.btnTxtDisaAktar = new Button();
            this.chkOtomatikKaydet = new CheckBox();

            this.statusStrip = new StatusStrip();
            this.lblDurum = new ToolStripStatusLabel();
            this.lblNotSayisi = new ToolStripStatusLabel();
            this.lblKarakterSayisi = new ToolStripStatusLabel();

            this.menuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainerMain).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.pnlSolUst.SuspendLayout();
            this.pnlSolAlt.SuspendLayout();
            this.pnlSagUst.SuspendLayout();
            this.toolStripFormat.SuspendLayout();
            this.pnlSagAlt.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            //
            // menuStrip
            //
            this.menuStrip.Dock = DockStyle.Top;
            this.menuStrip.Items.AddRange(new ToolStripItem[]
            {
                this.menuDosya,
                this.menuDuzen,
                this.menuYardim
            });
            this.menuStrip.Location = new Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new Size(1060, 24);
            this.menuStrip.TabIndex = 0;

            // menuDosya
            this.menuDosya.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.miYeniNot,
                this.miKaydet,
                this.miYenidenYukle,
                this.miSep1,
                this.miTxtDisaAktar,
                this.miTxtIceAktar,
                this.miVeriKlasoru,
                this.miSep2,
                this.miCikis
            });
            this.menuDosya.Text = "&Dosya";

            this.miYeniNot.Text = "&Yeni Not";
            this.miYeniNot.ShortcutKeys = Keys.Control | Keys.N;
            this.miYeniNot.Click += this.BtnYeniNot_Click;

            this.miKaydet.Text = "&Kaydet / Güncelle";
            this.miKaydet.ShortcutKeys = Keys.Control | Keys.S;
            this.miKaydet.Click += this.BtnKaydet_Click;

            this.miYenidenYukle.Text = "JSON'dan Yeniden &Yükle";
            this.miYenidenYukle.ShortcutKeys = Keys.Control | Keys.R;
            this.miYenidenYukle.Click += this.MiYenidenYukle_Click;

            this.miTxtDisaAktar.Text = "Seçili Notu .&txt Olarak Dışa Aktar...";
            this.miTxtDisaAktar.ShortcutKeys = Keys.Control | Keys.E;
            this.miTxtDisaAktar.Click += this.BtnTxtDisaAktar_Click;

            this.miTxtIceAktar.Text = ".txt Dosyasından &İçe Aktar...";
            this.miTxtIceAktar.Click += this.MiTxtIceAktar_Click;

            this.miVeriKlasoru.Text = "Veri &Klasörünü Aç";
            this.miVeriKlasoru.Click += this.MiVeriKlasoru_Click;

            this.miCikis.Text = "&Çıkış";
            this.miCikis.Click += (s, e) => this.Close();

            // menuDuzen
            this.menuDuzen.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.miNotSil,
                this.miOtomatikKaydet
            });
            this.menuDuzen.Text = "Dü&zen";

            this.miNotSil.Text = "Seçili Notu &Sil";
            this.miNotSil.ShortcutKeys = Keys.Control | Keys.Shift | Keys.D;
            this.miNotSil.Click += this.BtnSil_Click;

            this.miOtomatikKaydet.Text = "&Otomatik Kaydet";
            this.miOtomatikKaydet.CheckOnClick = true;
            this.miOtomatikKaydet.Checked = true;
            this.miOtomatikKaydet.CheckedChanged += this.MiOtomatikKaydet_CheckedChanged;

            // menuYardim
            this.menuYardim.DropDownItems.Add(this.miHakkinda);
            this.menuYardim.Text = "&Yardım";

            this.miHakkinda.Text = "&Hakkında";
            this.miHakkinda.Click += this.MiHakkinda_Click;

            //
            // splitContainerMain
            //
            this.splitContainerMain.Dock = DockStyle.Fill;
            this.splitContainerMain.Location = new Point(0, 24);
            this.splitContainerMain.Name = "splitContainerMain";
            this.splitContainerMain.Size = new Size(1060, 594);
            this.splitContainerMain.Panel1MinSize = 260;
            this.splitContainerMain.Panel2MinSize = 440;
            this.splitContainerMain.SplitterDistance = 320;
            this.splitContainerMain.SplitterWidth = 5;
            this.splitContainerMain.TabIndex = 1;

            //
            // SOL PANEL (Not Listesi ve Arama) — İç genişlik: 320 - 16 = 304
            //
            this.splitContainerMain.Panel1.Padding = new Padding(8);
            this.splitContainerMain.Panel1.BackColor = Color.FromArgb(245, 247, 250);

            this.pnlSolUst.Dock = DockStyle.Top;
            this.pnlSolUst.Size = new Size(304, 106);

            this.lblArama.Text = "Ara (Başlık / İçerik):";
            this.lblArama.AutoSize = true;
            this.lblArama.Location = new Point(0, 2);
            this.lblArama.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.txtArama.Location = new Point(0, 22);
            this.txtArama.Size = new Size(304, 23);
            this.txtArama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtArama.PlaceholderText = "Notlarda ara...";
            this.txtArama.TextChanged += this.FiltreDegisti;

            this.lblKategoriFiltre.Text = "Kategori Filtresi:";
            this.lblKategoriFiltre.AutoSize = true;
            this.lblKategoriFiltre.Location = new Point(0, 52);
            this.lblKategoriFiltre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKategoriFiltre.Location = new Point(0, 72);
            this.cmbKategoriFiltre.Size = new Size(304, 23);
            this.cmbKategoriFiltre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbKategoriFiltre.SelectedIndexChanged += this.FiltreDegisti;

            this.pnlSolUst.Controls.Add(this.lblArama);
            this.pnlSolUst.Controls.Add(this.txtArama);
            this.pnlSolUst.Controls.Add(this.lblKategoriFiltre);
            this.pnlSolUst.Controls.Add(this.cmbKategoriFiltre);

            this.lstNotlar.Dock = DockStyle.Fill;
            this.lstNotlar.Font = new Font("Segoe UI", 9.5F);
            this.lstNotlar.IntegralHeight = false;
            this.lstNotlar.ItemHeight = 24;
            this.lstNotlar.SelectedIndexChanged += this.LstNotlar_SelectedIndexChanged;

            this.pnlSolAlt.Dock = DockStyle.Bottom;
            this.pnlSolAlt.Size = new Size(304, 44);

            this.btnYeniNot.Text = "+ Yeni Not";
            this.btnYeniNot.Location = new Point(0, 8);
            this.btnYeniNot.Size = new Size(146, 34);
            this.btnYeniNot.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnYeniNot.BackColor = Color.FromArgb(37, 99, 235);
            this.btnYeniNot.ForeColor = Color.White;
            this.btnYeniNot.FlatStyle = FlatStyle.Flat;
            this.btnYeniNot.FlatAppearance.BorderSize = 0;
            this.btnYeniNot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnYeniNot.Cursor = Cursors.Hand;
            this.btnYeniNot.Click += this.BtnYeniNot_Click;

            this.btnSil.Text = "Seçiliyi Sil";
            this.btnSil.Location = new Point(158, 8);
            this.btnSil.Size = new Size(146, 34);
            this.btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSil.BackColor = Color.FromArgb(220, 38, 38);
            this.btnSil.ForeColor = Color.White;
            this.btnSil.FlatStyle = FlatStyle.Flat;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSil.Cursor = Cursors.Hand;
            this.btnSil.Click += this.BtnSil_Click;

            this.pnlSolAlt.Controls.Add(this.btnYeniNot);
            this.pnlSolAlt.Controls.Add(this.btnSil);

            this.splitContainerMain.Panel1.Controls.Add(this.lstNotlar);
            this.splitContainerMain.Panel1.Controls.Add(this.pnlSolUst);
            this.splitContainerMain.Panel1.Controls.Add(this.pnlSolAlt);

            //
            // SAĞ PANEL (Not Düzenleyici) — İç genişlik: 1060 - 320 - 5 - 20 = 715
            //
            this.splitContainerMain.Panel2.Padding = new Padding(10, 8, 10, 8);
            this.splitContainerMain.Panel2.BackColor = Color.White;

            this.pnlSagUst.Dock = DockStyle.Top;
            this.pnlSagUst.Size = new Size(715, 86);

            this.lblBaslik.Text = "Not Başlığı:";
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new Point(0, 4);
            this.lblBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.txtBaslik.Location = new Point(0, 24);
            this.txtBaslik.Size = new Size(495, 27);
            this.txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtBaslik.Font = new Font("Segoe UI", 11F);
            this.txtBaslik.PlaceholderText = "Not başlığını girin...";
            this.txtBaslik.TextChanged += this.EditorMetniDegisti;

            this.lblKategori.Text = "Kategori:";
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new Point(510, 4);
            this.lblKategori.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblKategori.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.cmbKategori.Location = new Point(510, 24);
            this.cmbKategori.Size = new Size(205, 27);
            this.cmbKategori.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbKategori.Font = new Font("Segoe UI", 10F);
            this.cmbKategori.TextChanged += this.EditorMetniDegisti;

            this.lblTarihBilgisi.Text = "Yeni not oluşturuluyor...";
            this.lblTarihBilgisi.AutoSize = true;
            this.lblTarihBilgisi.Location = new Point(0, 58);
            this.lblTarihBilgisi.ForeColor = Color.DimGray;
            this.lblTarihBilgisi.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);

            this.pnlSagUst.Controls.Add(this.lblBaslik);
            this.pnlSagUst.Controls.Add(this.txtBaslik);
            this.pnlSagUst.Controls.Add(this.lblKategori);
            this.pnlSagUst.Controls.Add(this.cmbKategori);
            this.pnlSagUst.Controls.Add(this.lblTarihBilgisi);

            // toolStripFormat (Zengin Metin Araç Çubuğu)
            this.toolStripFormat.Dock = DockStyle.Top;
            this.toolStripFormat.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStripFormat.BackColor = Color.FromArgb(248, 250, 252);
            this.toolStripFormat.Items.AddRange(new ToolStripItem[]
            {
                this.tsbtnKalin,
                this.tsbtnItalik,
                this.tsbtnAltiCizili,
                this.tsSep1,
                this.tslblBoyut,
                this.tscmbYaziBoyutu,
                this.tsSep2,
                this.tsbtnRenk,
                this.tsbtnBicimTemizle
            });

            this.tsbtnKalin.Text = "K";
            this.tsbtnKalin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.tsbtnKalin.ToolTipText = "Kalın (Bold)";
            this.tsbtnKalin.Click += (s, e) => YaziTipiStiliDegistir(FontStyle.Bold);

            this.tsbtnItalik.Text = "İ";
            this.tsbtnItalik.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.tsbtnItalik.ToolTipText = "İtalik (Italic)";
            this.tsbtnItalik.Click += (s, e) => YaziTipiStiliDegistir(FontStyle.Italic);

            this.tsbtnAltiCizili.Text = "A";
            this.tsbtnAltiCizili.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            this.tsbtnAltiCizili.ToolTipText = "Altı Çizili (Underline)";
            this.tsbtnAltiCizili.Click += (s, e) => YaziTipiStiliDegistir(FontStyle.Underline);

            this.tslblBoyut.Text = "Boyut:";

            this.tscmbYaziBoyutu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.tscmbYaziBoyutu.Size = new Size(60, 23);
            this.tscmbYaziBoyutu.Items.AddRange(new object[] { "9", "10", "11", "12", "14", "16", "18", "20", "24" });
            this.tscmbYaziBoyutu.SelectedItem = "11";
            this.tscmbYaziBoyutu.SelectedIndexChanged += this.TscmbYaziBoyutu_SelectedIndexChanged;

            this.tsbtnRenk.Text = "Metin Rengi";
            this.tsbtnRenk.ToolTipText = "Seçili metnin rengini değiştir";
            this.tsbtnRenk.Click += this.TsbtnRenk_Click;

            this.tsbtnBicimTemizle.Text = "Biçimi Temizle";
            this.tsbtnBicimTemizle.ToolTipText = "Seçili metnin biçimlendirmesini sıfırla";
            this.tsbtnBicimTemizle.Click += this.TsbtnBicimTemizle_Click;

            // rtbIcerik
            this.rtbIcerik.Dock = DockStyle.Fill;
            this.rtbIcerik.Font = new Font("Segoe UI", 11F);
            this.rtbIcerik.AcceptsTab = true;
            this.rtbIcerik.BorderStyle = BorderStyle.FixedSingle;
            this.rtbIcerik.TextChanged += this.EditorMetniDegisti;

            // pnlSagAlt
            this.pnlSagAlt.Dock = DockStyle.Bottom;
            this.pnlSagAlt.Size = new Size(715, 46);

            this.btnKaydet.Text = "Notu Kaydet / Güncelle";
            this.btnKaydet.Location = new Point(0, 8);
            this.btnKaydet.Size = new Size(185, 34);
            this.btnKaydet.BackColor = Color.FromArgb(22, 163, 74);
            this.btnKaydet.ForeColor = Color.White;
            this.btnKaydet.FlatStyle = FlatStyle.Flat;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnKaydet.Cursor = Cursors.Hand;
            this.btnKaydet.Click += this.BtnKaydet_Click;

            this.btnTxtDisaAktar.Text = ".txt Olarak Dışa Aktar";
            this.btnTxtDisaAktar.Location = new Point(195, 8);
            this.btnTxtDisaAktar.Size = new Size(165, 34);
            this.btnTxtDisaAktar.BackColor = Color.FromArgb(71, 85, 105);
            this.btnTxtDisaAktar.ForeColor = Color.White;
            this.btnTxtDisaAktar.FlatStyle = FlatStyle.Flat;
            this.btnTxtDisaAktar.FlatAppearance.BorderSize = 0;
            this.btnTxtDisaAktar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTxtDisaAktar.Cursor = Cursors.Hand;
            this.btnTxtDisaAktar.Click += this.BtnTxtDisaAktar_Click;

            this.chkOtomatikKaydet.Text = "Her işlemden sonra otomatik kaydet";
            this.chkOtomatikKaydet.AutoSize = true;
            this.chkOtomatikKaydet.Checked = true;
            this.chkOtomatikKaydet.Location = new Point(375, 16);
            this.chkOtomatikKaydet.Font = new Font("Segoe UI", 9F);
            this.chkOtomatikKaydet.CheckedChanged += this.ChkOtomatikKaydet_CheckedChanged;

            this.pnlSagAlt.Controls.Add(this.btnKaydet);
            this.pnlSagAlt.Controls.Add(this.btnTxtDisaAktar);
            this.pnlSagAlt.Controls.Add(this.chkOtomatikKaydet);

            this.splitContainerMain.Panel2.Controls.Add(this.rtbIcerik);
            this.splitContainerMain.Panel2.Controls.Add(this.toolStripFormat);
            this.splitContainerMain.Panel2.Controls.Add(this.pnlSagUst);
            this.splitContainerMain.Panel2.Controls.Add(this.pnlSagAlt);

            //
            // statusStrip
            //
            this.statusStrip.Dock = DockStyle.Bottom;
            this.statusStrip.Items.AddRange(new ToolStripItem[]
            {
                this.lblDurum,
                this.lblNotSayisi,
                this.lblKarakterSayisi
            });
            this.statusStrip.Location = new Point(0, 618);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new Size(1060, 22);

            this.lblDurum.Spring = true;
            this.lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDurum.Text = "Hazır";

            this.lblNotSayisi.BorderSides = ToolStripStatusLabelBorderSides.Left;
            this.lblNotSayisi.Text = "Toplam: 0 not";

            this.lblKarakterSayisi.BorderSides = ToolStripStatusLabelBorderSides.Left;
            this.lblKarakterSayisi.Text = "0 karakter | 0 kelime";

            //
            // MainForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1060, 640);
            this.MinimumSize = new Size(820, 520);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.statusStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Not Defteri Uygulaması";
            this.Load += this.MainForm_Load;
            this.FormClosing += this.MainForm_FormClosing;

            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            this.splitContainerMain.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainerMain).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.pnlSolUst.ResumeLayout(false);
            this.pnlSolUst.PerformLayout();
            this.pnlSolAlt.ResumeLayout(false);
            this.pnlSagUst.ResumeLayout(false);
            this.pnlSagUst.PerformLayout();
            this.toolStripFormat.ResumeLayout(false);
            this.toolStripFormat.PerformLayout();
            this.pnlSagAlt.ResumeLayout(false);
            this.pnlSagAlt.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
