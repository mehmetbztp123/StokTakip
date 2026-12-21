using System.IO;
using System.Drawing;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;
using DevExpress.XtraReports.UI;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Raporlar
{
    /// <summary>Raporda gösterilecek bir sütunun tanımı.</summary>
    public record RaporKolonu(string Baslik, string Alan, float Genislik,
                              TextAlignment Hizalama = TextAlignment.MiddleLeft, string? Bicim = null);

    /// <summary>
    /// Tüm PDF raporlarının ortak, generic ve soyut şablonu.
    /// Üst bilgi (logo, başlık, tarih), tablo başlığı, satırlar, özet ve sayfa numarası
    /// burada bir kez çizilir. Alt sınıflar yalnızca başlığı, sütunları ve özeti belirler.
    /// </summary>
    public abstract class RaporSablonu<T> : XtraReport where T : class
    {
        protected static readonly Color Marka = Color.FromArgb(79, 70, 229);
        protected static readonly Color AcikZemin = Color.FromArgb(243, 244, 250);
        protected static readonly Color Kirmizi = Color.FromArgb(225, 29, 72);
        protected static readonly Color Yesil = Color.FromArgb(5, 150, 105);

        private const float SayfaGenisligi = 727f;   // A4 dikey, 0,5 inç kenar boşluklarıyla
        private const float SatirYuksekligi = 22f;

        protected List<T> Veriler { get; }

        protected RaporSablonu(List<T> veriler)
        {
            Veriler = veriler;
            DataSource = veriler;
            PaperKind = DXPaperKind.A4;
            Margins = new DXMargins(50, 50, 50, 50);
            Font = new DXFont("Segoe UI", 9f);
        }

        // ---- Alt sınıfların dolduracağı kısımlar ----
        protected abstract string RaporBasligi { get; }
        protected virtual string AltBaslik => $"{Veriler.Count} kayıt";
        protected abstract IReadOnlyList<RaporKolonu> Kolonlar { get; }
        protected abstract IEnumerable<string> OzetSatirlari();

        /// <summary>Satırın hücrelerini veriye göre biçimlendirmek için (ör. kritik stok kırmızı).</summary>
        protected virtual void SatirBicimle(T satir, IReadOnlyDictionary<string, XRLabel> hucreler) { }

        /// <summary>Raporu oluşturur. Kurucu metot içinde soyut üyeleri çağırmamak için ayrı tutuldu.</summary>
        public RaporSablonu<T> Hazirla()
        {
            Bands.Add(UstBilgiOlustur());
            Bands.Add(TabloBasligiOlustur());
            Bands.Add(SatirlariOlustur());
            Bands.Add(OzetOlustur());
            Bands.Add(SayfaAltiOlustur());
            return this;
        }

        // ------------------------------------------------------------------
        private ReportHeaderBand UstBilgiOlustur()
        {
            var bant = new ReportHeaderBand { HeightF = 96f };

            string logoYolu = Path.Combine(AppContext.BaseDirectory, "Assets", "logo_yatay_koyu.png");
            if (File.Exists(logoYolu))
            {
                bant.Controls.Add(new XRPictureBox
                {
                    ImageSource = ImageSource.FromFile(logoYolu),
                    Sizing = ImageSizeMode.ZoomImage,
                    LocationF = new PointF(0, 0),
                    SizeF = new SizeF(230, 60)
                });
            }

            bant.Controls.Add(new XRLabel
            {
                Text = RaporBasligi,
                LocationF = new PointF(250, 4),
                SizeF = new SizeF(SayfaGenisligi - 250, 30),
                Font = new DXFont("Segoe UI", 16f, DXFontStyle.Bold),
                ForeColor = Marka,
                TextAlignment = TextAlignment.MiddleRight
            });

            bant.Controls.Add(new XRLabel
            {
                Text = $"{AltBaslik}   •   Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}",
                LocationF = new PointF(250, 36),
                SizeF = new SizeF(SayfaGenisligi - 250, 20),
                ForeColor = Color.DimGray,
                TextAlignment = TextAlignment.MiddleRight
            });

            bant.Controls.Add(new XRLine
            {
                LocationF = new PointF(0, 72),
                SizeF = new SizeF(SayfaGenisligi, 4),
                LineWidth = 2,
                ForeColor = Marka
            });
            return bant;
        }

        private PageHeaderBand TabloBasligiOlustur()
        {
            var bant = new PageHeaderBand { HeightF = SatirYuksekligi + 4 };
            float x = 0;
            foreach (var k in Kolonlar)
            {
                bant.Controls.Add(new XRLabel
                {
                    Text = k.Baslik,
                    LocationF = new PointF(x, 0),
                    SizeF = new SizeF(k.Genislik, SatirYuksekligi + 2),
                    BackColor = Marka,
                    ForeColor = Color.White,
                    Font = new DXFont("Segoe UI", 9f, DXFontStyle.Bold),
                    TextAlignment = k.Hizalama,
                    Padding = new PaddingInfo(5, 5, 0, 0)
                });
                x += k.Genislik;
            }
            return bant;
        }

        private DetailBand SatirlariOlustur()
        {
            var bant = new DetailBand { HeightF = SatirYuksekligi };
            var hucreler = new Dictionary<string, XRLabel>();
            float x = 0;

            foreach (var k in Kolonlar)
            {
                var hucre = new XRLabel
                {
                    LocationF = new PointF(x, 0),
                    SizeF = new SizeF(k.Genislik, SatirYuksekligi),
                    TextAlignment = k.Hizalama,
                    Padding = new PaddingInfo(5, 5, 0, 0),
                    Borders = BorderSide.Bottom,
                    BorderColor = Color.Gainsboro,
                    WordWrap = false
                };
                hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{k.Alan}]"));
                if (k.Bicim != null) hucre.TextFormatString = k.Bicim;

                bant.Controls.Add(hucre);
                hucreler[k.Alan] = hucre;
                x += k.Genislik;
            }

            // Her satır yazdırılmadan önce: zebra deseni ve alt sınıfın özel biçimlendirmesi
            bant.BeforePrint += (s, e) =>
            {
                Color zemin = CurrentRowIndex % 2 == 1 ? AcikZemin : Color.White;
                foreach (var h in hucreler.Values)
                {
                    h.BackColor = zemin;
                    h.ForeColor = Color.Black;
                    h.Font = new DXFont("Segoe UI", 9f);
                }

                if (GetCurrentRow() is T satir)
                    SatirBicimle(satir, hucreler);
            };
            return bant;
        }

        private ReportFooterBand OzetOlustur()
        {
            var satirlar = OzetSatirlari().ToList();
            var bant = new ReportFooterBand { HeightF = 20 + satirlar.Count * 20f };
            float y = 12;
            foreach (var metin in satirlar)
            {
                bant.Controls.Add(new XRLabel
                {
                    Text = metin,
                    LocationF = new PointF(SayfaGenisligi - 360, y),
                    SizeF = new SizeF(360, 20),
                    Font = new DXFont("Segoe UI", 9.5f, DXFontStyle.Bold),
                    TextAlignment = TextAlignment.MiddleRight
                });
                y += 20;
            }
            return bant;
        }

        private PageFooterBand SayfaAltiOlustur()
        {
            var bant = new PageFooterBand { HeightF = 28 };
            bant.Controls.Add(new XRLabel
            {
                Text = "StokTakip • Envanter Yönetim Sistemi",
                LocationF = new PointF(0, 6),
                SizeF = new SizeF(300, 18),
                ForeColor = Color.Gray,
                Font = new DXFont("Segoe UI", 8f)
            });
            bant.Controls.Add(new XRPageInfo
            {
                PageInfo = PageInfo.NumberOfTotal,
                TextFormatString = "Sayfa {0} / {1}",
                LocationF = new PointF(SayfaGenisligi - 150, 6),
                SizeF = new SizeF(150, 18),
                ForeColor = Color.Gray,
                Font = new DXFont("Segoe UI", 8f),
                TextAlignment = TextAlignment.MiddleRight
            });
            return bant;
        }
    }
}
