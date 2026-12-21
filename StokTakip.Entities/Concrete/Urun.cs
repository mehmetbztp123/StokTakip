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
        /// Kapsülleme: stok miktarı dışarıdan doğrudan değiştirilemez (set erişimi internal).
        /// Yalnızca stok hareketleri (StokHareketi.Uygula) aracılığıyla değişir; böylece
        /// "stok = girişler - çıkışlar" kuralı her zaman korunur.
        /// </summary>
        public int StokMiktari { get; internal set; }

        /// <summary>
        /// Kapsülleme: kritik stok seviyesi negatif olamaz; negatif değer verilirse hata fırlatılır.
        /// </summary>
        public int KritikStok
        {
            get => _kritikStok;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(KritikStok), "Kritik stok seviyesi negatif olamaz.");
                _kritikStok = value;
            }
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
