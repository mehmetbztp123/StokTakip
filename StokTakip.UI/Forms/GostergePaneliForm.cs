using System.Globalization;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using StokTakip.Business.Concrete;
using StokTakip.Business.Dto;
using StokTakip.DataAccess;
using StokTakip.DataAccess.Concrete;
using StokTakip.UI.Kontroller;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Forms
{
    /// <summary>
    /// Açılış ekranı: özet kartlar, kategori dağılımı ve günlük hareket grafikleri,
    /// kritik stoktaki ürünlerin listesi.
    /// </summary>
    public class GostergePaneliForm : XtraForm
    {
        private readonly BaslikBandi _bant = new() { AltBaslik = "Stoklarınızın genel durumu" };

        private readonly KpiKarti _kartUrun = new() { Baslik = "Toplam Ürün", Renk1 = Renkler.Civit, Renk2 = Renkler.Gok };
        private readonly KpiKarti _kartKritik = new() { Baslik = "Kritik Stok", Renk1 = Renkler.Gul, Renk2 = Color.FromArgb(251, 113, 133) };
        private readonly KpiKarti _kartDeger = new() { Baslik = "Toplam Stok Değeri", Renk1 = Renkler.Zumrut, Renk2 = Color.FromArgb(52, 211, 153) };
        private readonly KpiKarti _kartHareket = new() { Baslik = "Son 7 Gün Hareket", Renk1 = Renkler.Kehribar, Renk2 = Color.FromArgb(251, 191, 36) };

        private readonly ChartControl _grafikKategori = new() { Dock = DockStyle.Fill };
        private readonly ChartControl _grafikGunluk = new() { Dock = DockStyle.Fill };
        private readonly GridControl _gridKritik = new() { Dock = DockStyle.Fill };
        private readonly GridView _viewKritik;
        private bool _kolonlarHazir;

        public GostergePaneliForm()
        {
            Text = "Gösterge Paneli";
            _viewKritik = GridYardimcisi.Olustur(_gridKritik, duzenlenebilir: false);
            _viewKritik.OptionsView.ShowGroupPanel = false;
            _viewKritik.OptionsView.ShowAutoFilterRow = false;
            _viewKritik.OptionsFind.AlwaysVisible = false;
            _viewKritik.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == nameof(UrunListeDto.StokMiktari))
                {
                    e.Appearance.ForeColor = Renkler.Gul;
                    e.Appearance.FontStyleDelta = FontStyle.Bold;
                }
            };

            ArayuzuOlustur();

            Load += (s, e) => Yukle();
            Bildirim.VeriDegisti += Bildirim_VeriDegisti;
            FormClosed += (s, e) => Bildirim.VeriDegisti -= Bildirim_VeriDegisti;
        }

        private void Bildirim_VeriDegisti(object? sender, EventArgs e) => Yukle();

        private void ArayuzuOlustur()
        {
            var ana = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12),
                AutoScroll = true
            };
            ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));   // bant
            ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));   // kartlar
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100));    // grafikler + liste

            _bant.Dock = DockStyle.Fill;
            ana.Controls.Add(_bant, 0, 0);

            // ---- KPI kartları ----
            var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = Padding.Empty };
            for (int i = 0; i < 4; i++)
                kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            foreach (var (kart, sira) in new[] { (_kartUrun, 0), (_kartKritik, 1), (_kartDeger, 2), (_kartHareket, 3) })
            {
                kart.Dock = DockStyle.Fill;
                kartlar.Controls.Add(kart, sira, 0);
            }
            ana.Controls.Add(kartlar, 0, 1);

            // ---- Alt bölüm: solda iki grafik, sağda kritik stok listesi ----
            var alt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = Padding.Empty };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            alt.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            alt.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            alt.Controls.Add(KartIcinde("Kategorilere Göre Stok Değeri", _grafikKategori), 0, 0);
            alt.Controls.Add(KartIcinde("Son 14 Gün Giriş / Çıkış", _grafikGunluk), 0, 1);
            var kritikKart = KartIcinde("Sipariş Verilmesi Gereken Ürünler", _gridKritik);
            alt.Controls.Add(kritikKart, 1, 0);
            alt.SetRowSpan(kritikKart, 2);

            ana.Controls.Add(alt, 0, 2);
            Controls.Add(ana);

            GrafikleriHazirla();
        }

        /// <summary>Bir içeriği başlıklı, çerçeveli bir gruba yerleştirir.</summary>
        private static GroupControl KartIcinde(string baslik, Control icerik)
        {
            var grup = new GroupControl { Text = baslik, Dock = DockStyle.Fill, Margin = new Padding(8) };
            grup.AppearanceCaption.FontStyleDelta = FontStyle.Bold;
            grup.Controls.Add(icerik);
            return grup;
        }

        private void GrafikleriHazirla()
        {
            foreach (var grafik in new[] { _grafikKategori, _grafikGunluk })
            {
                grafik.BorderOptions.Visibility = DefaultBoolean.False;
                grafik.Legend.Visibility = DefaultBoolean.True;
                grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right;
            }
            _grafikGunluk.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            _grafikGunluk.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside;
            _grafikGunluk.Legend.Direction = LegendDirection.LeftToRight;
        }

        private void Yukle()
        {
            try
            {
                using var db = new StokTakipContext();
                var urunServisi = new UrunService(new UrunRepository(db));
                var hareketServisi = new StokHareketService(new StokHareketRepository(db), new UrunRepository(db));

                var urunler = urunServisi.ListeGetir();
                var kritikler = urunler.Where(u => u.KritikSeviyede).OrderBy(u => u.StokMiktari).ToList();
                var gunluk = hareketServisi.GunlukOzet(14);
                int son7Gun = gunluk.Skip(7).Sum(g => g.HareketSayisi);

                // Kartlar
                _kartUrun.Deger = urunler.Count.ToString("N0");
                _kartUrun.Aciklama = $"{urunler.Select(u => u.Kategori).Distinct().Count()} kategoride";
                _kartKritik.Deger = kritikler.Count.ToString("N0");
                _kartKritik.Aciklama = kritikler.Count == 0 ? "Tüm stoklar yeterli" : "ürün sipariş bekliyor";
                _kartDeger.Deger = urunler.Sum(u => u.StokDegeri).ToString("c0", CultureInfo.CurrentCulture);
                _kartDeger.Aciklama = $"{urunler.Sum(u => u.StokMiktari):N0} adet ürün depoda";
                _kartHareket.Deger = son7Gun.ToString("N0");
                _kartHareket.Aciklama = "giriş ve çıkış işlemi";

                KategoriGrafiginiDoldur(urunServisi.KategoriOzetleri());
                GunlukGrafigiDoldur(gunluk);

                // Kritik stok listesi
                _gridKritik.DataSource = kritikler;
                if (!_kolonlarHazir)
                {
                    if (_viewKritik.Columns.Count == 0) _viewKritik.PopulateColumns();
                    GridYardimcisi.Gizle(_viewKritik,
                        nameof(UrunListeDto.Id), nameof(UrunListeDto.KritikSeviyede), nameof(UrunListeDto.Tedarikci),
                        nameof(UrunListeDto.BirimFiyat), nameof(UrunListeDto.StokDegeri), nameof(UrunListeDto.Kategori));
                    GridYardimcisi.Kolon(_viewKritik, nameof(UrunListeDto.Kod), "Kod");
                    GridYardimcisi.Kolon(_viewKritik, nameof(UrunListeDto.Ad), "Ürün");
                    GridYardimcisi.Kolon(_viewKritik, nameof(UrunListeDto.StokMiktari), "Stok");
                    GridYardimcisi.Kolon(_viewKritik, nameof(UrunListeDto.KritikStok), "Kritik");
                    _kolonlarHazir = true;
                }
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void KategoriGrafiginiDoldur(List<KategoriOzetDto> ozet)
        {
            _grafikKategori.Series.Clear();
            var seri = new Series("Stok Değeri", ViewType.Doughnut);
            foreach (var k in ozet)
                seri.Points.Add(new SeriesPoint(k.Kategori, (double)k.StokDegeri));

            seri.LabelsVisibility = DefaultBoolean.True;
            seri.Label.TextPattern = "{VP:p0}";
            seri.LegendTextPattern = "{A}";
            _grafikKategori.Series.Add(seri);
        }

        private void GunlukGrafigiDoldur(List<GunlukHareketDto> gunluk)
        {
            _grafikGunluk.Series.Clear();
            var giris = new Series("Giriş", ViewType.Bar);
            var cikis = new Series("Çıkış", ViewType.Bar);

            foreach (var g in gunluk)
            {
                string gun = g.Gun.ToString("dd MMM");
                giris.Points.Add(new SeriesPoint(gun, g.GirisMiktari));
                cikis.Points.Add(new SeriesPoint(gun, g.CikisMiktari));
            }

            giris.View.Color = Renkler.Zumrut;
            cikis.View.Color = Renkler.Gul;
            _grafikGunluk.Series.Add(giris);
            _grafikGunluk.Series.Add(cikis);
        }
    }
}
