using Microsoft.EntityFrameworkCore;
using StokTakip.Entities.Concrete;

namespace StokTakip.DataAccess
{
    public class StokTakipContext : DbContext
    {
        public DbSet<Kategori> Kategoriler => Set<Kategori>();
        public DbSet<Tedarikci> Tedarikciler => Set<Tedarikci>();
        public DbSet<Urun> Urunler => Set<Urun>();
        public DbSet<StokHareketi> StokHareketleri => Set<StokHareketi>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                if (string.IsNullOrWhiteSpace(VeritabaniAyarlari.BaglantiDizesi))
                    throw new InvalidOperationException("Bağlantı dizesi ayarlanmamış (appsettings.json).");

                optionsBuilder.UseSqlServer(VeritabaniAyarlari.BaglantiDizesi);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---- Kategori ----
            modelBuilder.Entity<Kategori>(e =>
            {
                e.ToTable("Kategoriler");
                e.Property(x => x.Ad).HasMaxLength(100).IsRequired();
                e.Property(x => x.Aciklama).HasMaxLength(500);
                e.HasIndex(x => x.Ad).IsUnique();
            });

            // ---- Tedarikçi ----
            modelBuilder.Entity<Tedarikci>(e =>
            {
                e.ToTable("Tedarikciler");
                e.Property(x => x.FirmaAdi).HasMaxLength(150).IsRequired();
                e.Property(x => x.YetkiliKisi).HasMaxLength(100);
                e.Property(x => x.Telefon).HasMaxLength(20);
                e.Property(x => x.Eposta).HasMaxLength(150);
            });

            // ---- Ürün ----
            modelBuilder.Entity<Urun>(e =>
            {
                e.ToTable("Urunler");
                e.Property(x => x.Kod).HasMaxLength(30).IsRequired();
                e.Property(x => x.Ad).HasMaxLength(150).IsRequired();
                e.Property(x => x.Aciklama).HasMaxLength(500);
                e.Property(x => x.BirimFiyat).HasPrecision(18, 2);
                e.HasIndex(x => x.Kod).IsUnique();

                // Hesaplanan özellikler tabloya yazılmaz
                e.Ignore(x => x.KritikSeviyede);
                e.Ignore(x => x.StokDegeri);

                // Kategoride ürün varsa kategori silinemez
                e.HasOne(x => x.Kategori).WithMany(k => k.Urunler)
                    .HasForeignKey(x => x.KategoriId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Tedarikçi silinirse ürünün tedarikçisi boşaltılır
                e.HasOne(x => x.Tedarikci).WithMany(t => t.Urunler)
                    .HasForeignKey(x => x.TedarikciId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ---- Stok hareketleri: Tek tablo, kalıtım (TPH) ----
            modelBuilder.Entity<StokHareketi>(e =>
            {
                e.ToTable("StokHareketleri");
                e.Property(x => x.Aciklama).HasMaxLength(500);
                e.Ignore(x => x.StokEtkisi);
                e.Ignore(x => x.TurAdi);

                e.HasDiscriminator<string>("HareketTuru")
                    .HasValue<GirisHareketi>("Giris")
                    .HasValue<CikisHareketi>("Cikis");

                e.HasOne(x => x.Urun).WithMany(u => u.Hareketler)
                    .HasForeignKey(x => x.UrunId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            OrnekVeriEkle(modelBuilder);
        }

        /// <summary>Uygulama ilk açıldığında boş görünmesin diye örnek veriler.</summary>
        private static void OrnekVeriEkle(ModelBuilder mb)
        {
            var t = new DateTime(2026, 12, 1);

            mb.Entity<Kategori>().HasData(
                new Kategori { Id = 1, Ad = "Elektronik", Aciklama = "Elektronik cihaz ve aksesuarlar", OlusturmaTarihi = t },
                new Kategori { Id = 2, Ad = "Kırtasiye", Aciklama = "Ofis ve okul malzemeleri", OlusturmaTarihi = t },
                new Kategori { Id = 3, Ad = "Temizlik", Aciklama = "Temizlik ürünleri", OlusturmaTarihi = t });

            mb.Entity<Tedarikci>().HasData(
                new Tedarikci { Id = 1, FirmaAdi = "Teknoloji A.Ş.", YetkiliKisi = "Ali Yılmaz", Telefon = "0212 555 10 10", Eposta = "satis@teknoloji.com", OlusturmaTarihi = t },
                new Tedarikci { Id = 2, FirmaAdi = "Ofis Dünyası Ltd.", YetkiliKisi = "Ayşe Demir", Telefon = "0312 444 20 20", Eposta = "info@ofisdunyasi.com", OlusturmaTarihi = t });

            mb.Entity<Urun>().HasData(
                new Urun { Id = 1, Kod = "ELK-001", Ad = "Kablosuz Mouse", KategoriId = 1, TedarikciId = 1, BirimFiyat = 349.90m, StokMiktari = 45, KritikStok = 10, OlusturmaTarihi = t },
                new Urun { Id = 2, Kod = "ELK-002", Ad = "USB-C Şarj Kablosu", KategoriId = 1, TedarikciId = 1, BirimFiyat = 129.90m, StokMiktari = 6, KritikStok = 15, OlusturmaTarihi = t },
                new Urun { Id = 3, Kod = "ELK-003", Ad = "Mekanik Klavye", KategoriId = 1, TedarikciId = 1, BirimFiyat = 1899.00m, StokMiktari = 12, KritikStok = 5, OlusturmaTarihi = t },
                new Urun { Id = 4, Kod = "KRT-001", Ad = "A4 Fotokopi Kağıdı (500'lü)", KategoriId = 2, TedarikciId = 2, BirimFiyat = 189.50m, StokMiktari = 3, KritikStok = 20, OlusturmaTarihi = t },
                new Urun { Id = 5, Kod = "KRT-002", Ad = "Tükenmez Kalem (Mavi)", KategoriId = 2, TedarikciId = 2, BirimFiyat = 12.50m, StokMiktari = 240, KritikStok = 50, OlusturmaTarihi = t },
                new Urun { Id = 6, Kod = "TMZ-001", Ad = "Yüzey Temizleyici 1L", KategoriId = 3, BirimFiyat = 79.90m, StokMiktari = 18, KritikStok = 10, OlusturmaTarihi = t });
        }
    }
}
