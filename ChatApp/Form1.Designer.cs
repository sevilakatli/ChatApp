namespace ChatApp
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
            grpSunucu = new GroupBox();
            txtSunucuPort = new TextBox();
            lblSunucuPort = new Label();
            btnSunucuBaslat = new Button();
            btnSunucuDurdur = new Button();
            grpIstemci = new GroupBox();
            txtKullaniciAdi = new TextBox();
            lblKullaniciAdi = new Label();
            txtIpAdresi = new TextBox();
            lblIp = new Label();
            txtIstemciPort = new TextBox();
            lblIstemciPort = new Label();
            btnBaglan = new Button();
            btnBaglantiKes = new Button();
            lblDurum = new Label();
            lblSohbetBaslik = new Label();
            lstSohbet = new ListBox();
            lblIstemcilerBaslik = new Label();
            lstIstemciler = new ListBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnKaydet = new Button();
            btnTemizle = new Button();
            grpSunucu.SuspendLayout();
            grpIstemci.SuspendLayout();
            SuspendLayout();

            // Renk Paleti (Zümrüt & Siyah - Matrix Teması)
            Color simsiyah = Color.FromArgb(12, 16, 14);
            Color panelSiyah = Color.FromArgb(20, 28, 24);
            Color neonYesil = Color.Lime;
            Color zumrutButon = Color.FromArgb(0, 150, 75);
            Color koyuKirmizi = Color.FromArgb(170, 35, 45);

            // grpSunucu (Sunucu Kontrol Paneli)
            grpSunucu.ForeColor = neonYesil;
            grpSunucu.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            grpSunucu.Location = new Point(16, 14);
            grpSunucu.Size = new Size(340, 95);
            grpSunucu.Text = "[ SUNUCU MODU (SERVER) ]";

            lblSunucuPort.AutoSize = true;
            lblSunucuPort.Location = new Point(12, 28);
            lblSunucuPort.Text = "Port:";

            txtSunucuPort.BackColor = panelSiyah;
            txtSunucuPort.BorderStyle = BorderStyle.FixedSingle;
            txtSunucuPort.ForeColor = neonYesil;
            txtSunucuPort.Location = new Point(62, 25);
            txtSunucuPort.Size = new Size(70, 26);
            txtSunucuPort.Text = "5000";

            btnSunucuBaslat.BackColor = zumrutButon;
            btnSunucuBaslat.FlatStyle = FlatStyle.Flat;
            btnSunucuBaslat.ForeColor = Color.White;
            btnSunucuBaslat.Location = new Point(142, 23);
            btnSunucuBaslat.Size = new Size(92, 30);
            btnSunucuBaslat.Text = "Başlat";
            btnSunucuBaslat.UseVisualStyleBackColor = false;

            btnSunucuDurdur.BackColor = koyuKirmizi;
            btnSunucuDurdur.Enabled = false;
            btnSunucuDurdur.FlatStyle = FlatStyle.Flat;
            btnSunucuDurdur.ForeColor = Color.White;
            btnSunucuDurdur.Location = new Point(240, 23);
            btnSunucuDurdur.Size = new Size(88, 30);
            btnSunucuDurdur.Text = "Durdur";
            btnSunucuDurdur.UseVisualStyleBackColor = false;

            grpSunucu.Controls.Add(lblSunucuPort);
            grpSunucu.Controls.Add(txtSunucuPort);
            grpSunucu.Controls.Add(btnSunucuBaslat);
            grpSunucu.Controls.Add(btnSunucuDurdur);

            // grpIstemci (İstemci Kontrol Paneli)
            grpIstemci.ForeColor = Color.MediumSpringGreen;
            grpIstemci.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            grpIstemci.Location = new Point(370, 14);
            grpIstemci.Size = new Size(460, 95);
            grpIstemci.Text = "[ İSTEMCİ MODU (CLIENT) ]";

            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(12, 26);
            lblKullaniciAdi.Text = "Ad:";

            txtKullaniciAdi.BackColor = panelSiyah;
            txtKullaniciAdi.BorderStyle = BorderStyle.FixedSingle;
            txtKullaniciAdi.ForeColor = neonYesil;
            txtKullaniciAdi.Location = new Point(45, 23);
            txtKullaniciAdi.Size = new Size(110, 26);
            txtKullaniciAdi.Text = "Kullanici1";

            lblIp.AutoSize = true;
            lblIp.Location = new Point(165, 26);
            lblIp.Text = "IP:";

            txtIpAdresi.BackColor = panelSiyah;
            txtIpAdresi.BorderStyle = BorderStyle.FixedSingle;
            txtIpAdresi.ForeColor = neonYesil;
            txtIpAdresi.Location = new Point(195, 23);
            txtIpAdresi.Size = new Size(115, 26);
            txtIpAdresi.Text = "127.0.0.1";

            lblIstemciPort.AutoSize = true;
            lblIstemciPort.Location = new Point(320, 26);
            lblIstemciPort.Text = "Port:";

            txtIstemciPort.BackColor = panelSiyah;
            txtIstemciPort.BorderStyle = BorderStyle.FixedSingle;
            txtIstemciPort.ForeColor = neonYesil;
            txtIstemciPort.Location = new Point(368, 23);
            txtIstemciPort.Size = new Size(76, 26);
            txtIstemciPort.Text = "5000";

            btnBaglan.BackColor = zumrutButon;
            btnBaglan.FlatStyle = FlatStyle.Flat;
            btnBaglan.ForeColor = Color.White;
            btnBaglan.Location = new Point(12, 56);
            btnBaglan.Size = new Size(210, 30);
            btnBaglan.Text = "Sunucuya Bağlan";
            btnBaglan.UseVisualStyleBackColor = false;

            btnBaglantiKes.BackColor = koyuKirmizi;
            btnBaglantiKes.Enabled = false;
            btnBaglantiKes.FlatStyle = FlatStyle.Flat;
            btnBaglantiKes.ForeColor = Color.White;
            btnBaglantiKes.Location = new Point(234, 56);
            btnBaglantiKes.Size = new Size(210, 30);
            btnBaglantiKes.Text = "Bağlantıyı Kes";
            btnBaglantiKes.UseVisualStyleBackColor = false;

            grpIstemci.Controls.Add(lblKullaniciAdi);
            grpIstemci.Controls.Add(txtKullaniciAdi);
            grpIstemci.Controls.Add(lblIp);
            grpIstemci.Controls.Add(txtIpAdresi);
            grpIstemci.Controls.Add(lblIstemciPort);
            grpIstemci.Controls.Add(txtIstemciPort);
            grpIstemci.Controls.Add(btnBaglan);
            grpIstemci.Controls.Add(btnBaglantiKes);

            // Durum Çubuğu
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Consolas", 10F, FontStyle.Bold);
            lblDurum.ForeColor = Color.SpringGreen;
            lblDurum.Location = new Point(16, 118);
            lblDurum.Text = "DURUM: Beklemede (Sunucu başlatın veya sunucuya bağlanın)";

            // Sohbet Alanı
            lblSohbetBaslik.AutoSize = true;
            lblSohbetBaslik.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            lblSohbetBaslik.ForeColor = neonYesil;
            lblSohbetBaslik.Location = new Point(16, 148);
            lblSohbetBaslik.Text = "> CANLI SOHBET AKIŞI";

            lstSohbet.BackColor = panelSiyah;
            lstSohbet.BorderStyle = BorderStyle.FixedSingle;
            lstSohbet.Font = new Font("Consolas", 10F);
            lstSohbet.ForeColor = neonYesil;
            lstSohbet.ItemHeight = 20;
            lstSohbet.Location = new Point(16, 170);
            lstSohbet.Size = new Size(555, 250);

            // Bağlı İstemciler Listesi
            lblIstemcilerBaslik.AutoSize = true;
            lblIstemcilerBaslik.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            lblIstemcilerBaslik.ForeColor = Color.MediumSpringGreen;
            lblIstemcilerBaslik.Location = new Point(585, 148);
            lblIstemcilerBaslik.Text = "> BAĞLI İSTEMCİLER (IP)";

            lstIstemciler.BackColor = panelSiyah;
            lstIstemciler.BorderStyle = BorderStyle.FixedSingle;
            lstIstemciler.Font = new Font("Consolas", 9.5F);
            lstIstemciler.ForeColor = Color.LightGreen;
            lstIstemciler.ItemHeight = 19;
            lstIstemciler.Location = new Point(585, 170);
            lstIstemciler.Size = new Size(245, 205);

            btnKaydet.BackColor = Color.FromArgb(25, 95, 65);
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(585, 384);
            btnKaydet.Size = new Size(245, 36);
            btnKaydet.Text = "Sohbeti Kaydet (.txt)";
            btnKaydet.UseVisualStyleBackColor = false;

            // Alt Mesaj Gönderme Satırı
            txtMesaj.BackColor = panelSiyah;
            txtMesaj.BorderStyle = BorderStyle.FixedSingle;
            txtMesaj.Font = new Font("Consolas", 11F);
            txtMesaj.ForeColor = neonYesil;
            txtMesaj.Location = new Point(16, 434);
            txtMesaj.Size = new Size(555, 29);

            btnGonder.BackColor = zumrutButon;
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.Font = new Font("Consolas", 10F, FontStyle.Bold);
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(585, 433);
            btnGonder.Size = new Size(135, 32);
            btnGonder.Text = "GÖNDER";
            btnGonder.UseVisualStyleBackColor = false;

            btnTemizle.BackColor = Color.FromArgb(55, 65, 60);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(728, 433);
            btnTemizle.Size = new Size(102, 32);
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = simsiyah;
            ClientSize = new Size(846, 482);
            Controls.Add(btnTemizle);
            Controls.Add(btnKaydet);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(lstIstemciler);
            Controls.Add(lblIstemcilerBaslik);
            Controls.Add(lstSohbet);
            Controls.Add(lblSohbetBaslik);
            Controls.Add(lblDurum);
            Controls.Add(grpIstemci);
            Controls.Add(grpSunucu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Matrix TCP/IP Telsiz & Chat Uygulaması - YMH219";
            grpSunucu.ResumeLayout(false);
            grpSunucu.PerformLayout();
            grpIstemci.ResumeLayout(false);
            grpIstemci.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpSunucu, grpIstemci;
        private Label lblSunucuPort, lblKullaniciAdi, lblIp, lblIstemciPort, lblDurum, lblSohbetBaslik, lblIstemcilerBaslik;
        private TextBox txtSunucuPort, txtKullaniciAdi, txtIpAdresi, txtIstemciPort, txtMesaj;
        private Button btnSunucuBaslat, btnSunucuDurdur, btnBaglan, btnBaglantiKes, btnGonder, btnKaydet, btnTemizle;
        private ListBox lstSohbet, lstIstemciler;
    }
}