using DevExpress.XtraReports.UI;
using StokTakip.Business.Concrete;
using StokTakip.DataAccess;
using StokTakip.DataAccess.Concrete;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Raporlar
{
    /// <summary>
    /// Raporlar için veriyi iş katmanından alır ve DevExpress baskı önizlemesini açar.
    /// Önizleme penceresinden rapor PDF, Excel vb. olarak kaydedilebilir veya yazdırılabilir.
    /// </summary>
    public static class RaporGosterici
    {
        public static void StokDurumu() =>
            Goster(() => new StokDurumRaporu(UrunleriGetir()));

        public static void KritikStok() =>
            Goster(() => new KritikStokRaporu(UrunleriGetir()));

        public static void Hareketler(int sonGun = 30) =>
            Goster(() =>
            {
                using var db = new StokTakipContext();
                var servis = new StokHareketService(new StokHareketRepository(db), new UrunRepository(db));
                var baslangic = DateTime.Today.AddDays(-(sonGun - 1));
                var liste = servis.SonHareketler(5000).Where(h => h.Tarih >= baslangic).ToList();
                return new HareketRaporu(liste, $"{baslangic:dd.MM.yyyy} - {DateTime.Today:dd.MM.yyyy}");
            });

        private static List<Business.Dto.UrunListeDto> UrunleriGetir()
        {
            using var db = new StokTakipContext();
            return new UrunService(new UrunRepository(db)).ListeGetir();
        }

        /// <summary>Generic metot: hangi rapor türü gelirse gelsin aynı şekilde hazırlanıp gösterilir.</summary>
        private static void Goster<T>(Func<RaporSablonu<T>> olustur) where T : class
        {
            try
            {
                using var rapor = olustur().Hazirla();
                using var arac = new ReportPrintTool(rapor);
                arac.PreviewRibbonForm.Text = "StokTakip - Rapor Önizleme";
                arac.PreviewRibbonForm.WindowState = FormWindowState.Maximized;
                if (Gorseller.UygulamaIkonu is { } ikon) arac.PreviewRibbonForm.Icon = ikon;
                arac.ShowRibbonPreviewDialog();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
