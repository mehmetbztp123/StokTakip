using System.IO;
using DevExpress.Data;
using DevExpress.Images;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using StokTakip.Business.Exceptions;
using StokTakip.Business.YapayZeka;

namespace StokTakip.UI.Yardimcilar
{
    /// <summary>appsettings.json'dan okunan uygulama ayarları.</summary>
    public static class UygulamaAyarlari
    {
        public static string OllamaAdres { get; set; } = "http://localhost:11434";
        public static string OllamaModel { get; set; } = "qwen3:8b";
    }

    /// <summary>
    /// Bir formda veri değiştiğinde (ör. stok girişi) diğer açık formların
    /// kendini yenilemesi için basit bir olay (event) mekanizması.
    /// </summary>
    public static class Bildirim
    {
        public static event EventHandler? VeriDegisti;
        public static void Yayinla(object? gonderen) => VeriDegisti?.Invoke(gonderen, EventArgs.Empty);
    }

    /// <summary>Kullanıcıya gösterilen mesajlar tek yerden yönetilir.</summary>
    public static class Mesaj
    {
        public static void Bilgi(string metin) =>
            XtraMessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Uyari(string metin) =>
            XtraMessageBox.Show(metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static bool Onay(string metin) =>
            XtraMessageBox.Show(metin, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static void Hata(Exception ex)
        {
            if (ex is IsKuraliException)
                Uyari(HataMetni(ex));
            else
                XtraMessageBox.Show(HataMetni(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static string HataMetni(Exception ex) => ex switch
        {
            IsKuraliException ik => string.Join(Environment.NewLine, ik.Hatalar.Select(h => "• " + h)),
            YapayZekaException yz => yz.Message,
            DbUpdateException db => "Veritabanına kaydedilirken hata oluştu:\n" + db.GetBaseException().Message,
            _ => ex.Message
        };
    }

    /// <summary>Uygulamanın logo ve ikon dosyaları (Assets klasörü).</summary>
    public static class Gorseller
    {
        private static readonly string Klasor = Path.Combine(AppContext.BaseDirectory, "Assets");

        private static Image? Yukle(string dosya)
        {
            try
            {
                string yol = Path.Combine(Klasor, dosya);
                if (!File.Exists(yol)) return null;
                // Dosyayı kilitlememek için önce belleğe kopyalanır
                using var akis = new MemoryStream(File.ReadAllBytes(yol));
                return Image.FromStream(akis);
            }
            catch { return null; }
        }

        public static Image? IkonResmi { get; } = Yukle("logo_ikon.png");
        public static Image? YatayLogoAcik { get; } = Yukle("logo_yatay_acik.png");

        public static Icon? UygulamaIkonu
        {
            get
            {
                try
                {
                    string yol = Path.Combine(Klasor, "logo.ico");
                    return File.Exists(yol) ? new Icon(yol) : null;
                }
                catch { return null; }
            }
        }
    }

    /// <summary>Logodan türetilen marka renkleri.</summary>
    public static class Renkler
    {
        public static readonly Color Civit = Color.FromArgb(79, 70, 229);     // #4F46E5
        public static readonly Color Gok = Color.FromArgb(14, 165, 233);      // #0EA5E9
        public static readonly Color Zumrut = Color.FromArgb(5, 150, 105);    // #059669
        public static readonly Color Gul = Color.FromArgb(225, 29, 72);       // #E11D48
        public static readonly Color Kehribar = Color.FromArgb(217, 119, 6);  // #D97706
        public static readonly Color Lacivert = Color.FromArgb(49, 46, 129);  // #312E81
        public static readonly Color Camgobegi = Color.FromArgb(14, 116, 144); // #0E7490
    }

    /// <summary>DevExpress'in hazır SVG ikon kütüphanesinden ikon getirir.</summary>
    public static class Ikonlar
    {
        private static readonly string IkonKlasoru = Path.Combine(AppContext.BaseDirectory, "Assets", "ikonlar");
        private static readonly Dictionary<string, SvgImage?> Onbellek = new();

        /// <summary>
        /// Önce uygulamanın kendi ikonlarına (Assets/ikonlar/ad.svg) bakar; bulamazsa
        /// DevExpress'in hazır ikon kütüphanesini dener. Ör: Getir("urun"), Getir("ekle_beyaz")
        /// </summary>
        public static SvgImage? Getir(string ad)
        {
            if (Onbellek.TryGetValue(ad, out var hazir)) return hazir;

            SvgImage? ikon = null;
            try
            {
                string yol = Path.Combine(IkonKlasoru, ad + ".svg");
                if (File.Exists(yol))
                    ikon = SvgImage.FromFile(yol);
                else
                    ikon = ImageResourceCache.Default.GetSvgImage($"svgimages/{ad.ToLowerInvariant()}.svg");
            }
            catch { /* ikon bulunamazsa buton ikonsuz görünür, uygulama çalışmaya devam eder */ }

            Onbellek[ad] = ikon;
            return ikon;
        }
    }

    /// <summary>GridControl için ortak ayarlar.</summary>
    public static class GridYardimcisi
    {
        public static GridView Olustur(GridControl grid, bool duzenlenebilir)
        {
            var view = new GridView();
            grid.MainView = view;
            grid.ViewCollection.Add(view);
            view.GridControl = grid;
            grid.ShowOnlyPredefinedDetails = true;

            view.OptionsBehavior.Editable = duzenlenebilir;
            view.OptionsView.ShowAutoFilterRow = true;
            view.OptionsView.ShowGroupPanel = true;
            view.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            view.OptionsFind.AlwaysVisible = true;
            view.OptionsView.ColumnAutoWidth = true;
            view.OptionsSelection.EnableAppearanceFocusedCell = duzenlenebilir;
            view.OptionsDetail.EnableMasterViewMode = false;

            // Modern görünüm: ferah satırlar, dikey çizgi yok
            view.RowHeight = 34;
            view.ColumnPanelRowHeight = 38;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.Appearance.HeaderPanel.FontStyleDelta = FontStyle.Bold;
            view.OptionsFind.FindNullPrompt = "Ara... (ürün adı, kod, kategori)";
            view.OptionsFind.ShowFindButton = false;
            view.OptionsFind.ShowClearButton = false;
            return view;
        }

        public static GridColumn? Kolon(GridView view, string alan, string baslik, string? bicim = null, bool gorunur = true)
        {
            var kolon = view.Columns.ColumnByFieldName(alan);
            if (kolon == null) return null;

            kolon.Caption = baslik;
            kolon.Visible = gorunur;
            if (bicim != null)
            {
                kolon.DisplayFormat.FormatType = FormatType.Numeric;
                kolon.DisplayFormat.FormatString = bicim;
            }
            return kolon;
        }

        public static void Gizle(GridView view, params string[] alanlar)
        {
            foreach (var alan in alanlar)
            {
                var kolon = view.Columns.ColumnByFieldName(alan);
                if (kolon != null) kolon.Visible = false;
            }
        }

        public static void Toplam(GridColumn? kolon, string bicim)
        {
            kolon?.Summary.Add(SummaryItemType.Sum, kolon.FieldName, bicim);
        }

        /// <summary>Gridi Excel veya PDF'e aktarır ve dosyayı açar.</summary>
        public static void DisaAktar(GridControl grid, string varsayilanAd, bool pdf)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = pdf ? "PDF dosyası (*.pdf)|*.pdf" : "Excel dosyası (*.xlsx)|*.xlsx",
                FileName = $"{varsayilanAd}_{DateTime.Now:yyyyMMdd_HHmm}"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            if (pdf) grid.ExportToPdf(dlg.FileName);
            else grid.ExportToXlsx(dlg.FileName);

            if (Mesaj.Onay("Dosya oluşturuldu. Şimdi açmak ister misiniz?"))
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }
    }

    /// <summary>Formların üst kısmındaki buton şeridini oluşturur.</summary>
    public static class AracCubugu
    {
        public static FlowLayoutPanel Olustur()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 54,
                Padding = new Padding(10, 10, 10, 6),
                WrapContents = false,
                AutoScroll = true
            };
        }

        public static SimpleButton Buton(FlowLayoutPanel panel, string metin, string ikon, EventHandler tikla, bool birincil = false)
        {
            var btn = new SimpleButton
            {
                Text = metin,
                AutoSize = true,
                Height = 34,
                Margin = new Padding(0, 0, 8, 0),
                Padding = new Padding(8, 0, 8, 0)
            };
            btn.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
            btn.ImageOptions.SvgImageSize = new Size(20, 20);
            btn.Click += tikla;

            // Birincil (en önemli) buton temanın vurgu rengiyle gösterilir
            if (birincil)
            {
                btn.Appearance.BackColor = DXSkinColors.FillColors.Primary;
                btn.Appearance.ForeColor = Color.White;
                btn.Appearance.Options.UseBackColor = true;
                btn.Appearance.Options.UseForeColor = true;
            }

            panel.Controls.Add(btn);
            return btn;
        }
    }
}
