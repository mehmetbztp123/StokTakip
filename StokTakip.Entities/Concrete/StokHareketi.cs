using StokTakip.Entities.Abstract;

namespace StokTakip.Entities.Concrete
{
    /// <summary>
    /// Soyut stok hareketi. Giriş ve çıkış hareketleri bu sınıftan türer
    /// ve stoğa etkilerini kendileri belirler (çok biçimlilik).
    /// Veritabanında tek tabloda (TPH) "HareketTuru" sütunuyla ayrılırlar.
    /// </summary>
    public abstract class StokHareketi : BaseEntity
    {
        public int UrunId { get; set; }
        public Urun Urun { get; set; } = null!;

        public int Miktar { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
        public string? Aciklama { get; set; }

        /// <summary>Hareketin stok miktarına etkisi (+ veya -).</summary>
        public abstract int StokEtkisi { get; }

        /// <summary>Ekranda gösterilecek hareket türü adı.</summary>
        public abstract string TurAdi { get; }

        /// <summary>Hareketi ürünün stoğuna uygular.</summary>
        public virtual void Uygula(Urun urun)
        {
            urun.StokMiktari += StokEtkisi;
        }
    }

    public class GirisHareketi : StokHareketi
    {
        public override int StokEtkisi => Miktar;
        public override string TurAdi => "Giriş";
    }

    public class CikisHareketi : StokHareketi
    {
        public override int StokEtkisi => -Miktar;
        public override string TurAdi => "Çıkış";

        public override void Uygula(Urun urun)
        {
            if (urun.StokMiktari < Miktar)
                throw new InvalidOperationException(
                    $"Yetersiz stok! '{urun.Ad}' için mevcut stok {urun.StokMiktari}, istenen çıkış {Miktar}.");

            base.Uygula(urun);
        }
    }
}
