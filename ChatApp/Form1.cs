using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ChatApp
{
    public partial class Form1 : Form
    {
        private readonly SohbetSunucusu _sunucu = new SohbetSunucusu();
        private readonly SohbetIstemcisi _istemci = new SohbetIstemcisi();

        public Form1()
        {
            InitializeComponent();
            OlaylariBagla();
        }

        private void OlaylariBagla()
        {
            btnSunucuBaslat.Click += BtnSunucuBaslat_Click;
            btnSunucuDurdur.Click += BtnSunucuDurdur_Click;
            btnBaglan.Click += BtnBaglan_Click;
            btnBaglantiKes.Click += BtnBaglantiKes_Click;
            btnGonder.Click += BtnGonder_Click;
            btnKaydet.Click += BtnKaydet_Click;
            btnTemizle.Click += (s, e) => lstSohbet.Items.Clear();

            txtMesaj.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    BtnGonder_Click(null, EventArgs.Empty);
                }
            };

            // Sunucu olayları
            _sunucu.MesajAlindi += mesaj => ArayuzeEkle(mesaj);
            _sunucu.IstemciBaglandi += bilgi => ArayuzGuncelle(() => lstIstemciler.Items.Add(bilgi));
            _sunucu.IstemciAyrildi += bilgi => ArayuzGuncelle(() => lstIstemciler.Items.Remove(bilgi));
            _sunucu.HataOlustu += hata => ArayuzGuncelle(() =>
                MessageBox.Show(hata, "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error));

            // İstemci olayları
            _istemci.MesajAlindi += mesaj => ArayuzeEkle(mesaj);
            _istemci.BaglantiKoptu += () => ArayuzGuncelle(() =>
            {
                btnBaglan.Enabled = true;
                btnBaglantiKes.Enabled = false;
                lblDurum.Text = "DURUM: Sunucu ile bağlantı kesildi.";
                lblDurum.ForeColor = Color.Salmon;
            });

            this.FormClosing += (s, e) =>
            {
                _istemci.BaglantiyiKes();
                _sunucu.Durdur();
            };
        }

        private void ArayuzGuncelle(Action islem)
        {
            if (InvokeRequired) Invoke(islem);
            else islem();
        }

        private void ArayuzeEkle(string mesaj)
        {
            ArayuzGuncelle(() =>
            {
                lstSohbet.Items.Add(mesaj);
                lstSohbet.TopIndex = lstSohbet.Items.Count - 1;
            });
        }

        private async void BtnSunucuBaslat_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtSunucuPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port numarası girin (örn: 5000).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnSunucuBaslat.Enabled = false;
                btnSunucuDurdur.Enabled = true;
                lblDurum.Text = $"DURUM: Sunucu Aktif (Port: {port}) - İstemci bekleniyor...";
                lblDurum.ForeColor = Color.Lime;
                ArayuzeEkle($"[{DateTime.Now:HH:mm:ss}] [SİSTEM] Sunucu {port} portunda başlatıldı.");

                await _sunucu.BaslatAsync(port);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sunucu başlatılamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSunucuBaslat.Enabled = true;
                btnSunucuDurdur.Enabled = false;
            }
        }

        private void BtnSunucuDurdur_Click(object? sender, EventArgs e)
        {
            _sunucu.Durdur();
            lstIstemciler.Items.Clear();
            btnSunucuBaslat.Enabled = true;
            btnSunucuDurdur.Enabled = false;
            lblDurum.Text = "DURUM: Sunucu Durduruldu.";
            lblDurum.ForeColor = Color.Salmon;
            ArayuzeEkle($"[{DateTime.Now:HH:mm:ss}] [SİSTEM] Sunucu durduruldu.");
        }

        private async void BtnBaglan_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtIstemciPort.Text, out int port))
            {
                MessageBox.Show("Geçerli bir port girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnBaglan.Enabled = false;
                lblDurum.Text = "DURUM: Sunucuya bağlanılıyor...";
                await _istemci.BaglanAsync(txtIpAdresi.Text.Trim(), port, txtKullaniciAdi.Text.Trim());

                btnBaglantiKes.Enabled = true;
                lblDurum.Text = $"DURUM: Bağlandı ({txtIpAdresi.Text}:{port})";
                lblDurum.ForeColor = Color.MediumSpringGreen;
            }
            catch (Exception ex)
            {
                btnBaglan.Enabled = true;
                lblDurum.Text = "DURUM: Bağlantı başarısız!";
                lblDurum.ForeColor = Color.Salmon;
                MessageBox.Show($"Sunucuya bağlanılamadı:\n{ex.Message}", "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBaglantiKes_Click(object? sender, EventArgs e)
        {
            _istemci.BaglantiyiKes();
            btnBaglan.Enabled = true;
            btnBaglantiKes.Enabled = false;
            lblDurum.Text = "DURUM: Bağlantı kesildi.";
            lblDurum.ForeColor = Color.Salmon;
        }

        private async void BtnGonder_Click(object? sender, EventArgs e)
        {
            string mesaj = txtMesaj.Text.Trim();
            if (string.IsNullOrEmpty(mesaj)) return;

            if (_istemci.BagliMi)
            {
                await _istemci.MesajGonderAsync(txtKullaniciAdi.Text.Trim(), mesaj);
                txtMesaj.Clear();
            }
            else if (_sunucu.CalisiyorMu)
            {
                string sunucuMesaji = $"[{DateTime.Now:HH:mm:ss}] [SUNUCU]: {mesaj}";
                ArayuzeEkle(sunucuMesaji);
                await _sunucu.HerkeseGonderAsync(sunucuMesaji);
                txtMesaj.Clear();
            }
            else
            {
                MessageBox.Show("Mesaj göndermek için önce sunucuyu başlatın veya bir sunucuya bağlanın.", "Bağlantı Yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (lstSohbet.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"SohbetGecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var satirlar = new List<string> { "=== MATRIX TCP/IP SOHBET KAYDI ===" };
                foreach (var item in lstSohbet.Items)
                    satirlar.Add(item.ToString()!);

                File.WriteAllLines(sfd.FileName, satirlar);
                MessageBox.Show("Sohbet geçmişi kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}