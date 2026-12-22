using Npgsql;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OgrenciIsleriOtomasyonu
{
    public partial class FrmGiris : Form
    {
        private bool _surukleniyor = false;
        private Point _fareBaslangic;
        private Point _formBaslangic;

        public FrmGiris()
        {
            InitializeComponent();
            ArayuzEtkilesimleriniBagla();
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
        private void ArayuzEtkilesimleriniBagla()
        {
            // Pencereyi her yerden sürükleyebilme
            Control[] suruklenebilirler = { pnlSol, pnlSag, lblMarkaBaslik, lblMarkaAlt, lblGirisBaslik, lblGirisAlt };
            foreach (Control ctrl in suruklenebilirler)
            {
                ctrl.MouseDown += SurukleBaslat;
                ctrl.MouseMove += SurukleHareket;
                ctrl.MouseUp += SurukleBitir;
            }

            // Input odak çerçevesi ve panel tıklama desteği
            pnlKullaniciInput.Click += (s, e) => txtKullaniciAdi.Focus();
            pnlSifreInput.Click += (s, e) => txtSifre.Focus();

            txtKullaniciAdi.Enter += (s, e) => pnlKullaniciInput.Invalidate();
            txtKullaniciAdi.Leave += (s, e) => pnlKullaniciInput.Invalidate();
            txtSifre.Enter += (s, e) => pnlSifreInput.Invalidate();
            txtSifre.Leave += (s, e) => pnlSifreInput.Invalidate();

            pnlKullaniciInput.Paint += (s, e) => InputKenarlikCiz(pnlKullaniciInput, e, txtKullaniciAdi.Focused);
            pnlSifreInput.Paint += (s, e) => InputKenarlikCiz(pnlSifreInput, e, txtSifre.Focused);

            // Sağ panel ince dış çerçeve (pencere sınırını netleştirir)
            pnlSag.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(203, 213, 225), 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, pnlSag.Width - 1, 0);
                    e.Graphics.DrawLine(pen, pnlSag.Width - 1, 0, pnlSag.Width - 1, pnlSag.Height - 1);
                    e.Graphics.DrawLine(pen, 0, pnlSag.Height - 1, pnlSag.Width - 1, pnlSag.Height - 1);
                }
            };

            // Şifreyi göster / gizle
            chkSifreGoster.CheckedChanged += (s, e) =>
            {
                txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
            };

            // Buton hover efektleri
            btnGiris.MouseEnter += (s, e) => btnGiris.BackColor = Color.FromArgb(29, 78, 216);
            btnGiris.MouseLeave += (s, e) => btnGiris.BackColor = Color.FromArgb(37, 99, 235);

            btnKapat.Click += (s, e) => Application.Exit();
            btnKapat.MouseEnter += (s, e) =>
            {
                btnKapat.BackColor = Color.FromArgb(239, 68, 68);
                btnKapat.ForeColor = Color.White;
            };
            btnKapat.MouseLeave += (s, e) =>
            {
                btnKapat.BackColor = Color.Transparent;
                btnKapat.ForeColor = Color.FromArgb(100, 116, 139);
            };
        }

        private void InputKenarlikCiz(Panel pnl, PaintEventArgs e, bool odaktaMi)
        {
            Color renk = odaktaMi
                ? Color.FromArgb(37, 99, 235)
                : Color.FromArgb(203, 213, 225);
            int kalinlik = odaktaMi ? 2 : 1;

            ControlPaint.DrawBorder(e.Graphics, pnl.ClientRectangle,
                renk, kalinlik, ButtonBorderStyle.Solid,
                renk, kalinlik, ButtonBorderStyle.Solid,
                renk, kalinlik, ButtonBorderStyle.Solid,
                renk, kalinlik, ButtonBorderStyle.Solid);
        }

        private void SurukleBaslat(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _surukleniyor = true;
                _fareBaslangic = Cursor.Position;
                _formBaslangic = this.Location;
            }
        }

        private void SurukleHareket(object sender, MouseEventArgs e)
        {
            if (_surukleniyor)
            {
                Point fark = Point.Subtract(Cursor.Position, new Size(_fareBaslangic));
                this.Location = Point.Add(_formBaslangic, new Size(fark));
            }
        }

        private void SurukleBitir(object sender, MouseEventArgs e)
        {
            _surukleniyor = false;
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtKullaniciAdi;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql = "SELECT adsoyad FROM kullanicilar WHERE kullaniciadi = @kadi AND sifre = @sifre";

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
                    cmd.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

                    conn.Open();
                    object sonuc = cmd.ExecuteScalar();

                    if (sonuc != null)
                    {
                        Form1 anaForm = new Form1(sonuc.ToString());
                        anaForm.FormClosed += (s, args) => this.Close();
                        this.Hide();
                        anaForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hatalı Giriş",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}