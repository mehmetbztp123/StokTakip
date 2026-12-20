using StokTakip.Entities.Abstract;

namespace StokTakip.Entities.Concrete
{
    public class Urun : BaseEntity
    {
        private int _kritikStok;

        public string Kod { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public decimal BirimFiyat { get; set; }

        /// <summary>
        /// Stok miktarı doğrudan değiştirilmez; yalnızca stok hareketleriyle güncellenir
        /// (bkz. StokHareketi.Uygula ve StokHareketService). Arayüzde düzenlenemez.
        /// </summary>
        public int StokMiktari { get; set; }

        /// <summary>
        /// Kapsülleme örneği: kritik stok seviyesi negatif olamaz.
        /// </summary>
        public int KritikStok
        {
            get => _kritikStok;
            set => _kritikStok = value < 0 ? 0 : value;
        }

        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; } = null!;

        public int? TedarikciId { get; set; }
        public Tedarikci? Tedarikci { get; set; }

        public ICollection<StokHareketi> Hareketler { get; set; } = new List<StokHareketi>();

        // Hesaplanan özellikler (veritabanına yazılmaz)
        public bool KritikSeviyede => StokMiktari <= KritikStok;
        public decimal StokDegeri => StokMiktari * BirimFiyat;

        public override string ToString() => $"{Kod} - {Ad}";
    }
}
