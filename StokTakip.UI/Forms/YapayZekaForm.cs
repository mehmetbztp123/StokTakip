using System.Text;
using DevExpress.XtraEditors;
using StokTakip.Business.Concrete;
using StokTakip.Business.Dto;
using StokTakip.Business.YapayZeka;
using StokTakip.DataAccess;
using StokTakip.DataAccess.Concrete;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Forms
{
    /// <summary>
    /// Yapay zekâ destekli stok asistanı: kritik stok analizi, sipariş önerisi
    /// ve stok verisi hakkında doğal dille soru-cevap.
    /// </summary>
    public class YapayZekaForm : XtraForm
    {
        private readonly StokAsistani _asistan;
        private readonly CancellationTokenSource _iptal = new();

        private readonly MemoEdit _memoYanit = new() { Dock = DockStyle.Fill };
        private readonly TextEdit _txtSoru = new();
        private readonly SimpleButton _btnAnaliz = new();
        private readonly SimpleButton _btnSor = new();
        private readonly MarqueeProgressBarControl _ilerleme = new();
        private readonly LabelControl _lblDurum = new();

        public YapayZekaForm()
        {
            // Arayüz (IYapayZekaServisi) üzerinden çalışılır; sağlayıcı değiştirmek kolaydır.
            IYapayZekaServisi yz = new OllamaServisi(UygulamaAyarlari.OllamaAdres, UygulamaAyarlari.OllamaModel);
            _asistan = new StokAsistani(yz);

            Text = "Yapay Zekâ Asistanı";
            Size = new Size(950, 640);
            ArayuzuOlustur();

            Load += async (s, e) => await DurumuGosterAsync();
            FormClosing += (s, e) => _iptal.Cancel();
            FormClosed += (s, e) => _iptal.Dispose();
        }

        private void ArayuzuOlustur()
        {
            // --- Üst bölüm: analiz butonu ve bilgi ---
            var ust = new PanelControl { Dock = DockStyle.Top, Height = 60 };
            _btnAnaliz.Text = "Stok Analizi ve Sipariş Önerisi";
            _btnAnaliz.Size = new Size(260, 38);
            _btnAnaliz.Location = new Point(10, 11);
            _btnAnaliz.ImageOptions.SvgImage = Ikonlar.Getir("asistan_beyaz");
            _btnAnaliz.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Primary;
            _btnAnaliz.Appearance.ForeColor = Color.White;
            _btnAnaliz.Appearance.Options.UseBackColor = true;
            _btnAnaliz.Appearance.Options.UseForeColor = true;
            _btnAnaliz.Click += async (s, e) => await AnalizYapAsync();

            _lblDurum.Location = new Point(285, 22);
            _lblDurum.Text = $"Model: {_asistan.SaglayiciAdi}";

            _ilerleme.Size = new Size(160, 18);
            _ilerleme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _ilerleme.Visible = false;
            ust.Resize += (s, e) => _ilerleme.Location = new Point(ust.Width - _ilerleme.Width - 12, 21);

            ust.Controls.AddRange(new Control[] { _btnAnaliz, _lblDurum, _ilerleme });

            // --- Orta: yanıt alanı ---
            _memoYanit.Properties.ReadOnly = true;
            _memoYanit.Properties.ScrollBars = ScrollBars.Vertical;
            _memoYanit.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
            _memoYanit.Text =
                "Merhaba! Stok verilerinize bakarak yardımcı olabilirim.\r\n\r\n" +
                "• Üstteki butonla kritik stokların analizini ve sipariş önerisi alabilirsiniz.\r\n" +
                "• Aşağıya serbest bir soru yazabilirsiniz. Örnek:\r\n" +
                "   - \"Hangi kategoride stok değeri en yüksek?\"\r\n" +
                "   - \"Bu hafta en çok çıkış yapılan ürün hangisi?\"\r\n" +
                "   - \"Stoğu 10'un altında olan elektronik ürünleri listele.\"";

            // --- Alt: soru alanı ---
            var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 56 };
            _txtSoru.Properties.NullValuePrompt = "Stoklarınızla ilgili bir soru yazın ve Enter'a basın...";
            _txtSoru.Location = new Point(10, 14);
            _txtSoru.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            _txtSoru.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await SoruSorAsync();
                }
            };

            _btnSor.Text = "Sor";
            _btnSor.Size = new Size(100, 30);
            _btnSor.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            _btnSor.ImageOptions.SvgImage = Ikonlar.Getir("gonder");
            _btnSor.Click += async (s, e) => await SoruSorAsync();

            alt.Resize += (s, e) =>
            {
                _btnSor.Location = new Point(alt.Width - _btnSor.Width - 10, 12);
                _txtSoru.Width = _btnSor.Left - 20;
            };
            alt.Controls.AddRange(new Control[] { _txtSoru, _btnSor });

            Controls.Add(_memoYanit);
            Controls.Add(alt);
            Controls.Add(ust);
        }

        /// <summary>Ekran açılınca Ollama'nın ve modelin hazır olup olmadığını gösterir.</summary>
        private async Task DurumuGosterAsync()
        {
            _lblDurum.Text = "Yapay zekâ servisi kontrol ediliyor...";
            var (hazir, mesaj) = await _asistan.DurumKontrolAsync(_iptal.Token);
            if (IsDisposed) return;

            _lblDurum.Text = (hazir ? "● " : "○ ") + mesaj;
            _lblDurum.Appearance.ForeColor = hazir ? Renkler.Zumrut : Renkler.Gul;
        }

        private static (List<UrunListeDto> urunler, List<HareketListeDto> hareketler) VeriGetir()
        {
            using var db = new StokTakipContext();
            var urunler = new UrunService(new UrunRepository(db)).ListeGetir();
            var hareketler = new StokHareketService(new StokHareketRepository(db), new UrunRepository(db)).SonHareketler(100);
            return (urunler, hareketler);
        }

        private async Task AnalizYapAsync()
        {
            await CalistirAsync("Stok analizi hazırlanıyor...", () =>
            {
                var (urunler, hareketler) = VeriGetir();
                return _asistan.StokAnaliziYapAsync(urunler, hareketler, _iptal.Token);
            });
        }

        private async Task SoruSorAsync()
        {
            string soru = _txtSoru.Text.Trim();
            if (soru.Length < 3)
            {
                Mesaj.Uyari("Lütfen bir soru yazın.");
                return;
            }

            await CalistirAsync($"Soru: {soru}\r\n\r\nYanıt hazırlanıyor...", () =>
            {
                var (urunler, hareketler) = VeriGetir();
                return _asistan.SoruSorAsync(soru, urunler, hareketler, _iptal.Token);
            }, baslik: $"SORU: {soru}");
        }

        /// <summary>
        /// Yapay zekâ çağrısı sırasında arayüzü kilitler; cevap üretildikçe
        /// parça parça ekrana yazılır (kullanıcı beklerken boş ekran görmez).
        /// </summary>
        private async Task CalistirAsync(string bekleme, Func<IAsyncEnumerable<string>> islem, string? baslik = null)
        {
            ButonlariAyarla(false);
            _memoYanit.Text = bekleme + "\r\n(İlk cevap birkaç saniye ile birkaç dakika arasında sürebilir; cevap yazıldıkça burada görünecek.)";
            string onEk = baslik != null ? baslik + "\r\n\r\n" : string.Empty;
            var biriken = new StringBuilder();
            var sonGuncelleme = DateTime.MinValue;

            try
            {
                await foreach (var parca in islem())
                {
                    biriken.Append(parca);

                    // Her parçada değil, en fazla saniyede ~10 kez ekranı güncelle (titremeyi önler)
                    if ((DateTime.Now - sonGuncelleme).TotalMilliseconds > 100)
                    {
                        EkranaYaz(onEk + OllamaServisi.MetniTemizle(biriken.ToString()));
                        sonGuncelleme = DateTime.Now;
                    }
                }

                string sonuc = OllamaServisi.MetniTemizle(biriken.ToString());
                EkranaYaz(onEk + (string.IsNullOrWhiteSpace(sonuc) ? "(Boş yanıt)" : sonuc));
                _txtSoru.Text = string.Empty;
            }
            catch (OperationCanceledException)
            {
                // Form kapatıldı, bir şey yapma
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    _memoYanit.Text = "İşlem başarısız oldu.";
                    Mesaj.Hata(ex);
                }
            }
            finally
            {
                if (!IsDisposed) ButonlariAyarla(true);
            }
        }

        private void EkranaYaz(string metin)
        {
            if (IsDisposed) return;
            _memoYanit.Text = metin.Replace("\r\n", "\n").Replace("\n", "\r\n");
            _memoYanit.SelectionStart = _memoYanit.Text.Length;
            _memoYanit.ScrollToCaret();
        }

        private void ButonlariAyarla(bool aktif)
        {
            _btnAnaliz.Enabled = _btnSor.Enabled = _txtSoru.Enabled = aktif;
            _ilerleme.Visible = !aktif;
        }
    }
}
