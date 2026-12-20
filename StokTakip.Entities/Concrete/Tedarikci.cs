using StokTakip.Entities.Abstract;

namespace StokTakip.Entities.Concrete
{
    public class Tedarikci : BaseEntity
    {
        public string FirmaAdi { get; set; } = string.Empty;
        public string? YetkiliKisi { get; set; }
        public string? Telefon { get; set; }
        public string? Eposta { get; set; }

        public ICollection<Urun> Urunler { get; set; } = new List<Urun>();

        public override string ToString() => FirmaAdi;
    }
}
