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

                // Hareketi olan ürün silinemez (iz kaydı korunur)
                e.HasOne(x => x.Urun).WithMany(u => u.Hareketler)
                    .HasForeignKey(x => x.UrunId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Not: Örnek veriler burada (HasData) değil, OrnekVeriYukleyici sınıfında
            // stok hareketleri üzerinden eklenir; böylece stok = girişler - çıkışlar tutarlı olur.
        }
    }
}
