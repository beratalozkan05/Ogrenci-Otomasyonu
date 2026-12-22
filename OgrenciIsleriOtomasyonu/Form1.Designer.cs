namespace OgrenciIsleriOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlMenuListe = new System.Windows.Forms.Panel();
            this.btnNavBolumDers = new System.Windows.Forms.Button();
            this.btnNavNotlar = new System.Windows.Forms.Button();
            this.btnNavOgrenciler = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.pnlSidebarAlt = new System.Windows.Forms.Panel();
            this.pnlYetkiliKutu = new System.Windows.Forms.Panel();
            this.lblAktifYetkili = new System.Windows.Forms.Label();
            this.lblYetkiliEtiket = new System.Windows.Forms.Label();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.pnlMenuAyirici = new System.Windows.Forms.Panel();
            this.pnlMarka = new System.Windows.Forms.Panel();
            this.lblUygulamaAlt = new System.Windows.Forms.Label();
            this.lblUygulamaAdi = new System.Windows.Forms.Label();
            this.pnlRozet = new System.Windows.Forms.Panel();
            this.lblRozet = new System.Windows.Forms.Label();
            this.pnlSagAlan = new System.Windows.Forms.Panel();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.pnlUstBaslik = new System.Windows.Forms.Panel();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblIstatistik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlMenuListe.SuspendLayout();
            this.pnlSidebarAlt.SuspendLayout();
            this.pnlYetkiliKutu.SuspendLayout();
            this.pnlMarka.SuspendLayout();
            this.pnlRozet.SuspendLayout();
            this.pnlSagAlan.SuspendLayout();
            this.pnlUstBaslik.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlSidebar.Controls.Add(this.pnlMenuListe);
            this.pnlSidebar.Controls.Add(this.pnlSidebarAlt);
            this.pnlSidebar.Controls.Add(this.pnlMenuAyirici);
            this.pnlSidebar.Controls.Add(this.pnlMarka);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(232, 740);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlMarka
            // 
            this.pnlMarka.Controls.Add(this.lblUygulamaAlt);
            this.pnlMarka.Controls.Add(this.lblUygulamaAdi);
            this.pnlMarka.Controls.Add(this.pnlRozet);
            this.pnlMarka.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMarka.Location = new System.Drawing.Point(0, 0);
            this.pnlMarka.Name = "pnlMarka";
            this.pnlMarka.Size = new System.Drawing.Size(232, 84);
            this.pnlMarka.TabIndex = 0;
            // 
            // pnlRozet
            // 
            this.pnlRozet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.pnlRozet.Controls.Add(this.lblRozet);
            this.pnlRozet.Location = new System.Drawing.Point(18, 22);
            this.pnlRozet.Name = "pnlRozet";
            this.pnlRozet.Size = new System.Drawing.Size(40, 40);
            this.pnlRozet.TabIndex = 0;
            // 
            // lblRozet
            // 
            this.lblRozet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRozet.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblRozet.ForeColor = System.Drawing.Color.White;
            this.lblRozet.Location = new System.Drawing.Point(0, 0);
            this.lblRozet.Name = "lblRozet";
            this.lblRozet.Size = new System.Drawing.Size(40, 40);
            this.lblRozet.TabIndex = 0;
            this.lblRozet.Text = "Öİ";
            this.lblRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUygulamaAdi
            // 
            this.lblUygulamaAdi.AutoSize = true;
            this.lblUygulamaAdi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUygulamaAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.lblUygulamaAdi.Location = new System.Drawing.Point(68, 22);
            this.lblUygulamaAdi.Name = "lblUygulamaAdi";
            this.lblUygulamaAdi.Size = new System.Drawing.Size(113, 20);
            this.lblUygulamaAdi.TabIndex = 1;
            this.lblUygulamaAdi.Text = "Öğrenci İşleri";
            // 
            // lblUygulamaAlt
            // 
            this.lblUygulamaAlt.AutoSize = true;
            this.lblUygulamaAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUygulamaAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblUygulamaAlt.Location = new System.Drawing.Point(69, 44);
            this.lblUygulamaAlt.Name = "lblUygulamaAlt";
            this.lblUygulamaAlt.Size = new System.Drawing.Size(92, 15);
            this.lblUygulamaAlt.TabIndex = 2;
            this.lblUygulamaAlt.Text = "Yönetim Paneli";
            // 
            // pnlMenuAyirici
            // 
            this.pnlMenuAyirici.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.pnlMenuAyirici.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuAyirici.Location = new System.Drawing.Point(0, 84);
            this.pnlMenuAyirici.Name = "pnlMenuAyirici";
            this.pnlMenuAyirici.Size = new System.Drawing.Size(232, 1);
            this.pnlMenuAyirici.TabIndex = 1;
            // 
            // pnlSidebarAlt
            // 
            this.pnlSidebarAlt.Controls.Add(this.btnCikisYap);
            this.pnlSidebarAlt.Controls.Add(this.pnlYetkiliKutu);
            this.pnlSidebarAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarAlt.Location = new System.Drawing.Point(0, 616);
            this.pnlSidebarAlt.Name = "pnlSidebarAlt";
            this.pnlSidebarAlt.Padding = new System.Windows.Forms.Padding(14, 8, 14, 14);
            this.pnlSidebarAlt.Size = new System.Drawing.Size(232, 124);
            this.pnlSidebarAlt.TabIndex = 2;
            // 
            // pnlYetkiliKutu
            // 
            this.pnlYetkiliKutu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(51)))), ((int)(((byte)(72)))));
            this.pnlYetkiliKutu.Controls.Add(this.lblAktifYetkili);
            this.pnlYetkiliKutu.Controls.Add(this.lblYetkiliEtiket);
            this.pnlYetkiliKutu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlYetkiliKutu.Location = new System.Drawing.Point(14, 8);
            this.pnlYetkiliKutu.Name = "pnlYetkiliKutu";
            this.pnlYetkiliKutu.Size = new System.Drawing.Size(204, 52);
            this.pnlYetkiliKutu.TabIndex = 0;
            // 
            // lblYetkiliEtiket
            // 
            this.lblYetkiliEtiket.AutoSize = true;
            this.lblYetkiliEtiket.Font = new System.Drawing.Font("Segoe UI", 7.25F, System.Drawing.FontStyle.Bold);
            this.lblYetkiliEtiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblYetkiliEtiket.Location = new System.Drawing.Point(10, 8);
            this.lblYetkiliEtiket.Name = "lblYetkiliEtiket";
            this.lblYetkiliEtiket.Size = new System.Drawing.Size(80, 12);
            this.lblYetkiliEtiket.TabIndex = 0;
            this.lblYetkiliEtiket.Text = "AKTİF YETKİLİ";
            // 
            // lblAktifYetkili
            // 
            this.lblAktifYetkili.AutoEllipsis = true;
            this.lblAktifYetkili.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblAktifYetkili.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblAktifYetkili.Location = new System.Drawing.Point(10, 24);
            this.lblAktifYetkili.Name = "lblAktifYetkili";
            this.lblAktifYetkili.Size = new System.Drawing.Size(184, 20);
            this.lblAktifYetkili.TabIndex = 1;
            this.lblAktifYetkili.Text = "Öğrenci İşleri Yetkilisi";
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCikisYap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikisYap.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCikisYap.FlatAppearance.BorderSize = 0;
            this.btnCikisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikisYap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCikisYap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnCikisYap.Location = new System.Drawing.Point(14, 70);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(204, 40);
            this.btnCikisYap.TabIndex = 1;
            this.btnCikisYap.Text = "Oturumu Kapat";
            this.btnCikisYap.UseVisualStyleBackColor = false;
            // 
            // pnlMenuListe
            // 
            this.pnlMenuListe.Controls.Add(this.btnNavBolumDers);
            this.pnlMenuListe.Controls.Add(this.btnNavNotlar);
            this.pnlMenuListe.Controls.Add(this.btnNavOgrenciler);
            this.pnlMenuListe.Controls.Add(this.btnNavDashboard);
            this.pnlMenuListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenuListe.Location = new System.Drawing.Point(0, 85);
            this.pnlMenuListe.Name = "pnlMenuListe";
            this.pnlMenuListe.Padding = new System.Windows.Forms.Padding(12, 18, 12, 12);
            this.pnlMenuListe.Size = new System.Drawing.Size(232, 531);
            this.pnlMenuListe.TabIndex = 3;
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 18);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(208, 44);
            this.btnNavDashboard.TabIndex = 0;
            this.btnNavDashboard.Text = "▪   Genel Bakış";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            // 
            // btnNavOgrenciler
            // 
            this.btnNavOgrenciler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOgrenciler.FlatAppearance.BorderSize = 0;
            this.btnNavOgrenciler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavOgrenciler.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavOgrenciler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavOgrenciler.Location = new System.Drawing.Point(12, 68);
            this.btnNavOgrenciler.Name = "btnNavOgrenciler";
            this.btnNavOgrenciler.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavOgrenciler.Size = new System.Drawing.Size(208, 44);
            this.btnNavOgrenciler.TabIndex = 1;
            this.btnNavOgrenciler.Text = "▪   Öğrenci Yönetimi";
            this.btnNavOgrenciler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOgrenciler.UseVisualStyleBackColor = false;
            // 
            // btnNavNotlar
            // 
            this.btnNavNotlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavNotlar.FlatAppearance.BorderSize = 0;
            this.btnNavNotlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavNotlar.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavNotlar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavNotlar.Location = new System.Drawing.Point(12, 118);
            this.btnNavNotlar.Name = "btnNavNotlar";
            this.btnNavNotlar.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavNotlar.Size = new System.Drawing.Size(208, 44);
            this.btnNavNotlar.TabIndex = 2;
            this.btnNavNotlar.Text = "▪   Ders ve Notlar";
            this.btnNavNotlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavNotlar.UseVisualStyleBackColor = false;
            // 
            // btnNavBolumDers
            // 
            this.btnNavBolumDers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavBolumDers.FlatAppearance.BorderSize = 0;
            this.btnNavBolumDers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavBolumDers.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavBolumDers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavBolumDers.Location = new System.Drawing.Point(12, 168);
            this.btnNavBolumDers.Name = "btnNavBolumDers";
            this.btnNavBolumDers.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavBolumDers.Size = new System.Drawing.Size(208, 44);
            this.btnNavBolumDers.TabIndex = 3;
            this.btnNavBolumDers.Text = "▪   Bölüm && Dersler";
            this.btnNavBolumDers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavBolumDers.UseVisualStyleBackColor = false;
            // 
            // pnlSagAlan
            // 
            this.pnlSagAlan.Controls.Add(this.pnlIcerik);
            this.pnlSagAlan.Controls.Add(this.pnlUstBaslik);
            this.pnlSagAlan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSagAlan.Location = new System.Drawing.Point(232, 0);
            this.pnlSagAlan.Name = "pnlSagAlan";
            this.pnlSagAlan.Size = new System.Drawing.Size(1028, 740);
            this.pnlSagAlan.TabIndex = 1;
            // 
            // pnlUstBaslik
            // 
            this.pnlUstBaslik.BackColor = System.Drawing.Color.White;
            this.pnlUstBaslik.Controls.Add(this.lblTarih);
            this.pnlUstBaslik.Controls.Add(this.lblIstatistik);
            this.pnlUstBaslik.Controls.Add(this.lblAltBaslik);
            this.pnlUstBaslik.Controls.Add(this.lblBaslik);
            this.pnlUstBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlUstBaslik.Name = "pnlUstBaslik";
            this.pnlUstBaslik.Size = new System.Drawing.Size(1028, 66);
            this.pnlUstBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblBaslik.Location = new System.Drawing.Point(22, 11);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(118, 25);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Genel Bakış";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(24, 38);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(265, 15);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Sistem özeti ve bölümlere göre öğrenci dağılımı";
            // 
            // lblIstatistik
            // 
            this.lblIstatistik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIstatistik.AutoSize = false;
            this.lblIstatistik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lblIstatistik.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblIstatistik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblIstatistik.Location = new System.Drawing.Point(698, 19);
            this.lblIstatistik.Name = "lblIstatistik";
            this.lblIstatistik.Size = new System.Drawing.Size(195, 28);
            this.lblIstatistik.TabIndex = 2;
            this.lblIstatistik.Text = "Toplam Öğrenci: 0";
            this.lblIstatistik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTarih
            // 
            this.lblTarih.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTarih.AutoSize = false;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblTarih.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTarih.Location = new System.Drawing.Point(900, 19);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(108, 28);
            this.lblTarih.TabIndex = 3;
            this.lblTarih.Text = "01.01.2026";
            this.lblTarih.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(0, 66);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Padding = new System.Windows.Forms.Padding(20);
            this.pnlIcerik.Size = new System.Drawing.Size(1028, 674);
            this.pnlIcerik.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1260, 740);
            this.Controls.Add(this.pnlSagAlan);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1160, 700);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Öğrenci İşleri Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMenuListe.ResumeLayout(false);
            this.pnlSidebarAlt.ResumeLayout(false);
            this.pnlYetkiliKutu.ResumeLayout(false);
            this.pnlYetkiliKutu.PerformLayout();
            this.pnlMarka.ResumeLayout(false);
            this.pnlMarka.PerformLayout();
            this.pnlRozet.ResumeLayout(false);
            this.pnlSagAlan.ResumeLayout(false);
            this.pnlUstBaslik.ResumeLayout(false);
            this.pnlUstBaslik.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMarka;
        private System.Windows.Forms.Panel pnlRozet;
        private System.Windows.Forms.Label lblRozet;
        private System.Windows.Forms.Label lblUygulamaAdi;
        private System.Windows.Forms.Label lblUygulamaAlt;
        private System.Windows.Forms.Panel pnlMenuAyirici;
        private System.Windows.Forms.Panel pnlMenuListe;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavOgrenciler;
        private System.Windows.Forms.Button btnNavNotlar;
        private System.Windows.Forms.Button btnNavBolumDers;
        private System.Windows.Forms.Panel pnlSidebarAlt;
        private System.Windows.Forms.Panel pnlYetkiliKutu;
        private System.Windows.Forms.Label lblYetkiliEtiket;
        private System.Windows.Forms.Label lblAktifYetkili;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Panel pnlSagAlan;
        private System.Windows.Forms.Panel pnlUstBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblIstatistik;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Panel pnlIcerik;
    }
}