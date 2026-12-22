using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace OgrenciIsleriOtomasyonu
{
    public partial class Form1 : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private sealed class CiftTamponPanel : Panel
        {
            public CiftTamponPanel()
            {
                this.DoubleBuffered = true;
                this.ResizeRedraw = true;
            }
        }

        private class BolumDagilimItem
        {
            public string BolumAdi { get; set; }
            public int OgrenciSayisi { get; set; }
        }

        // Renk Paleti (Hibrit: Slate Sidebar + Soft Gray Zemin + Beyaz Kart)
        private readonly Color _renkSidebar = Color.FromArgb(30, 41, 59);
        private readonly Color _renkSidebarAktif = Color.FromArgb(37, 99, 235);
        private readonly Color _renkSidebarHover = Color.FromArgb(51, 65, 85);
        private readonly Color _renkZemin = Color.FromArgb(241, 245, 249);
        private readonly Color _renkKart = Color.White;
        private readonly Color _renkKenarlik = Color.FromArgb(226, 232, 240);
        private readonly Color _renkMetinKoyu = Color.FromArgb(15, 23, 42);
        private readonly Color _renkMetinNormal = Color.FromArgb(71, 85, 105);
        private readonly Color _renkMetinSoluk = Color.FromArgb(100, 116, 139);
        private readonly Color _renkBirincil = Color.FromArgb(37, 99, 235);
        private readonly Color _renkBirincilHover = Color.FromArgb(29, 78, 216);
        private readonly Color _renkTeal = Color.FromArgb(13, 148, 136);
        private readonly Color _renkTealHover = Color.FromArgb(15, 118, 110);
        private readonly Color _renkTehlike = Color.FromArgb(220, 38, 38);
        private readonly Color _renkTehlikeHover = Color.FromArgb(185, 28, 28);

        // Durum değişkenleri
        private readonly string _aktifYetkiliAd;
        private int _seciliOgrenciId = 0;
        private int _seciliKayitId = 0;
        private byte[] _seciliFotografBytes = null;
        private bool _filtreYukleniyor = false;
        private bool _notOgrenciYukleniyor = false;
        private Button _aktifNavButon;
        private List<BolumDagilimItem> _bolumDagilimi = new List<BolumDagilimItem>();

        // 4 Sayfa Paneli
        private Panel pnlSayfaDashboard;
        private Panel pnlSayfaOgrenciler;
        private Panel pnlSayfaNotlar;
        private Panel pnlSayfaBolumDers;

        // Dashboard Kontrolleri
        private Label lblKpiOgrenci;
        private Label lblKpiBolum;
        private Label lblKpiDers;
        private Label lblKpiOrtalama;
        private Label lblKpiOrtalamaAlt;
        private CiftTamponPanel pnlGrafik;
        private DataGridView dgvSonOgrenciler;

        // Öğrenci Yönetimi Kontrolleri
        private TextBox txtOgrenciNo;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtTc;
        private ComboBox cmbBolum;
        private NumericUpDown numSinif;
        private PictureBox picOgrenci;
        private Button btnFotoSec;
        private Button btnFotoKaldir;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private TextBox txtArama;
        private ComboBox cmbBolumFiltre;
        private DataGridView dgvOgrenciler;

        // Ders & Notlar Kontrolleri
        private ComboBox cmbNotOgrenci;
        private Label lblNotOzet;
        private ComboBox cmbDers;
        private NumericUpDown numVize;
        private NumericUpDown numFinal;
        private Button btnNotKaydet;
        private Button btnNotSil;
        private Label lblSonuc;
        private DataGridView dgvNotlar;

        // Bölüm & Ders Yönetimi Kontrolleri
        private TextBox txtYeniBolumAdi;
        private DataGridView dgvBolumler;
        private TextBox txtDersKodu;
        private TextBox txtDersAdi;
        private NumericUpDown numDersKredi;
        private ComboBox cmbDersBolum;
        private DataGridView dgvDersler;

        public Form1() : this("Öğrenci İşleri Yetkilisi")
        {
        }

        public Form1(string aktifYetkiliAd)
        {
            _aktifYetkiliAd = string.IsNullOrWhiteSpace(aktifYetkiliAd)
                ? "Öğrenci İşleri Yetkilisi"
                : aktifYetkiliAd.Trim();

            InitializeComponent();
            lblAktifYetkili.Text = _aktifYetkiliAd;
            UstBarVeSidebarAyarla();
            SayfalariOlustur();
            LogoYukle();
        }

        private void LogoYukle()
        {
            lblRozet.Visible = false;
            pnlRozet.BackColor = Color.FromArgb(30, 41, 59);
            pnlRozet.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                int boy = Math.Min(pnlRozet.Width, pnlRozet.Height) - 1;
                using (var yol = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    yol.AddEllipse(0, 0, boy, boy);
                    e.Graphics.FillPath(Brushes.White, yol);
                    e.Graphics.SetClip(yol);
                    e.Graphics.DrawImage(Properties.Resources.logo, new Rectangle(-3, -3, boy + 6, boy + 6));
                    e.Graphics.ResetClip();
                }
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToString("dd.MM.yyyy");

            BolumleriYukle();
            DersleriYukle();
            OgrencileriListele();
            DashboardVerileriniYukle();

            SayfaGoster(pnlSayfaDashboard, btnNavDashboard,
                "Genel Bakış", "Sistem özeti, bölüm dağılımı ve son öğrenci kayıtları");
        }

        #region Arayüz Kurulumu

        private void UstBarVeSidebarAyarla()
        {
            pnlUstBaslik.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(_renkKenarlik, 1))
                {
                    e.Graphics.DrawLine(pen, 0, pnlUstBaslik.Height - 1, pnlUstBaslik.Width, pnlUstBaslik.Height - 1);
                }
            };

            Button[] navButonlari = { btnNavDashboard, btnNavOgrenciler, btnNavNotlar, btnNavBolumDers };
            foreach (Button btn in navButonlari)
            {
                btn.BackColor = _renkSidebar;
                btn.MouseEnter += (s, e) =>
                {
                    if (btn != _aktifNavButon) btn.BackColor = _renkSidebarHover;
                };
                btn.MouseLeave += (s, e) =>
                {
                    if (btn != _aktifNavButon) btn.BackColor = _renkSidebar;
                };
            }

            btnNavDashboard.Click += (s, e) =>
            {
                DashboardVerileriniYukle();
                SayfaGoster(pnlSayfaDashboard, btnNavDashboard,
                    "Genel Bakış", "Sistem özeti, bölüm dağılımı ve son öğrenci kayıtları");
            };

            btnNavOgrenciler.Click += (s, e) =>
            {
                SayfaGoster(pnlSayfaOgrenciler, btnNavOgrenciler,
                    "Öğrenci Yönetimi", "Yeni öğrenci kaydı, düzenleme, arama ve bölüm filtreleme");
            };

            btnNavNotlar.Click += (s, e) =>
            {
                NotOgrenciSeciminiEsitle();
                SayfaGoster(pnlSayfaNotlar, btnNavNotlar,
                    "Ders ve Not İşlemleri", "Öğrenci ders atama, vize/final girişi ve transkript dışa aktarma");
            };

            btnNavBolumDers.Click += (s, e) =>
            {
                BolumVeDersTablolariniYukle();
                SayfaGoster(pnlSayfaBolumDers, btnNavBolumDers,
                    "Bölüm ve Ders Yönetimi", "Akademik bölüm ve müfredat ders tanımlamaları");
            };

            btnCikisYap.MouseEnter += (s, e) => btnCikisYap.BackColor = _renkTehlike;
            btnCikisYap.MouseLeave += (s, e) => btnCikisYap.BackColor = _renkSidebarHover;
            btnCikisYap.Click += (s, e) =>
            {
                var onay = MessageBox.Show("Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
                    "Oturumu Kapat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (onay == DialogResult.Yes)
                {
                    Application.Restart();
                }
            };
        }

        private void SayfaGoster(Panel aktifPanel, Button aktifButon, string baslik, string altBaslik)
        {
            Panel[] sayfalar = { pnlSayfaDashboard, pnlSayfaOgrenciler, pnlSayfaNotlar, pnlSayfaBolumDers };
            foreach (Panel p in sayfalar)
            {
                p.Visible = (p == aktifPanel);
            }

            Button[] navButonlari = { btnNavDashboard, btnNavOgrenciler, btnNavNotlar, btnNavBolumDers };
            foreach (Button btn in navButonlari)
            {
                bool secili = (btn == aktifButon);
                btn.BackColor = secili ? _renkSidebarAktif : _renkSidebar;
                btn.ForeColor = secili ? Color.White : Color.FromArgb(203, 213, 225);
                btn.Font = new Font("Segoe UI", 9.75F, secili ? FontStyle.Bold : FontStyle.Regular);
            }

            _aktifNavButon = aktifButon;
            lblBaslik.Text = baslik;
            lblAltBaslik.Text = altBaslik;
        }

        private void SayfalariOlustur()
        {
            pnlSayfaDashboard = DashboardSayfasiOlustur();
            pnlSayfaOgrenciler = OgrenciSayfasiOlustur();
            pnlSayfaNotlar = NotlarSayfasiOlustur();
            pnlSayfaBolumDers = BolumDersSayfasiOlustur();

            pnlIcerik.Controls.Add(pnlSayfaBolumDers);
            pnlIcerik.Controls.Add(pnlSayfaNotlar);
            pnlIcerik.Controls.Add(pnlSayfaOgrenciler);
            pnlIcerik.Controls.Add(pnlSayfaDashboard);
        }

        private Panel KartOlustur()
        {
            Panel kart = new Panel();
            kart.BackColor = _renkKart;
            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(_renkKenarlik, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, kart.Width - 1, kart.Height - 1);
                }
            };
            return kart;
        }

        private Label EtiketOlustur(string metin, int x, int y)
        {
            return new Label
            {
                Text = metin,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.25F, FontStyle.Bold),
                ForeColor = _renkMetinNormal,
                Location = new Point(x, y)
            };
        }

        private Button ButonOlustur(string metin, Color arkaplan, Color hoverRenk, Color yaziRenk, int genislik, int yukseklik)
        {
            Button btn = new Button
            {
                Text = metin,
                BackColor = arkaplan,
                ForeColor = yaziRenk,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(genislik, yukseklik),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = hoverRenk;
            btn.MouseLeave += (s, e) => btn.BackColor = arkaplan;
            return btn;
        }

        private DataGridView TabloOlustur()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(226, 232, 240),
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgv.RowTemplate.Height = 34;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0),
                SelectionBackColor = Color.FromArgb(30, 41, 59),
                SelectionForeColor = Color.White
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 9.25F),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 58, 138),
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(15, 23, 42),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 58, 138)
            };

            return dgv;
        }

        private void SutunAgirlikAyarla(DataGridView dgv, Dictionary<string, float> agirliklar)
        {
            foreach (var kv in agirliklar)
            {
                if (dgv.Columns.Contains(kv.Key))
                {
                    dgv.Columns[kv.Key].FillWeight = kv.Value;
                }
            }
        }

        private void IpucuAyarla(TextBox txt, string metin)
        {
            if (txt.IsHandleCreated)
            {
                SendMessage(txt.Handle, EM_SETCUEBANNER, IntPtr.Zero, metin);
            }
            else
            {
                txt.HandleCreated += (s, e) => SendMessage(txt.Handle, EM_SETCUEBANNER, IntPtr.Zero, metin);
            }
        }

        #endregion

        #region Sayfa 1: Genel Bakış (Dashboard)

        private Panel DashboardSayfasiOlustur()
        {
            Panel sayfa = new Panel { Dock = DockStyle.Fill, BackColor = _renkZemin };

            TableLayoutPanel tblAlt = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            tblAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tblAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tblAlt.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Sol Kart: Bölüm Dağılım Grafiği
            Panel kartGrafik = KartOlustur();
            kartGrafik.Dock = DockStyle.Fill;
            kartGrafik.Margin = new Padding(0, 0, 10, 0);
            kartGrafik.Padding = new Padding(18);

            pnlGrafik = new CiftTamponPanel { Dock = DockStyle.Fill, BackColor = Color.White };
            pnlGrafik.Paint += PnlGrafik_Paint;

            Label lblGrafikBaslik = new Label
            {
                Text = "Bölümlere Göre Öğrenci Dağılımı",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu
            };

            kartGrafik.Controls.Add(pnlGrafik);
            kartGrafik.Controls.Add(lblGrafikBaslik);

            // Sağ Kart: Hızlı İşlemler + Son Eklenen Öğrenciler
            Panel kartSon = KartOlustur();
            kartSon.Dock = DockStyle.Fill;
            kartSon.Margin = new Padding(10, 0, 0, 0);
            kartSon.Padding = new Padding(18);

            dgvSonOgrenciler = TabloOlustur();

            Label lblSonBaslik = new Label
            {
                Text = "Son Eklenen Öğrenciler",
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu,
                Padding = new Padding(0, 6, 0, 0)
            };

            FlowLayoutPanel pnlHizli = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 8)
            };

            Button btnHizliOgr = ButonOlustur("+ Yeni Öğrenci", _renkBirincil, _renkBirincilHover, Color.White, 134, 34);
            btnHizliOgr.Margin = new Padding(0, 0, 8, 0);
            btnHizliOgr.Click += (s, e) =>
            {
                FormuTemizle();
                btnNavOgrenciler.PerformClick();
                txtAd.Focus();
            };

            Button btnHizliNot = ButonOlustur("Not Girişi", _renkTeal, _renkTealHover, Color.White, 110, 34);
            btnHizliNot.Margin = new Padding(0, 0, 8, 0);
            btnHizliNot.Click += (s, e) => btnNavNotlar.PerformClick();

            Button btnHizliDers = ButonOlustur("Bölüm / Ders", Color.FromArgb(71, 85, 105), Color.FromArgb(51, 65, 85), Color.White, 122, 34);
            btnHizliDers.Click += (s, e) => btnNavBolumDers.PerformClick();

            pnlHizli.Controls.Add(btnHizliOgr);
            pnlHizli.Controls.Add(btnHizliNot);
            pnlHizli.Controls.Add(btnHizliDers);

            kartSon.Controls.Add(dgvSonOgrenciler);
            kartSon.Controls.Add(lblSonBaslik);
            kartSon.Controls.Add(pnlHizli);

            tblAlt.Controls.Add(kartGrafik, 0, 0);
            tblAlt.Controls.Add(kartSon, 1, 0);

            Panel pnlBosluk = new Panel { Dock = DockStyle.Top, Height = 18, BackColor = Color.Transparent };

            TableLayoutPanel tblKpi = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 118,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            for (int i = 0; i < 4; i++)
                tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tblKpi.Controls.Add(KpiKartiOlustur("TOPLAM ÖĞRENCİ", "0", "Kayıtlı aktif öğrenci",
                _renkBirincil, out lblKpiOgrenci, out _, new Padding(0, 0, 10, 0)), 0, 0);
            tblKpi.Controls.Add(KpiKartiOlustur("AKTİF BÖLÜM", "0", "Sistemde tanımlı bölüm",
                Color.FromArgb(79, 70, 229), out lblKpiBolum, out _, new Padding(5, 0, 5, 0)), 1, 0);
            tblKpi.Controls.Add(KpiKartiOlustur("TANIMLI DERS", "0", "Müfredattaki toplam ders",
                _renkTeal, out lblKpiDers, out _, new Padding(5, 0, 5, 0)), 2, 0);
            tblKpi.Controls.Add(KpiKartiOlustur("GENEL ORTALAMA", "—", "Henüz not girişi yok",
                Color.FromArgb(22, 163, 74), out lblKpiOrtalama, out lblKpiOrtalamaAlt, new Padding(10, 0, 0, 0)), 3, 0);

            sayfa.Controls.Add(tblAlt);
            sayfa.Controls.Add(pnlBosluk);
            sayfa.Controls.Add(tblKpi);

            return sayfa;
        }

        private Panel KpiKartiOlustur(string baslik, string deger, string aciklama, Color vurguRenk,
            out Label degerLabel, out Label aciklamaLabel, Padding margin)
        {
            Panel kart = KartOlustur();
            kart.Dock = DockStyle.Fill;
            kart.Margin = margin;

            Panel ustSerit = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = vurguRenk };

            Label lblBaslikKpi = new Label
            {
                Text = baslik,
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = _renkMetinSoluk,
                Location = new Point(18, 16)
            };

            degerLabel = new Label
            {
                Text = deger,
                AutoSize = true,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu,
                Location = new Point(15, 36)
            };

            aciklamaLabel = new Label
            {
                Text = aciklama,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = _renkMetinSoluk,
                Location = new Point(18, 86)
            };

            kart.Controls.Add(aciklamaLabel);
            kart.Controls.Add(degerLabel);
            kart.Controls.Add(lblBaslikKpi);
            kart.Controls.Add(ustSerit);

            return kart;
        }

        private void PnlGrafik_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (_bolumDagilimi == null || _bolumDagilimi.Count == 0)
            {
                using (Font f = new Font("Segoe UI", 9.5F))
                using (SolidBrush b = new SolidBrush(_renkMetinSoluk))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("Henüz bölüm verisi bulunmuyor.", f, b, pnlGrafik.ClientRectangle, sf);
                }
                return;
            }

            int toplam = _bolumDagilimi.Sum(x => x.OgrenciSayisi);
            int maxSayi = Math.Max(1, _bolumDagilimi.Max(x => x.OgrenciSayisi));

            Color[] barRenkleri =
            {
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(13, 148, 136),
                Color.FromArgb(79, 70, 229),
                Color.FromArgb(217, 119, 6),
                Color.FromArgb(225, 29, 72)
            };

            int y = 14;
            int barGenislikMax = Math.Max(80, pnlGrafik.Width - 20);
            int idx = 0;

            using (Font adFont = new Font("Segoe UI", 9.25F, FontStyle.Bold))
            using (Font sayiFont = new Font("Segoe UI", 8.75F))
            using (SolidBrush adFirca = new SolidBrush(_renkMetinKoyu))
            using (SolidBrush sayiFirca = new SolidBrush(_renkMetinSoluk))
            using (SolidBrush zeminBarFirca = new SolidBrush(Color.FromArgb(226, 232, 240)))
            {
                foreach (var item in _bolumDagilimi)
                {
                    if (y + 52 > pnlGrafik.Height) break;

                    double oran = toplam > 0 ? (item.OgrenciSayisi * 100.0 / toplam) : 0;
                    string sagMetin = $"{item.OgrenciSayisi} öğrenci (%{oran:0})";

                    g.DrawString(item.BolumAdi, adFont, adFirca, 4, y);
                    SizeF sagOlcu = g.MeasureString(sagMetin, sayiFont);
                    g.DrawString(sagMetin, sayiFont, sayiFirca, pnlGrafik.Width - sagOlcu.Width - 8, y + 1);

                    Rectangle arkaRect = new Rectangle(4, y + 24, barGenislikMax, 14);
                    g.FillRectangle(zeminBarFirca, arkaRect);

                    if (item.OgrenciSayisi > 0)
                    {
                        int dolguGen = Math.Max(12, (int)(barGenislikMax * ((double)item.OgrenciSayisi / maxSayi)));
                        using (SolidBrush barFirca = new SolidBrush(barRenkleri[idx % barRenkleri.Length]))
                        {
                            g.FillRectangle(barFirca, new Rectangle(4, y + 24, dolguGen, 14));
                        }
                    }

                    y += 58;
                    idx++;
                }
            }

            if (toplam == 0)
            {
                using (Font f = new Font("Segoe UI", 8.75F, FontStyle.Italic))
                using (SolidBrush b = new SolidBrush(_renkMetinSoluk))
                {
                    g.DrawString("Öğrenci ekledikçe bölüm grafiği otomatik güncellenir.", f, b, 4, Math.Min(y + 8, pnlGrafik.Height - 24));
                }
            }
        }

        private void DashboardVerileriniYukle()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM ogrenciler", conn))
                    {
                        int toplamOgr = Convert.ToInt32(cmd.ExecuteScalar());
                        lblKpiOgrenci.Text = toplamOgr.ToString();
                        lblIstatistik.Text = $"Toplam Öğrenci: {toplamOgr}";
                    }

                    using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM bolumler", conn))
                        lblKpiBolum.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();

                    using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM dersler", conn))
                        lblKpiDers.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();

                    using (var cmd = new NpgsqlCommand("SELECT vizenotu, finalnotu FROM kayitlar WHERE vizenotu IS NOT NULL AND finalnotu IS NOT NULL", conn))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        decimal toplamOrt = 0;
                        int kayitSayisi = 0;
                        int gecenSayisi = 0;

                        while (rdr.Read())
                        {
                            decimal v = Convert.ToDecimal(rdr["vizenotu"]);
                            decimal f = Convert.ToDecimal(rdr["finalnotu"]);
                            var hesap = NotHesaplayici.Hesapla(v, f);
                            toplamOrt += hesap.Ortalama;
                            kayitSayisi++;
                            if (hesap.Durum != null && hesap.Durum.IndexOf("Geç", StringComparison.OrdinalIgnoreCase) >= 0)
                                gecenSayisi++;
                        }

                        if (kayitSayisi > 0)
                        {
                            decimal ort = toplamOrt / kayitSayisi;
                            int basariYuzde = (int)Math.Round(gecenSayisi * 100.0 / kayitSayisi);
                            lblKpiOrtalama.Text = ort.ToString("0.0");
                            lblKpiOrtalamaAlt.Text = $"{kayitSayisi} not • %{basariYuzde} geçme oranı";
                        }
                        else
                        {
                            lblKpiOrtalama.Text = "—";
                            lblKpiOrtalamaAlt.Text = "Henüz not girişi yok";
                        }
                    }

                    _bolumDagilimi.Clear();
                    string dagilimSql = @"
                        SELECT b.bolumadi, COUNT(o.ogrenciid) AS sayi
                        FROM bolumler b
                        LEFT JOIN ogrenciler o ON b.bolumid = o.bolumid
                        GROUP BY b.bolumid, b.bolumadi
                        ORDER BY sayi DESC, b.bolumadi";

                    using (var cmd = new NpgsqlCommand(dagilimSql, conn))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            _bolumDagilimi.Add(new BolumDagilimItem
                            {
                                BolumAdi = rdr["bolumadi"].ToString(),
                                OgrenciSayisi = Convert.ToInt32(rdr["sayi"])
                            });
                        }
                    }
                    pnlGrafik.Invalidate();

                    string sonSql = @"
                        SELECT o.ogrencino AS ""Öğrenci No"",
                               o.ad || ' ' || o.soyad AS ""Ad Soyad"",
                               b.bolumadi AS ""Bölüm"",
                               o.sinif AS ""Sınıf""
                        FROM ogrenciler o
                        INNER JOIN bolumler b ON o.bolumid = b.bolumid
                        ORDER BY o.ogrenciid DESC
                        LIMIT 10";

                    using (var da = new NpgsqlDataAdapter(sonSql, conn))
                    {
                        DataTable dtSon = new DataTable();
                        da.Fill(dtSon);
                        dgvSonOgrenciler.DataSource = dtSon;
                        SutunAgirlikAyarla(dgvSonOgrenciler, new Dictionary<string, float>
                        {
                            { "Öğrenci No", 78 },
                            { "Ad Soyad", 125 },
                            { "Bölüm", 175 },
                            { "Sınıf", 52 }
                        });
                    }
                }
            }
            catch
            {
                // Bağlantı kesintisinde arayüzü kilitleme
            }
        }

        #endregion

        #region Sayfa 2: Öğrenci Yönetimi

        private Panel OgrenciSayfasiOlustur()
        {
            Panel sayfa = new Panel { Dock = DockStyle.Fill, BackColor = _renkZemin };

            // Sağ Kart: Arama + Filtre + Tablo
            Panel pnlSagKart = KartOlustur();
            pnlSagKart.Dock = DockStyle.Fill;
            pnlSagKart.Padding = new Padding(18);

            dgvOgrenciler = TabloOlustur();
            dgvOgrenciler.CellClick += dgvOgrenciler_CellClick;
            dgvOgrenciler.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) btnNavNotlar.PerformClick();
            };

            // Çakışmasız esnek araç çubuğu (TableLayoutPanel)
            TableLayoutPanel tblAracCubugu = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 44,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 6)
            };
            tblAracCubugu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tblAracCubugu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tblAracCubugu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
            tblAracCubugu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
            tblAracCubugu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            txtArama = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.75F),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 4, 8, 4)
            };
            IpucuAyarla(txtArama, "Ad, soyad, no veya T.C. ile ara...");
            txtArama.TextChanged += txtArama_TextChanged;

            cmbBolumFiltre = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 4, 8, 4)
            };
            cmbBolumFiltre.SelectedIndexChanged += (s, e) =>
            {
                if (!_filtreYukleniyor) OgrencileriListele(txtArama.Text);
            };

            Button btnNotlaraGit = ButonOlustur("Notları Gör", _renkTeal, _renkTealHover, Color.White, 100, 30);
            btnNotlaraGit.Dock = DockStyle.Fill;
            btnNotlaraGit.Margin = new Padding(0, 3, 8, 3);
            btnNotlaraGit.Click += (s, e) =>
            {
                if (_seciliOgrenciId == 0)
                {
                    MessageBox.Show("Notlarını görüntülemek için önce listeden bir öğrenci seçin.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                btnNavNotlar.PerformClick();
            };

            Button btnCsvOgrenci = ButonOlustur("CSV Aktar", Color.FromArgb(71, 85, 105), Color.FromArgb(51, 65, 85), Color.White, 92, 30);
            btnCsvOgrenci.Dock = DockStyle.Fill;
            btnCsvOgrenci.Margin = new Padding(0, 3, 0, 3);
            btnCsvOgrenci.Click += (s, e) => TabloyuCsvAktar(dgvOgrenciler, "ogrenci_listesi.csv");

            tblAracCubugu.Controls.Add(txtArama, 0, 0);
            tblAracCubugu.Controls.Add(cmbBolumFiltre, 1, 0);
            tblAracCubugu.Controls.Add(btnNotlaraGit, 2, 0);
            tblAracCubugu.Controls.Add(btnCsvOgrenci, 3, 0);

            Label lblTabloBaslik = new Label
            {
                Text = "Kayıtlı Öğrenciler  (Notlar için satıra çift tıklayabilirsiniz)",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu
            };

            pnlSagKart.Controls.Add(dgvOgrenciler);
            pnlSagKart.Controls.Add(tblAracCubugu);
            pnlSagKart.Controls.Add(lblTabloBaslik);

            Panel pnlBosluk = new Panel { Dock = DockStyle.Left, Width = 18, BackColor = Color.Transparent };

            // Sol Kart: Öğrenci Formu
            Panel pnlSolKart = KartOlustur();
            pnlSolKart.Dock = DockStyle.Left;
            pnlSolKart.Width = 336;
            pnlSolKart.AutoScroll = true;

            Label lblFormBaslik = new Label
            {
                Text = "Öğrenci Bilgileri",
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu,
                Location = new Point(18, 16)
            };

            picOgrenci = new PictureBox
            {
                BackColor = Color.FromArgb(241, 245, 249),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(18, 50),
                Size = new Size(92, 92),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            btnFotoSec = ButonOlustur("Fotoğraf Seç", Color.FromArgb(226, 232, 240), Color.FromArgb(203, 213, 225), _renkMetinKoyu, 190, 36);
            btnFotoSec.Location = new Point(124, 54);
            btnFotoSec.Click += btnFotoSec_Click;

            btnFotoKaldir = ButonOlustur("Fotoğrafı Kaldır", Color.FromArgb(248, 250, 252), Color.FromArgb(241, 245, 249), _renkMetinSoluk, 190, 34);
            btnFotoKaldir.Location = new Point(124, 98);
            btnFotoKaldir.FlatAppearance.BorderSize = 1;
            btnFotoKaldir.FlatAppearance.BorderColor = _renkKenarlik;
            btnFotoKaldir.Click += btnFotoKaldir_Click;

            int x = 18;
            int w = 296;

            Label lAd = EtiketOlustur("ÖĞRENCİ ADI", x, 156);
            txtAd = new TextBox { Location = new Point(x, 175), Size = new Size(w, 26), Font = new Font("Segoe UI", 10F), BorderStyle = BorderStyle.FixedSingle };

            Label lSoyad = EtiketOlustur("ÖĞRENCİ SOYADI", x, 210);
            txtSoyad = new TextBox { Location = new Point(x, 229), Size = new Size(w, 26), Font = new Font("Segoe UI", 10F), BorderStyle = BorderStyle.FixedSingle };

            Label lNo = EtiketOlustur("ÖĞRENCİ NUMARASI", x, 264);
            txtOgrenciNo = new TextBox { Location = new Point(x, 283), Size = new Size(w, 26), Font = new Font("Segoe UI", 10F), BorderStyle = BorderStyle.FixedSingle };

            Label lTc = EtiketOlustur("T.C. KİMLİK NUMARASI (11 HANE)", x, 318);
            txtTc = new TextBox { Location = new Point(x, 337), Size = new Size(w, 26), Font = new Font("Segoe UI", 10F), MaxLength = 11, BorderStyle = BorderStyle.FixedSingle };

            Label lBolum = EtiketOlustur("BÖLÜM", x, 372);
            cmbBolum = new ComboBox { Location = new Point(x, 391), Size = new Size(w, 27), Font = new Font("Segoe UI", 9.75F), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lSinif = EtiketOlustur("SINIF (1 - 6)", x, 428);
            numSinif = new NumericUpDown { Location = new Point(x, 447), Size = new Size(w, 26), Font = new Font("Segoe UI", 10F), Minimum = 1, Maximum = 6, Value = 1 };

            btnEkle = ButonOlustur("Kaydet", _renkBirincil, _renkBirincilHover, Color.White, 144, 38);
            btnEkle.Location = new Point(x, 492);
            btnEkle.Click += btnEkle_Click;

            btnGuncelle = ButonOlustur("Güncelle", _renkTeal, _renkTealHover, Color.White, 144, 38);
            btnGuncelle.Location = new Point(x + 152, 492);
            btnGuncelle.Click += btnGuncelle_Click;

            btnSil = ButonOlustur("Sil", _renkTehlike, _renkTehlikeHover, Color.White, 144, 36);
            btnSil.Location = new Point(x, 540);
            btnSil.Click += btnSil_Click;

            btnTemizle = ButonOlustur("Temizle", Color.FromArgb(226, 232, 240), Color.FromArgb(203, 213, 225), _renkMetinKoyu, 144, 36);
            btnTemizle.Location = new Point(x + 152, 540);
            btnTemizle.Click += btnTemizle_Click;

            pnlSolKart.Controls.AddRange(new Control[]
            {
                lblFormBaslik, picOgrenci, btnFotoSec, btnFotoKaldir,
                lAd, txtAd, lSoyad, txtSoyad, lNo, txtOgrenciNo,
                lTc, txtTc, lBolum, cmbBolum, lSinif, numSinif,
                btnEkle, btnGuncelle, btnSil, btnTemizle
            });

            sayfa.Controls.Add(pnlSagKart);
            sayfa.Controls.Add(pnlBosluk);
            sayfa.Controls.Add(pnlSolKart);

            return sayfa;
        }

        #endregion

        #region Sayfa 3: Ders ve Not İşlemleri

        private Panel NotlarSayfasiOlustur()
        {
            Panel sayfa = new Panel { Dock = DockStyle.Fill, BackColor = _renkZemin };

            Panel pnlGovde = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            Panel pnlSagKart = KartOlustur();
            pnlSagKart.Dock = DockStyle.Fill;
            pnlSagKart.Padding = new Padding(18);

            dgvNotlar = TabloOlustur();
            dgvNotlar.CellFormatting += DgvNotlar_CellFormatting;
            dgvNotlar.CellClick += DgvNotlar_CellClick;

            Label lblNotTabloBaslik = new Label
            {
                Text = "Öğrencinin Ders ve Not Listesi",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu
            };

            pnlSagKart.Controls.Add(dgvNotlar);
            pnlSagKart.Controls.Add(lblNotTabloBaslik);

            Panel pnlBosluk = new Panel { Dock = DockStyle.Left, Width = 18, BackColor = Color.Transparent };

            Panel pnlSolKart = KartOlustur();
            pnlSolKart.Dock = DockStyle.Left;
            pnlSolKart.Width = 336;

            int x = 18;
            int w = 296;

            Label lblNotFormBaslik = new Label
            {
                Text = "Ders Atama ve Not Girişi",
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu,
                Location = new Point(x, 18)
            };

            Label lDers = EtiketOlustur("DERS SEÇİMİ", x, 62);
            cmbDers = new ComboBox { Location = new Point(x, 82), Size = new Size(w, 27), Font = new Font("Segoe UI", 9.75F), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lVize = EtiketOlustur("VİZE NOTU (0 - 100)", x, 126);
            numVize = new NumericUpDown { Location = new Point(x, 146), Size = new Size(w, 26), Font = new Font("Segoe UI", 10F), Minimum = 0, Maximum = 100, DecimalPlaces = 2 };

            Label lFinal = EtiketOlustur("FİNAL NOTU (0 - 100)", x, 190);
            numFinal = new NumericUpDown { Location = new Point(x, 210), Size = new Size(w, 26), Font = new Font("Segoe UI", 10F), Minimum = 0, Maximum = 100, DecimalPlaces = 2 };

            btnNotKaydet = ButonOlustur("Derse Kaydet / Notu Güncelle", _renkBirincil, _renkBirincilHover, Color.White, w, 40);
            btnNotKaydet.Location = new Point(x, 260);
            btnNotKaydet.Click += btnNotKaydet_Click;

            btnNotSil = ButonOlustur("Seçili Ders Kaydını Sil", _renkTehlike, _renkTehlikeHover, Color.White, w, 36);
            btnNotSil.Location = new Point(x, 310);
            btnNotSil.Click += btnNotSil_Click;

            Panel pnlSonucKutu = new Panel
            {
                BackColor = Color.FromArgb(248, 250, 252),
                Location = new Point(x, 368),
                Size = new Size(w, 94),
                Padding = new Padding(12)
            };
            pnlSonucKutu.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(_renkKenarlik, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlSonucKutu.Width - 1, pnlSonucKutu.Height - 1);
            };

            Label lblSonucBaslik = new Label
            {
                Text = "SON HESAPLAMA",
                AutoSize = true,
                Font = new Font("Segoe UI", 7.75F, FontStyle.Bold),
                ForeColor = _renkMetinSoluk,
                Location = new Point(12, 10)
            };

            lblSonuc = new Label
            {
                Text = "Not kaydettiğinizde ortalama ve harf notu burada görünür.",
                Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu,
                Location = new Point(12, 32),
                Size = new Size(w - 24, 52)
            };

            pnlSonucKutu.Controls.Add(lblSonucBaslik);
            pnlSonucKutu.Controls.Add(lblSonuc);

            pnlSolKart.Controls.AddRange(new Control[]
            {
                lblNotFormBaslik, lDers, cmbDers, lVize, numVize,
                lFinal, numFinal, btnNotKaydet, btnNotSil, pnlSonucKutu
            });

            pnlGovde.Controls.Add(pnlSagKart);
            pnlGovde.Controls.Add(pnlBosluk);
            pnlGovde.Controls.Add(pnlSolKart);

            Panel pnlUstBosluk = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };

            // Üst Öğrenci Seçici Kartı
            Panel pnlUstKart = KartOlustur();
            pnlUstKart.Size = new Size(988, 70);
            pnlUstKart.Dock = DockStyle.Top;

            Label lblSec = EtiketOlustur("SEÇİLİ ÖĞRENCİ", 18, 12);

            cmbNotOgrenci = new ComboBox
            {
                Location = new Point(18, 30),
                Size = new Size(275, 27),
                Font = new Font("Segoe UI", 9.75F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbNotOgrenci.SelectedIndexChanged += (s, e) =>
            {
                if (_notOgrenciYukleniyor) return;
                if (cmbNotOgrenci.SelectedValue != null && int.TryParse(cmbNotOgrenci.SelectedValue.ToString(), out int oid))
                {
                    _seciliOgrenciId = oid;
                    _seciliKayitId = 0;
                    OgrenciNotlariniListele(_seciliOgrenciId);
                }
            };

            lblNotOzet = new Label
            {
                Text = "Kayıtlı Ders: 0  |  Toplam Kredi: 0  |  Ortalama: —",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                ForeColor = _renkMetinNormal,
                Location = new Point(308, 34)
            };

            Button btnTranskriptPdf = ButonOlustur("Yazdır / PDF", _renkBirincil, _renkBirincilHover, Color.White, 118, 34);
            btnTranskriptPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTranskriptPdf.Location = new Point(pnlUstKart.Width - 252, 18);
            btnTranskriptPdf.Click += (s, e) => TranskriptOnizleVeYazdir();

            Button btnCsvTranskript = ButonOlustur("CSV Aktar", Color.FromArgb(71, 85, 105), Color.FromArgb(51, 65, 85), Color.White, 108, 34);
            btnCsvTranskript.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCsvTranskript.Location = new Point(pnlUstKart.Width - 126, 18);
            btnCsvTranskript.Click += (s, e) => TabloyuCsvAktar(dgvNotlar, "ogrenci_transkript.csv");

            pnlUstKart.Controls.Add(lblSec);
            pnlUstKart.Controls.Add(cmbNotOgrenci);
            pnlUstKart.Controls.Add(lblNotOzet);
            pnlUstKart.Controls.Add(btnTranskriptPdf);
            pnlUstKart.Controls.Add(btnCsvTranskript);

            sayfa.Controls.Add(pnlGovde);
            sayfa.Controls.Add(pnlUstBosluk);
            sayfa.Controls.Add(pnlUstKart);

            return sayfa;
        }

        private void DgvNotlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvNotlar.Columns[e.ColumnIndex].Name == "durum" && e.Value != null)
            {
                string metin = e.Value.ToString();
                if (metin.IndexOf("Geç", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                    e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(187, 247, 208);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(20, 83, 45);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (metin.IndexOf("Kal", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(127, 29, 29);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
        }

        private void DgvNotlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvNotlar.Rows[e.RowIndex];

            if (row.Cells["kayitid"].Value != null && row.Cells["kayitid"].Value != DBNull.Value)
                _seciliKayitId = Convert.ToInt32(row.Cells["kayitid"].Value);

            if (row.Cells["dersid"].Value != null && row.Cells["dersid"].Value != DBNull.Value)
                cmbDers.SelectedValue = Convert.ToInt32(row.Cells["dersid"].Value);

            if (row.Cells["vizenotu"].Value != null && row.Cells["vizenotu"].Value != DBNull.Value)
                numVize.Value = Math.Min(100, Math.Max(0, Convert.ToDecimal(row.Cells["vizenotu"].Value)));

            if (row.Cells["finalnotu"].Value != null && row.Cells["finalnotu"].Value != DBNull.Value)
                numFinal.Value = Math.Min(100, Math.Max(0, Convert.ToDecimal(row.Cells["finalnotu"].Value)));
        }

        #endregion

        #region Sayfa 4: Bölüm & Ders Yönetimi

        private Panel BolumDersSayfasiOlustur()
        {
            Panel sayfa = new Panel { Dock = DockStyle.Fill, BackColor = _renkZemin };

            TableLayoutPanel tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Sol Kart: Bölüm Yönetimi
            Panel kartBolum = KartOlustur();
            kartBolum.Dock = DockStyle.Fill;
            kartBolum.Margin = new Padding(0, 0, 10, 0);
            kartBolum.Padding = new Padding(18);

            dgvBolumler = TabloOlustur();

            Panel pnlBolumForm = new Panel { Dock = DockStyle.Top, Height = 104 };

            Panel pnlBolumButonlar = new Panel { Dock = DockStyle.Top, Height = 44 };
            Button btnBolumEkle = ButonOlustur("Bölüm Ekle", _renkBirincil, _renkBirincilHover, Color.White, 120, 32);
            btnBolumEkle.Location = new Point(0, 8);
            btnBolumEkle.Click += BtnBolumEkle_Click;

            Button btnBolumSil = ButonOlustur("Seçiliyi Sil", _renkTehlike, _renkTehlikeHover, Color.White, 110, 32);
            btnBolumSil.Location = new Point(128, 8);
            btnBolumSil.Click += BtnBolumSil_Click;

            pnlBolumButonlar.Controls.Add(btnBolumEkle);
            pnlBolumButonlar.Controls.Add(btnBolumSil);

            txtYeniBolumAdi = new TextBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 9.75F),
                BorderStyle = BorderStyle.FixedSingle
            };
            IpucuAyarla(txtYeniBolumAdi, "Yeni bölüm adı yazın (örn. Yazılım Mühendisliği)");

            Label lblBolumBaslik = new Label
            {
                Text = "Bölüm Yönetimi",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu
            };

            pnlBolumForm.Controls.Add(pnlBolumButonlar);
            pnlBolumForm.Controls.Add(txtYeniBolumAdi);
            pnlBolumForm.Controls.Add(lblBolumBaslik);

            kartBolum.Controls.Add(dgvBolumler);
            kartBolum.Controls.Add(pnlBolumForm);

            // Sağ Kart: Ders Yönetimi
            Panel kartDers = KartOlustur();
            kartDers.Dock = DockStyle.Fill;
            kartDers.Margin = new Padding(10, 0, 0, 0);
            kartDers.Padding = new Padding(18);

            dgvDersler = TabloOlustur();

            Panel pnlDersForm = new Panel { Dock = DockStyle.Top, Height = 148 };

            Panel pnlDersButonlar = new Panel { Dock = DockStyle.Top, Height = 44 };
            Button btnDersEkle = ButonOlustur("Ders Ekle", _renkBirincil, _renkBirincilHover, Color.White, 120, 32);
            btnDersEkle.Location = new Point(0, 6);
            btnDersEkle.Click += BtnDersEkle_Click;

            Button btnDersSil = ButonOlustur("Seçiliyi Sil", _renkTehlike, _renkTehlikeHover, Color.White, 110, 32);
            btnDersSil.Location = new Point(128, 6);
            btnDersSil.Click += BtnDersSil_Click;

            pnlDersButonlar.Controls.Add(btnDersEkle);
            pnlDersButonlar.Controls.Add(btnDersSil);

            TableLayoutPanel tblDersSatir2 = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 36,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            tblDersSatir2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDersSatir2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
            tblDersSatir2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 74F));
            tblDersSatir2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            cmbDersBolum = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 4, 8, 2)
            };

            Label lblKredi = new Label
            {
                Text = "Kredi:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _renkMetinNormal,
                Margin = new Padding(0, 2, 4, 2)
            };

            numDersKredi = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.75F),
                Minimum = 1,
                Maximum = 15,
                Value = 3,
                Margin = new Padding(0, 4, 0, 2)
            };

            tblDersSatir2.Controls.Add(cmbDersBolum, 0, 0);
            tblDersSatir2.Controls.Add(lblKredi, 1, 0);
            tblDersSatir2.Controls.Add(numDersKredi, 2, 0);

            TableLayoutPanel tblDersSatir1 = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 34,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            tblDersSatir1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122F));
            tblDersSatir1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDersSatir1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            txtDersKodu = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.75F),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 2, 8, 2)
            };
            IpucuAyarla(txtDersKodu, "Kod (BIL201)");

            txtDersAdi = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.75F),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 2, 0, 2)
            };
            IpucuAyarla(txtDersAdi, "Ders adı (örn. Veri Yapıları)");

            tblDersSatir1.Controls.Add(txtDersKodu, 0, 0);
            tblDersSatir1.Controls.Add(txtDersAdi, 1, 0);

            Label lblDersBaslik = new Label
            {
                Text = "Ders Yönetimi",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _renkMetinKoyu
            };

            pnlDersForm.Controls.Add(pnlDersButonlar);
            pnlDersForm.Controls.Add(tblDersSatir2);
            pnlDersForm.Controls.Add(tblDersSatir1);
            pnlDersForm.Controls.Add(lblDersBaslik);

            kartDers.Controls.Add(dgvDersler);
            kartDers.Controls.Add(pnlDersForm);

            tbl.Controls.Add(kartBolum, 0, 0);
            tbl.Controls.Add(kartDers, 1, 0);

            sayfa.Controls.Add(tbl);
            return sayfa;
        }

        private void BolumVeDersTablolariniYukle()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    string sqlBolum = @"
                        SELECT b.bolumid, b.bolumadi AS ""Bölüm Adı"", COUNT(o.ogrenciid) AS ""Öğrenci""
                        FROM bolumler b
                        LEFT JOIN ogrenciler o ON b.bolumid = o.bolumid
                        GROUP BY b.bolumid, b.bolumadi
                        ORDER BY b.bolumadi";

                    using (var da = new NpgsqlDataAdapter(sqlBolum, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvBolumler.DataSource = dt;
                        if (dgvBolumler.Columns["bolumid"] != null)
                            dgvBolumler.Columns["bolumid"].Visible = false;

                        SutunAgirlikAyarla(dgvBolumler, new Dictionary<string, float>
                        {
                            { "Bölüm Adı", 260 },
                            { "Öğrenci", 70 }
                        });
                    }

                    string sqlDers = @"
                        SELECT d.dersid, d.derskodu AS ""Ders Kodu"", d.dersadi AS ""Ders Adı"",
                               d.kredi AS ""Kredi"", b.bolumadi AS ""Bölüm""
                        FROM dersler d
                        INNER JOIN bolumler b ON d.bolumid = b.bolumid
                        ORDER BY d.derskodu";

                    using (var da = new NpgsqlDataAdapter(sqlDers, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvDersler.DataSource = dt;
                        if (dgvDersler.Columns["dersid"] != null)
                            dgvDersler.Columns["dersid"].Visible = false;

                        SutunAgirlikAyarla(dgvDersler, new Dictionary<string, float>
                        {
                            { "Ders Kodu", 82 },
                            { "Ders Adı", 180 },
                            { "Kredi", 55 },
                            { "Bölüm", 165 }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBolumEkle_Click(object sender, EventArgs e)
        {
            string ad = txtYeniBolumAdi.Text.Trim();
            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Lütfen bir bölüm adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("INSERT INTO bolumler (bolumadi) VALUES (@ad)", conn))
                {
                    cmd.Parameters.AddWithValue("@ad", ad);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                txtYeniBolumAdi.Clear();
                BolumleriYukle();
                BolumVeDersTablolariniYukle();
                DashboardVerileriniYukle();
                MessageBox.Show("Bölüm eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu bölüm adı zaten kayıtlı.", "Tekrarlanan Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBolumSil_Click(object sender, EventArgs e)
        {
            if (dgvBolumler.CurrentRow == null)
            {
                MessageBox.Show("Silmek için listeden bir bölüm seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bolumId = Convert.ToInt32(dgvBolumler.CurrentRow.Cells["bolumid"].Value);
            string bolumAdi = dgvBolumler.CurrentRow.Cells["Bölüm Adı"].Value?.ToString();

            var onay = MessageBox.Show($"\"{bolumAdi}\" bölümünü silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("DELETE FROM bolumler WHERE bolumid = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", bolumId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                BolumleriYukle();
                BolumVeDersTablolariniYukle();
                DashboardVerileriniYukle();
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Bu bölüme bağlı öğrenci veya ders bulunduğu için silinemez.",
                    "Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDersEkle_Click(object sender, EventArgs e)
        {
            string kod = txtDersKodu.Text.Trim().ToUpper();
            string ad = txtDersAdi.Text.Trim();

            if (string.IsNullOrWhiteSpace(kod) || string.IsNullOrWhiteSpace(ad) || cmbDersBolum.SelectedValue == null)
            {
                MessageBox.Show("Ders kodu, ders adı ve bölüm alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "INSERT INTO dersler (derskodu, dersadi, kredi, bolumid) VALUES (@kod, @ad, @kredi, @bolum)", conn))
                {
                    cmd.Parameters.AddWithValue("@kod", kod);
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@kredi", (int)numDersKredi.Value);
                    cmd.Parameters.AddWithValue("@bolum", Convert.ToInt32(cmbDersBolum.SelectedValue));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                txtDersKodu.Clear();
                txtDersAdi.Clear();
                numDersKredi.Value = 3;
                DersleriYukle();
                BolumVeDersTablolariniYukle();
                DashboardVerileriniYukle();
                MessageBox.Show("Ders eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu ders kodu zaten kayıtlı.", "Tekrarlanan Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDersSil_Click(object sender, EventArgs e)
        {
            if (dgvDersler.CurrentRow == null)
            {
                MessageBox.Show("Silmek için listeden bir ders seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int dersId = Convert.ToInt32(dgvDersler.CurrentRow.Cells["dersid"].Value);
            string dersAdi = dgvDersler.CurrentRow.Cells["Ders Adı"].Value?.ToString();

            var onay = MessageBox.Show($"\"{dersAdi}\" dersini silmek istiyor musunuz?\n(Bu derse ait öğrenci not kayıtları da silinir.)",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("DELETE FROM dersler WHERE dersid = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", dersId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                DersleriYukle();
                BolumVeDersTablolariniYukle();
                DashboardVerileriniYukle();
                if (_seciliOgrenciId > 0) OgrenciNotlariniListele(_seciliOgrenciId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Veritabanı ve İş Mantığı

        private void BolumleriYukle()
        {
            _filtreYukleniyor = true;
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var da = new NpgsqlDataAdapter("SELECT bolumid, bolumadi FROM bolumler ORDER BY bolumadi", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbBolum.DataSource = dt.Copy();
                    cmbBolum.DisplayMember = "bolumadi";
                    cmbBolum.ValueMember = "bolumid";

                    cmbDersBolum.DataSource = dt.Copy();
                    cmbDersBolum.DisplayMember = "bolumadi";
                    cmbDersBolum.ValueMember = "bolumid";

                    DataTable dtFiltre = dt.Copy();
                    DataRow tumRow = dtFiltre.NewRow();
                    tumRow["bolumid"] = 0;
                    tumRow["bolumadi"] = "Tüm Bölümler";
                    dtFiltre.Rows.InsertAt(tumRow, 0);

                    cmbBolumFiltre.DataSource = dtFiltre;
                    cmbBolumFiltre.DisplayMember = "bolumadi";
                    cmbBolumFiltre.ValueMember = "bolumid";
                }
            }
            finally
            {
                _filtreYukleniyor = false;
            }
        }

        private void DersleriYukle()
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var da = new NpgsqlDataAdapter("SELECT dersid, derskodu || ' - ' || dersadi AS ders_bilgi FROM dersler ORDER BY derskodu", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbDers.DataSource = dt;
                cmbDers.DisplayMember = "ders_bilgi";
                cmbDers.ValueMember = "dersid";
            }
        }

        private void OgrencileriListele(string arama = "")
        {
            int seciliBolumFiltre = 0;
            if (cmbBolumFiltre.SelectedValue != null)
                int.TryParse(cmbBolumFiltre.SelectedValue.ToString(), out seciliBolumFiltre);

            string sql = @"
                SELECT o.ogrenciid, o.ogrencino, o.ad, o.soyad, o.tckimlikno,
                       b.bolumadi, o.bolumid, o.sinif, o.fotograf
                FROM ogrenciler o
                INNER JOIN bolumler b ON o.bolumid = b.bolumid
                WHERE (@arama = '' OR o.ogrencino ILIKE @pattern OR o.ad ILIKE @pattern OR o.soyad ILIKE @pattern OR o.tckimlikno ILIKE @pattern)
                  AND (@bolumId = 0 OR o.bolumid = @bolumId)
                ORDER BY o.ogrencino";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@arama", arama.Trim());
                cmd.Parameters.AddWithValue("@pattern", "%" + arama.Trim() + "%");
                cmd.Parameters.AddWithValue("@bolumId", seciliBolumFiltre);

                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvOgrenciler.DataSource = dt;
                }

                if (dgvOgrenciler.Columns["ogrenciid"] != null) dgvOgrenciler.Columns["ogrenciid"].Visible = false;
                if (dgvOgrenciler.Columns["bolumid"] != null) dgvOgrenciler.Columns["bolumid"].Visible = false;
                if (dgvOgrenciler.Columns["fotograf"] != null) dgvOgrenciler.Columns["fotograf"].Visible = false;

                if (dgvOgrenciler.Columns["ogrencino"] != null) dgvOgrenciler.Columns["ogrencino"].HeaderText = "Öğrenci No";
                if (dgvOgrenciler.Columns["ad"] != null) dgvOgrenciler.Columns["ad"].HeaderText = "Ad";
                if (dgvOgrenciler.Columns["soyad"] != null) dgvOgrenciler.Columns["soyad"].HeaderText = "Soyad";
                if (dgvOgrenciler.Columns["tckimlikno"] != null) dgvOgrenciler.Columns["tckimlikno"].HeaderText = "T.C. Kimlik No";
                if (dgvOgrenciler.Columns["bolumadi"] != null) dgvOgrenciler.Columns["bolumadi"].HeaderText = "Bölüm";
                if (dgvOgrenciler.Columns["sinif"] != null) dgvOgrenciler.Columns["sinif"].HeaderText = "Sınıf";

                SutunAgirlikAyarla(dgvOgrenciler, new Dictionary<string, float>
                {
                    { "ogrencino", 82 },
                    { "ad", 88 },
                    { "soyad", 88 },
                    { "tckimlikno", 122 },
                    { "bolumadi", 168 },
                    { "sinif", 52 }
                });
            }

            NotOgrenciListesiniYukle();
        }

        private void NotOgrenciListesiniYukle()
        {
            _notOgrenciYukleniyor = true;
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var da = new NpgsqlDataAdapter(
                    "SELECT ogrenciid, ogrencino || ' - ' || ad || ' ' || soyad AS ogrenci_bilgi FROM ogrenciler ORDER BY ogrencino", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbNotOgrenci.DataSource = dt;
                    cmbNotOgrenci.DisplayMember = "ogrenci_bilgi";
                    cmbNotOgrenci.ValueMember = "ogrenciid";

                    if (_seciliOgrenciId > 0)
                    {
                        cmbNotOgrenci.SelectedValue = _seciliOgrenciId;
                    }
                    else if (dt.Rows.Count > 0)
                    {
                        cmbNotOgrenci.SelectedIndex = 0;
                    }
                }
            }
            finally
            {
                _notOgrenciYukleniyor = false;
            }
        }

        private void NotOgrenciSeciminiEsitle()
        {
            if (_seciliOgrenciId > 0)
            {
                _notOgrenciYukleniyor = true;
                cmbNotOgrenci.SelectedValue = _seciliOgrenciId;
                _notOgrenciYukleniyor = false;
                OgrenciNotlariniListele(_seciliOgrenciId);
            }
            else if (cmbNotOgrenci.SelectedValue != null && int.TryParse(cmbNotOgrenci.SelectedValue.ToString(), out int ilkId))
            {
                _seciliOgrenciId = ilkId;
                OgrenciNotlariniListele(_seciliOgrenciId);
            }
            else
            {
                dgvNotlar.DataSource = null;
                lblNotOzet.Text = "Kayıtlı öğrenci bulunmuyor.";
            }
        }

        private void OgrenciNotlariniListele(int ogrenciId)
        {
            string sql = @"
                SELECT k.kayitid, k.dersid, d.derskodu, d.dersadi, d.kredi, k.vizenotu, k.finalnotu
                FROM kayitlar k
                INNER JOIN dersler d ON k.dersid = d.dersid
                WHERE k.ogrenciid = @oid
                ORDER BY d.derskodu";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@oid", ogrenciId);

                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("kayitid", typeof(int));
                    dt.Columns.Add("dersid", typeof(int));
                    dt.Columns.Add("derskodu", typeof(string));
                    dt.Columns.Add("dersadi", typeof(string));
                    dt.Columns.Add("kredi", typeof(int));
                    dt.Columns.Add("vizenotu", typeof(decimal));
                    dt.Columns.Add("finalnotu", typeof(decimal));
                    dt.Columns.Add("ortalama", typeof(decimal));
                    dt.Columns.Add("harf_notu", typeof(string));
                    dt.Columns.Add("durum", typeof(string));

                    DataTable raw = new DataTable();
                    da.Fill(raw);

                    int toplamKredi = 0;
                    decimal toplamOrt = 0;
                    int notluDersSayisi = 0;

                    foreach (DataRow r in raw.Rows)
                    {
                        var newRow = dt.NewRow();
                        newRow["kayitid"] = r["kayitid"];
                        newRow["dersid"] = r["dersid"];
                        newRow["derskodu"] = r["derskodu"];
                        newRow["dersadi"] = r["dersadi"];
                        int kredi = Convert.ToInt32(r["kredi"]);
                        newRow["kredi"] = kredi;
                        toplamKredi += kredi;

                        if (r["vizenotu"] != DBNull.Value && r["finalnotu"] != DBNull.Value)
                        {
                            decimal v = Convert.ToDecimal(r["vizenotu"]);
                            decimal f = Convert.ToDecimal(r["finalnotu"]);
                            var hesap = NotHesaplayici.Hesapla(v, f);

                            newRow["vizenotu"] = v;
                            newRow["finalnotu"] = f;
                            newRow["ortalama"] = hesap.Ortalama;
                            newRow["harf_notu"] = hesap.HarfNotu;
                            newRow["durum"] = hesap.Durum;

                            toplamOrt += hesap.Ortalama;
                            notluDersSayisi++;
                        }
                        else
                        {
                            newRow["durum"] = "Not Girilmedi";
                        }

                        dt.Rows.Add(newRow);
                    }

                    dgvNotlar.DataSource = dt;

                    if (dgvNotlar.Columns["kayitid"] != null) dgvNotlar.Columns["kayitid"].Visible = false;
                    if (dgvNotlar.Columns["dersid"] != null) dgvNotlar.Columns["dersid"].Visible = false;
                    if (dgvNotlar.Columns["derskodu"] != null) dgvNotlar.Columns["derskodu"].HeaderText = "Kod";
                    if (dgvNotlar.Columns["dersadi"] != null) dgvNotlar.Columns["dersadi"].HeaderText = "Ders Adı";
                    if (dgvNotlar.Columns["kredi"] != null) dgvNotlar.Columns["kredi"].HeaderText = "Kredi";
                    if (dgvNotlar.Columns["vizenotu"] != null) dgvNotlar.Columns["vizenotu"].HeaderText = "Vize";
                    if (dgvNotlar.Columns["finalnotu"] != null) dgvNotlar.Columns["finalnotu"].HeaderText = "Final";
                    if (dgvNotlar.Columns["ortalama"] != null) dgvNotlar.Columns["ortalama"].HeaderText = "Ortalama";
                    if (dgvNotlar.Columns["harf_notu"] != null) dgvNotlar.Columns["harf_notu"].HeaderText = "Harf";
                    if (dgvNotlar.Columns["durum"] != null) dgvNotlar.Columns["durum"].HeaderText = "Durum";

                    SutunAgirlikAyarla(dgvNotlar, new Dictionary<string, float>
                    {
                        { "derskodu", 74 },
                        { "dersadi", 195 },
                        { "kredi", 56 },
                        { "vizenotu", 66 },
                        { "finalnotu", 66 },
                        { "ortalama", 84 },
                        { "harf_notu", 54 },
                        { "durum", 85 }
                    });

                    string ortMetin = notluDersSayisi > 0 ? (toplamOrt / notluDersSayisi).ToString("0.00") : "—";
                    lblNotOzet.Text = $"Kayıtlı Ders: {raw.Rows.Count}  |  Toplam Kredi: {toplamKredi}  |  Ortalama: {ortMetin}";
                }
            }
        }

        private bool FormGecerliMi()
        {
            string tc = txtTc.Text.Trim();
            if (string.IsNullOrWhiteSpace(txtOgrenciNo.Text) ||
                string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                tc.Length != 11 || !tc.All(char.IsDigit) ||
                cmbBolum.SelectedValue == null)
            {
                MessageBox.Show("Öğrenci No, Ad, Soyad, 11 haneli rakamlardan oluşan T.C. No ve Bölüm alanlarını doğru girin.",
                    "Geçersiz Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private Image ByteDiziyeResimCevir(byte[] veri)
        {
            if (veri == null || veri.Length == 0) return null;
            using (var ms = new MemoryStream(veri))
            using (var temp = Image.FromStream(ms))
            {
                return new Bitmap(temp);
            }
        }

        private byte[] ResimByteDizisineCevir(Image resim)
        {
            if (resim == null) return null;
            using (var ms = new MemoryStream())
            {
                resim.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void btnFotoSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Öğrenci Fotoğrafı Seç";
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (var tempImg = Image.FromFile(ofd.FileName))
                    {
                        var kopya = new Bitmap(tempImg);
                        picOgrenci.Image = kopya;
                        _seciliFotografBytes = ResimByteDizisineCevir(kopya);
                    }
                }
            }
        }

        private void btnFotoKaldir_Click(object sender, EventArgs e)
        {
            picOgrenci.Image = null;
            _seciliFotografBytes = null;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!FormGecerliMi()) return;

            string sql = @"
                INSERT INTO ogrenciler (ogrencino, ad, soyad, tckimlikno, bolumid, sinif, fotograf)
                VALUES (@no, @ad, @soyad, @tc, @bolum, @sinif, @foto)";

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@no", txtOgrenciNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                    cmd.Parameters.AddWithValue("@tc", txtTc.Text.Trim());
                    cmd.Parameters.AddWithValue("@bolum", Convert.ToInt32(cmbBolum.SelectedValue));
                    cmd.Parameters.AddWithValue("@sinif", (int)numSinif.Value);
                    cmd.Parameters.AddWithValue("@foto", (object)_seciliFotografBytes ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Öğrenci başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele(txtArama.Text);
                DashboardVerileriniYukle();
                FormuTemizle();
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu öğrenci numarası veya T.C. kimlik numarası zaten kayıtlı.",
                    "Tekrarlanan Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliOgrenciId == 0)
            {
                MessageBox.Show("Önce tablodan bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!FormGecerliMi()) return;

            string sql = @"
                UPDATE ogrenciler
                SET ogrencino = @no, ad = @ad, soyad = @soyad, tckimlikno = @tc,
                    bolumid = @bolum, sinif = @sinif, fotograf = @foto
                WHERE ogrenciid = @id";

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", _seciliOgrenciId);
                    cmd.Parameters.AddWithValue("@no", txtOgrenciNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                    cmd.Parameters.AddWithValue("@tc", txtTc.Text.Trim());
                    cmd.Parameters.AddWithValue("@bolum", Convert.ToInt32(cmbBolum.SelectedValue));
                    cmd.Parameters.AddWithValue("@sinif", (int)numSinif.Value);
                    cmd.Parameters.AddWithValue("@foto", (object)_seciliFotografBytes ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Öğrenci bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele(txtArama.Text);
                DashboardVerileriniYukle();
                FormuTemizle();
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu öğrenci numarası veya T.C. kimlik numarası başka bir öğrenciye ait.",
                    "Tekrarlanan Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliOgrenciId == 0)
            {
                MessageBox.Show("Önce tablodan bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili öğrenci kaydını silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("DELETE FROM ogrenciler WHERE ogrenciid = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _seciliOgrenciId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Öğrenci kaydı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele(txtArama.Text);
                DashboardVerileriniYukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNotKaydet_Click(object sender, EventArgs e)
        {
            if (_seciliOgrenciId == 0)
            {
                MessageBox.Show("Önce bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbDers.SelectedValue == null) return;

            int dersId = Convert.ToInt32(cmbDers.SelectedValue);
            decimal vize = numVize.Value;
            decimal finalNotu = numFinal.Value;

            string sql = @"
                INSERT INTO kayitlar (ogrenciid, dersid, vizenotu, finalnotu)
                VALUES (@oid, @did, @vize, @final)
                ON CONFLICT (ogrenciid, dersid)
                DO UPDATE SET vizenotu = EXCLUDED.vizenotu, finalnotu = EXCLUDED.finalnotu";

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@oid", _seciliOgrenciId);
                    cmd.Parameters.AddWithValue("@did", dersId);
                    cmd.Parameters.AddWithValue("@vize", vize);
                    cmd.Parameters.AddWithValue("@final", finalNotu);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                var sonuc = NotHesaplayici.Hesapla(vize, finalNotu);
                lblSonuc.Text = $"Ortalama: {sonuc.Ortalama:0.00}  •  Harf: {sonuc.HarfNotu}\nDurum: {sonuc.Durum}";
                OgrenciNotlariniListele(_seciliOgrenciId);
                DashboardVerileriniYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Not kaydedilirken hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNotSil_Click(object sender, EventArgs e)
        {
            if (_seciliKayitId == 0)
            {
                MessageBox.Show("Silmek için sağdaki not tablosundan bir ders seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili ders/not kaydını silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("DELETE FROM kayitlar WHERE kayitid = @kid", conn))
                {
                    cmd.Parameters.AddWithValue("@kid", _seciliKayitId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                _seciliKayitId = 0;
                OgrenciNotlariniListele(_seciliOgrenciId);
                DashboardVerileriniYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvOgrenciler.Rows[e.RowIndex];

            _seciliOgrenciId = Convert.ToInt32(row.Cells["ogrenciid"].Value);
            txtOgrenciNo.Text = row.Cells["ogrencino"].Value?.ToString();
            txtAd.Text = row.Cells["ad"].Value?.ToString();
            txtSoyad.Text = row.Cells["soyad"].Value?.ToString();
            txtTc.Text = row.Cells["tckimlikno"].Value?.ToString().Trim();
            cmbBolum.SelectedValue = Convert.ToInt32(row.Cells["bolumid"].Value);
            numSinif.Value = Math.Min(6, Math.Max(1, Convert.ToDecimal(row.Cells["sinif"].Value)));

            if (row.Cells["fotograf"].Value != null && row.Cells["fotograf"].Value != DBNull.Value)
            {
                _seciliFotografBytes = (byte[])row.Cells["fotograf"].Value;
                picOgrenci.Image = ByteDiziyeResimCevir(_seciliFotografBytes);
            }
            else
            {
                _seciliFotografBytes = null;
                picOgrenci.Image = null;
            }

            OgrenciNotlariniListele(_seciliOgrenciId);
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            OgrencileriListele(txtArama.Text);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            _seciliOgrenciId = 0;
            _seciliKayitId = 0;
            _seciliFotografBytes = null;
            picOgrenci.Image = null;
            txtOgrenciNo.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTc.Clear();
            numSinif.Value = 1;
            numVize.Value = 0;
            numFinal.Value = 0;
            lblSonuc.Text = "Not kaydettiğinizde ortalama ve harf notu burada görünür.";
            if (cmbBolum.Items.Count > 0) cmbBolum.SelectedIndex = 0;
            dgvNotlar.DataSource = null;
        }

        #endregion

        #region Dışa Aktarma ve Transkript Yazdırma

        private void TranskriptOnizleVeYazdir()
        {
            if (_seciliOgrenciId == 0)
            {
                MessageBox.Show("Transkript oluşturmak için bir öğrenci seçin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ogrNo = "", adSoyad = "", tc = "", bolum = "", sinif = "";
            Image foto = null;

            try
            {
                string sql = @"
                    SELECT o.ogrencino, o.ad, o.soyad, o.tckimlikno, b.bolumadi, o.sinif, o.fotograf
                    FROM ogrenciler o
                    INNER JOIN bolumler b ON o.bolumid = b.bolumid
                    WHERE o.ogrenciid = @id";

                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", _seciliOgrenciId);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read()) return;
                        ogrNo = rdr["ogrencino"].ToString();
                        adSoyad = $"{rdr["ad"]} {rdr["soyad"]}";
                        tc = rdr["tckimlikno"].ToString().Trim();
                        bolum = rdr["bolumadi"].ToString();
                        sinif = $"{rdr["sinif"]}. Sınıf";
                        if (rdr["fotograf"] != DBNull.Value)
                            foto = ByteDiziyeResimCevir((byte[])rdr["fotograf"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenci bilgileri alınamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (PrintDocument pd = new PrintDocument())
            {
                pd.DocumentName = $"Transkript_{ogrNo}";
                pd.PrintPage += (s, ev) =>
                {
                    Graphics g = ev.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    Rectangle alan = ev.MarginBounds;
                    int y = alan.Top;

                    using (SolidBrush slateFirca = new SolidBrush(Color.FromArgb(30, 41, 59)))
                    using (SolidBrush acikGriFirca = new SolidBrush(Color.FromArgb(248, 250, 252)))
                    using (SolidBrush beyazFirca = new SolidBrush(Color.White))
                    using (SolidBrush koyuFirca = new SolidBrush(Color.FromArgb(15, 23, 42)))
                    using (SolidBrush solukFirca = new SolidBrush(Color.FromArgb(100, 116, 139)))
                    using (SolidBrush yesilFirca = new SolidBrush(Color.FromArgb(22, 101, 52)))
                    using (SolidBrush kirmiziFirca = new SolidBrush(Color.FromArgb(153, 27, 27)))
                    using (Pen kenarPen = new Pen(Color.FromArgb(203, 213, 225), 1))
                    using (Font baslikFont = new Font("Segoe UI", 15F, FontStyle.Bold))
                    using (Font altBaslikFont = new Font("Segoe UI", 9.5F))
                    using (Font kalinFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                    using (Font normalFont = new Font("Segoe UI", 9.5F))
                    using (Font kucukFont = new Font("Segoe UI", 8.5F))
                    {
                        // Üst Başlık Bandı
                        g.FillRectangle(slateFirca, alan.Left, y, alan.Width, 68);
                        g.DrawString("ÖĞRENCİ İŞLERİ OTOMASYONU", baslikFont, beyazFirca, alan.Left + 18, y + 12);
                        g.DrawString("NOT DÖKÜM BELGESİ (TRANSKRİPT)", altBaslikFont, new SolidBrush(Color.FromArgb(203, 213, 225)), alan.Left + 19, y + 40);

                        string tarih = $"Belge Tarihi: {DateTime.Now:dd.MM.yyyy}";
                        SizeF tarihOlcu = g.MeasureString(tarih, altBaslikFont);
                        g.DrawString(tarih, altBaslikFont, beyazFirca, alan.Right - tarihOlcu.Width - 18, y + 26);

                        y += 84;

                        // Öğrenci Bilgi Kartı
                        int kartYukseklik = 114;
                        g.FillRectangle(acikGriFirca, alan.Left, y, alan.Width, kartYukseklik);
                        g.DrawRectangle(kenarPen, alan.Left, y, alan.Width, kartYukseklik);

                        int infoX = alan.Left + 16;
                        int infoY = y + 14;
                        g.DrawString("Ad Soyad:", kalinFont, solukFirca, infoX, infoY);
                        g.DrawString(adSoyad, kalinFont, koyuFirca, infoX + 115, infoY);

                        g.DrawString("Öğrenci No:", kalinFont, solukFirca, infoX, infoY + 22);
                        g.DrawString(ogrNo, normalFont, koyuFirca, infoX + 115, infoY + 22);

                        g.DrawString("T.C. Kimlik No:", kalinFont, solukFirca, infoX, infoY + 44);
                        g.DrawString(tc, normalFont, koyuFirca, infoX + 115, infoY + 44);

                        g.DrawString("Bölüm / Sınıf:", kalinFont, solukFirca, infoX, infoY + 66);
                        g.DrawString($"{bolum}  •  {sinif}", normalFont, koyuFirca, infoX + 115, infoY + 66);

                        if (foto != null)
                        {
                            Rectangle fotoRect = new Rectangle(alan.Right - 102, y + 12, 86, 90);
                            g.DrawImage(foto, fotoRect);
                            g.DrawRectangle(kenarPen, fotoRect);
                        }

                        y += kartYukseklik + 22;

                        // Not Tablosu Başlıkları
                        string[] basliklar = { "Kod", "Ders Adı", "Kredi", "Vize", "Final", "Ort.", "Harf", "Durum" };
                        int[] genislikler = { 72, alan.Width - 392, 48, 56, 56, 56, 44, 60 };

                        g.FillRectangle(slateFirca, alan.Left, y, alan.Width, 30);
                        int cx = alan.Left;
                        for (int i = 0; i < basliklar.Length; i++)
                        {
                            g.DrawString(basliklar[i], kalinFont, beyazFirca, cx + 6, y + 6);
                            cx += genislikler[i];
                        }
                        y += 30;

                        // Satırlar
                        if (dgvNotlar.Rows.Count == 0)
                        {
                            g.DrawString("Bu öğrenciye ait ders veya not kaydı bulunmamaktadır.", normalFont, solukFirca, alan.Left + 8, y + 12);
                            y += 36;
                        }
                        else
                        {
                            for (int r = 0; r < dgvNotlar.Rows.Count; r++)
                            {
                                DataGridViewRow row = dgvNotlar.Rows[r];
                                if (r % 2 == 1)
                                    g.FillRectangle(acikGriFirca, alan.Left, y, alan.Width, 28);

                                string[] degerler =
                                {
                                    row.Cells["derskodu"].Value?.ToString() ?? "",
                                    row.Cells["dersadi"].Value?.ToString() ?? "",
                                    row.Cells["kredi"].Value?.ToString() ?? "",
                                    row.Cells["vizenotu"].Value?.ToString() ?? "—",
                                    row.Cells["finalnotu"].Value?.ToString() ?? "—",
                                    row.Cells["ortalama"].Value?.ToString() ?? "—",
                                    row.Cells["harf_notu"].Value?.ToString() ?? "—",
                                    row.Cells["durum"].Value?.ToString() ?? ""
                                };

                                cx = alan.Left;
                                for (int i = 0; i < degerler.Length; i++)
                                {
                                    Brush firca = koyuFirca;
                                    Font fnt = normalFont;
                                    if (i == 7)
                                    {
                                        fnt = kalinFont;
                                        if (degerler[i].IndexOf("Geç", StringComparison.OrdinalIgnoreCase) >= 0) firca = yesilFirca;
                                        else if (degerler[i].IndexOf("Kal", StringComparison.OrdinalIgnoreCase) >= 0) firca = kirmiziFirca;
                                    }

                                    RectangleF hucreRect = new RectangleF(cx + 6, y + 5, genislikler[i] - 8, 20);
                                    g.DrawString(degerler[i], fnt, firca, hucreRect);
                                    cx += genislikler[i];
                                }

                                g.DrawLine(kenarPen, alan.Left, y + 28, alan.Right, y + 28);
                                y += 28;
                            }
                        }

                        // Özet Kutusu
                        y += 18;
                        g.FillRectangle(acikGriFirca, alan.Left, y, alan.Width, 38);
                        g.DrawRectangle(kenarPen, alan.Left, y, alan.Width, 38);
                        g.DrawString(lblNotOzet.Text, kalinFont, koyuFirca, alan.Left + 14, y + 10);

                        // Alt Onay Alanı
                        int imzaY = Math.Max(y + 72, alan.Bottom - 56);
                        g.DrawLine(kenarPen, alan.Right - 220, imzaY, alan.Right, imzaY);
                        g.DrawString(_aktifYetkiliAd, kalinFont, koyuFirca, alan.Right - 220, imzaY + 6);
                        g.DrawString("Öğrenci İşleri Birimi", kucukFont, solukFirca, alan.Right - 220, imzaY + 24);
                    }
                };

                using (PrintPreviewDialog onizleme = new PrintPreviewDialog())
                {
                    onizleme.Document = pd;
                    onizleme.Text = $"Transkript Önizleme - {adSoyad}";
                    onizleme.Width = 960;
                    onizleme.Height = 720;
                    onizleme.StartPosition = FormStartPosition.CenterParent;
                    onizleme.ShowDialog(this);
                }
            }

            foto?.Dispose();
        }

        private void TabloyuCsvAktar(DataGridView dgv, string varsayilanAd)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak kayıt bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Dosyası (*.csv)|*.csv";
                sfd.FileName = varsayilanAd;

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var gorunurSutunlar = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine(string.Join(";", gorunurSutunlar.Select(c => c.HeaderText)));

                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        var degerler = gorunurSutunlar.Select(c =>
                            (row.Cells[c.Index].Value?.ToString() ?? "").Replace(";", ",").Replace("\r", " ").Replace("\n", " "));
                        sb.AppendLine(string.Join(";", degerler));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Dosya başarıyla dışa aktarıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dışa aktarma hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion
    }
}