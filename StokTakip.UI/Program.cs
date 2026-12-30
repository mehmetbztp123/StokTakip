using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StokTakip.DataAccess;
using StokTakip.UI.Forms;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Türkçe tarih / para birimi biçimleri
            var tr = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = tr;
            CultureInfo.DefaultThreadCurrentUICulture = tr;
            Thread.CurrentThread.CurrentCulture = tr;
            Thread.CurrentThread.CurrentUICulture = tr;

            // Yakalanmayan hatalar uygulamayı çökertmesin, kullanıcıya gösterilsin
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => Mesaj.Hata(e.Exception);

            ApplicationConfiguration.Initialize();
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            // Açılış ekranı (logo + yükleniyor yazısı)
            var acilis = new FluentSplashScreenOptions
            {
                Title = "StokTakip",
                Subtitle = "Envanter Yönetim Sistemi",
                LeftFooter = $"© {DateTime.Now.Year} Nesne Tabanlı Programlama Dönem Projesi",
                RightFooter = "Veritabanı hazırlanıyor...",
                LoadingIndicatorType = FluentLoadingIndicatorType.Dots
            };
            // Logo küçük tutulur; büyük görsel başlık yazısının üstüne biniyordu
            if (Gorseller.IkonResmi != null)
                acilis.LogoImageOptions.Image = new Bitmap(Gorseller.IkonResmi, new Size(64, 64));
            SplashScreenManager.ShowFluentSplashScreen(acilis, parentForm: null, useFadeIn: true, useFadeOut: true);

            bool hazir = AyarlariYukle() && VeritabaniniHazirla();
            SplashScreenManager.CloseForm(false);

            if (!hazir)
                return;

            Application.Run(new AnaForm());
        }

        private static bool AyarlariYukle()
        {
            try
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false)
                    .Build();

                VeritabaniAyarlari.BaglantiDizesi = config.GetConnectionString("StokTakip")
                    ?? throw new InvalidOperationException("appsettings.json içinde 'StokTakip' bağlantı dizesi yok.");

                UygulamaAyarlari.OllamaAdres = config["YapayZeka:OllamaAdres"] ?? UygulamaAyarlari.OllamaAdres;
                UygulamaAyarlari.OllamaModel = config["YapayZeka:Model"] ?? UygulamaAyarlari.OllamaModel;
                return true;
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false);
                XtraMessageBox.Show(
                    "Ayar dosyası okunamadı. 'appsettings.example.json' dosyasını kopyalayıp adını " +
                    "'appsettings.json' yapın.\n\nDetay: " + ex.Message,
                    "Ayar Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static bool VeritabaniniHazirla()
        {
            try
            {
                using var db = new StokTakipContext();

                // Eski sürümde veritabanı EnsureCreated ile (Migration'sız) oluşturulmuştu.
                // Böyle bir veritabanı varsa kullanıcıya sorup yeniden oluşturuyoruz.
                if (db.Database.CanConnect() && !db.Database.GetAppliedMigrations().Any())
                {
                    SplashScreenManager.CloseForm(false);
                    bool onay = XtraMessageBox.Show(
                        "Veritabanı uygulamanın eski bir sürümüyle oluşturulmuş ve güncellenmesi gerekiyor.\n\n" +
                        "Veritabanı silinip yeniden oluşturulacak ve örnek veriler yeniden yüklenecek. " +
                        "Bu sırada eklediğiniz kayıtlar silinir.\n\nDevam edilsin mi?",
                        "Veritabanı Güncellemesi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
                    if (!onay) return false;
                    db.Database.EnsureDeleted();
                }

                db.Database.Migrate();           // Veritabanını oluşturur / bekleyen Migration'ları uygular
                OrnekVeriYukleyici.Yukle(db);    // Veritabanı boşsa örnek verileri ekler
                return true;
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false);
                XtraMessageBox.Show(
                    "Veritabanına bağlanılamadı. LocalDB'nin çalıştığından emin olun " +
                    "(cmd: sqllocaldb start MSSQLLocalDB).\n\nDetay: " + ex.GetBaseException().Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
