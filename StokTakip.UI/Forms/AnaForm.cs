using System.Globalization;
using DevExpress.XtraBars;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using StokTakip.Business.Concrete;
using StokTakip.DataAccess;
using StokTakip.DataAccess.Concrete;
using StokTakip.UI.Raporlar;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Forms
{
    /// <summary>
    /// Uygulamanın ana penceresi (Fluent Design):
    /// solda daraltılabilir menü, üstte başlık çubuğu (özet + tema seçimi),
    /// ortada seçilen ekranın gösterildiği içerik alanı.
    /// </summary>
    public class AnaForm : FluentDesignForm
    {
        private readonly FluentDesignFormContainer _icerik = new() { Dock = DockStyle.Fill };
        private readonly AccordionControl _menu = new() { Dock = DockStyle.Left, Width = 250 };
        private readonly FluentDesignFormControl _baslikCubugu = new();
        private readonly FluentFormDefaultManager _yonetici = new();
        private readonly BarStaticItem _lblOzet = new();

        // Açılan ekranlar saklanır; menüden tekrar seçilince yeniden oluşturulmaz
        private readonly Dictionary<Type, Form> _ekranlar = new();
        private AccordionControlElement? _seciliOge;

        public AnaForm()
        {
            Text = "StokTakip - Envanter Yönetim Sistemi";
            Icon = Gorseller.UygulamaIkonu ?? Icon;
            Size = new Size(1360, 840);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            BaslikCubugunuOlustur();
            MenuyuOlustur();

            Controls.Add(_icerik);
            Controls.Add(_menu);
            Controls.Add(_baslikCubugu);
            ControlContainer = _icerik;
            NavigationControl = _menu;
            FluentDesignFormControl = _baslikCubugu;

            Load += (s, e) =>
            {
                OzetiGuncelle();
                EkranGoster(() => new GostergePaneliForm());
            };
            Bildirim.VeriDegisti += (s, e) => OzetiGuncelle();
        }

        // ------------------------------------------------------------------
        // Başlık çubuğu
        // ------------------------------------------------------------------
        private void BaslikCubugunuOlustur()
        {
            _yonetici.Form = this;
            _baslikCubugu.FluentDesignForm = this;
            _baslikCubugu.Manager = _yonetici;

            var temaSecici = new SkinDropDownButtonItem { Caption = "Tema" };
            _lblOzet.Alignment = BarItemLinkAlignment.Right;
            temaSecici.Alignment = BarItemLinkAlignment.Right;

            _baslikCubugu.Items.AddRange(new BarItem[] { _lblOzet, temaSecici });
            _baslikCubugu.TitleItemLinks.Add(_lblOzet);
            _baslikCubugu.TitleItemLinks.Add(temaSecici);
        }

        // ------------------------------------------------------------------
        // Sol menü
        // ------------------------------------------------------------------
        private void MenuyuOlustur()
        {
            _menu.ViewType = AccordionControlViewType.HamburgerMenu;
            _menu.AllowItemSelection = true;
            _menu.ShowFilterControl = ShowFilterControl.Never;

            var genel = Grup("Genel");
            var panel = Oge(genel, "Gösterge Paneli", "panel", () => EkranGoster(() => new GostergePaneliForm()));

            var tanimlar = Grup("Stok Tanımları");
            Oge(tanimlar, "Ürünler", "urun", () => EkranGoster(() => new UrunListeForm()));
            Oge(tanimlar, "Kategoriler", "kategori", () => EkranGoster(() => new KategoriForm()));
            Oge(tanimlar, "Tedarikçiler", "tedarikci", () => EkranGoster(() => new TedarikciForm()));

            var hareketler = Grup("Stok Hareketleri");
            Oge(hareketler, "Stok Girişi", "giris", () => HareketAc(true), secilebilir: false);
            Oge(hareketler, "Stok Çıkışı", "cikis", () => HareketAc(false), secilebilir: false);
            Oge(hareketler, "Hareket Geçmişi", "gecmis", () => EkranGoster(() => new HareketGecmisiForm()));

            var raporlar = Grup("Raporlar (PDF)");
            Oge(raporlar, "Stok Durum Raporu", "rapor", RaporGosterici.StokDurumu, secilebilir: false);
            Oge(raporlar, "Kritik Stok Raporu", "rapor", RaporGosterici.KritikStok, secilebilir: false);
            Oge(raporlar, "Hareket Raporu (30 gün)", "rapor", () => RaporGosterici.Hareketler(30), secilebilir: false);

            var yz = Grup("Yapay Zekâ");
            Oge(yz, "Stok Asistanı", "asistan", () => EkranGoster(() => new YapayZekaForm()));

            _menu.Elements.AddRange(new[] { genel, tanimlar, hareketler, raporlar, yz });
            _menu.SelectedElement = _seciliOge = panel;
        }

        private static AccordionControlElement Grup(string metin) => new()
        {
            Text = metin,
            Style = ElementStyle.Group,
            Expanded = true
        };

        private AccordionControlElement Oge(AccordionControlElement grup, string metin, string ikon,
                                                   Action tiklandi, bool secilebilir = true)
        {
            var oge = new AccordionControlElement
            {
                Text = metin,
                Style = ElementStyle.Item
            };
            oge.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
            oge.ImageOptions.SvgImageSize = new Size(22, 22);
            oge.Click += (s, e) =>
            {
                if (secilebilir)
                {
                    _seciliOge = oge;
                    tiklandi();
                }
                else
                {
                    // Diyalog açan öğeler (Stok Girişi/Çıkışı) seçili kalmaz,
                    // vurgu açık olan ekranın öğesine geri döner.
                    tiklandi();
                    _menu.SelectedElement = _seciliOge;
                }
            };
            grup.Elements.Add(oge);
            return oge;
        }

        // ------------------------------------------------------------------
        // Ekran yönetimi
        // ------------------------------------------------------------------
        /// <summary>
        /// İstenen ekranı içerik alanında gösterir. Ekran daha önce açıldıysa
        /// aynı örnek tekrar kullanılır (generic metot).
        /// </summary>
        private void EkranGoster<T>(Func<T> olustur) where T : Form
        {
            if (!_ekranlar.TryGetValue(typeof(T), out var ekran) || ekran.IsDisposed)
            {
                ekran = olustur();
                ekran.TopLevel = false;
                ekran.FormBorderStyle = FormBorderStyle.None;
                ekran.Dock = DockStyle.Fill;
                _icerik.Controls.Add(ekran);
                _ekranlar[typeof(T)] = ekran;
                ekran.Show();
            }

            ekran.BringToFront();
            Text = $"StokTakip - {ekran.Text}";
        }

        private void HareketAc(bool giris)
        {
            using var frm = new StokHareketForm(giris, null);
            if (frm.ShowDialog(this) == DialogResult.OK)
                Bildirim.Yayinla(this);
        }

        private void OzetiGuncelle()
        {
            try
            {
                using var db = new StokTakipContext();
                var liste = new UrunService(new UrunRepository(db)).ListeGetir();
                int kritik = liste.Count(u => u.KritikSeviyede);
                decimal toplamDeger = liste.Sum(u => u.StokDegeri);

                _lblOzet.Caption =
                    $"{liste.Count} ürün   •   {kritik} kritik   •   " +
                    $"{toplamDeger.ToString("c0", CultureInfo.CurrentCulture)}";
            }
            catch
            {
                _lblOzet.Caption = "Özet bilgiler alınamadı";
            }
        }
    }
}
