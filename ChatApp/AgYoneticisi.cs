using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatApp
{
    public class SohbetSunucusu
    {
        private TcpListener? _dinleyici;
        private CancellationTokenSource? _iptalKaynagi;
        private readonly List<TcpClient> _bagliIstemciler = new List<TcpClient>();
        private readonly object _kilit = new object();

        public event Action<string>? MesajAlindi;
        public event Action<string>? IstemciBaglandi;
        public event Action<string>? IstemciAyrildi;
        public event Action<string>? HataOlustu;

        public bool CalisiyorMu { get; private set; }

        public async Task BaslatAsync(int port)
        {
            _iptalKaynagi = new CancellationTokenSource();
            _dinleyici = new TcpListener(IPAddress.Any, port);
            _dinleyici.Start();
            CalisiyorMu = true;

            try
            {
                while (!_iptalKaynagi.Token.IsCancellationRequested)
                {
                    TcpClient istemci = await _dinleyici.AcceptTcpClientAsync(_iptalKaynagi.Token);
                    lock (_kilit)
                    {
                        _bagliIstemciler.Add(istemci);
                    }
                    _ = IstemciyiDinleAsync(istemci, _iptalKaynagi.Token);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (CalisiyorMu)
                    HataOlustu?.Invoke($"Sunucu hatası: {ex.Message}");
            }
        }

        private async Task IstemciyiDinleAsync(TcpClient istemci, CancellationToken token)
        {
            string ipBilgisi = istemci.Client.RemoteEndPoint?.ToString() ?? "Bilinmeyen IP";
            string istemciEtiketi = ipBilgisi;

            try
            {
                using NetworkStream agAkisi = istemci.GetStream();
                using StreamReader okuyucu = new StreamReader(agAkisi, Encoding.UTF8);

                string? ilkSatir = await okuyucu.ReadLineAsync(token);
                if (!string.IsNullOrWhiteSpace(ilkSatir) && ilkSatir.StartsWith("JOIN|"))
                {
                    string kullaniciAdi = ilkSatir.Substring(5);
                    istemciEtiketi = $"{kullaniciAdi} ({ipBilgisi})";
                    IstemciBaglandi?.Invoke(istemciEtiketi);
                    string katilimMesaji = $"[{DateTime.Now:HH:mm:ss}] * {kullaniciAdi} sohbete katıldı.";
                    MesajAlindi?.Invoke(katilimMesaji);
                    await HerkeseGonderAsync(katilimMesaji);
                }

                while (!token.IsCancellationRequested && istemci.Connected)
                {
                    string? gelenVeri = await okuyucu.ReadLineAsync(token);
                    if (gelenVeri == null) break;

                    MesajAlindi?.Invoke(gelenVeri);
                    await HerkeseGonderAsync(gelenVeri);
                }
            }
            catch { }
            finally
            {
                lock (_kilit)
                {
                    _bagliIstemciler.Remove(istemci);
                }
                istemci.Close();
                IstemciAyrildi?.Invoke(istemciEtiketi);
                string ayrilisMesaji = $"[{DateTime.Now:HH:mm:ss}] * {istemciEtiketi} ayrıldı.";
                MesajAlindi?.Invoke(ayrilisMesaji);
                await HerkeseGonderAsync(ayrilisMesaji);
            }
        }

        public async Task HerkeseGonderAsync(string mesaj)
        {
            List<TcpClient> hedefListe;
            lock (_kilit)
            {
                hedefListe = new List<TcpClient>(_bagliIstemciler);
            }

            byte[] veri = Encoding.UTF8.GetBytes(mesaj + Environment.NewLine);
            foreach (var istemci in hedefListe)
            {
                try
                {
                    if (istemci.Connected)
                        await istemci.GetStream().WriteAsync(veri);
                }
                catch { }
            }
        }

        public void Durdur()
        {
            CalisiyorMu = false;
            _iptalKaynagi?.Cancel();
            _dinleyici?.Stop();

            lock (_kilit)
            {
                foreach (var istemci in _bagliIstemciler)
                    istemci.Close();
                _bagliIstemciler.Clear();
            }
        }
    }

    public class SohbetIstemcisi
    {
        private TcpClient? _istemci;
        private StreamWriter? _yazici;
        private CancellationTokenSource? _iptalKaynagi;

        public event Action<string>? MesajAlindi;
        public event Action? BaglantiKoptu;

        public bool BagliMi => _istemci != null && _istemci.Connected;

        public async Task BaglanAsync(string ip, int port, string kullaniciAdi)
        {
            _iptalKaynagi = new CancellationTokenSource();
            _istemci = new TcpClient();
            await _istemci.ConnectAsync(ip, port);

            NetworkStream agAkisi = _istemci.GetStream();
            _yazici = new StreamWriter(agAkisi, Encoding.UTF8) { AutoFlush = true };

            await _yazici.WriteLineAsync($"JOIN|{kullaniciAdi}");
            _ = SunucuyuDinleAsync(agAkisi, _iptalKaynagi.Token);
        }

        private async Task SunucuyuDinleAsync(NetworkStream agAkisi, CancellationToken token)
        {
            try
            {
                using StreamReader okuyucu = new StreamReader(agAkisi, Encoding.UTF8);
                while (!token.IsCancellationRequested)
                {
                    string? satir = await okuyucu.ReadLineAsync(token);
                    if (satir == null) break;
                    MesajAlindi?.Invoke(satir);
                }
            }
            catch { }
            finally
            {
                BaglantiKoptu?.Invoke();
            }
        }

        public async Task MesajGonderAsync(string kullaniciAdi, string icerik)
        {
            if (_yazici == null || !BagliMi) return;
            string formatliMesaj = $"[{DateTime.Now:HH:mm:ss}] {kullaniciAdi}: {icerik}";
            await _yazici.WriteLineAsync(formatliMesaj);
        }

        public void BaglantiyiKes()
        {
            _iptalKaynagi?.Cancel();
            _yazici?.Close();
            _istemci?.Close();
        }
    }
}