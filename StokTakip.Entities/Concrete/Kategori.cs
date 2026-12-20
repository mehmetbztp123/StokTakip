using StokTakip.Entities.Abstract;

namespace StokTakip.Entities.Concrete
{
    public class Kategori : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;
        public string? Aciklama { get; set; }

        // Bir kategoride birden fazla ürün olabilir (1 - N)
        public ICollection<Urun> Urunler { get; set; } = new List<Urun>();

        public override string ToString() => Ad;
    }
}
