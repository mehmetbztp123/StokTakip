using StokTakip.Business.Abstract;
using StokTakip.Business.Concrete;
using StokTakip.DataAccess;
using StokTakip.DataAccess.Concrete;
using StokTakip.Entities.Concrete;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Forms
{
    public class KategoriForm : KayitListeFormu<Kategori>
    {
        public KategoriForm() : base("Kategoriler") { }

        protected override ServiceBase<Kategori> ServisOlustur(StokTakipContext db) =>
            new KategoriService(new KategoriRepository(db));

        protected override void KolonlariAyarla()
        {
            GridYardimcisi.Kolon(View, nameof(Kategori.Ad), "Kategori Adı");
            GridYardimcisi.Kolon(View, nameof(Kategori.Aciklama), "Açıklama");
        }
    }

    public class TedarikciForm : KayitListeFormu<Tedarikci>
    {
        public TedarikciForm() : base("Tedarikçiler") { }

        protected override ServiceBase<Tedarikci> ServisOlustur(StokTakipContext db) =>
            new TedarikciService(new TedarikciRepository(db));

        protected override void KolonlariAyarla()
        {
            GridYardimcisi.Kolon(View, nameof(Tedarikci.FirmaAdi), "Firma Adı");
            GridYardimcisi.Kolon(View, nameof(Tedarikci.YetkiliKisi), "Yetkili Kişi");
            GridYardimcisi.Kolon(View, nameof(Tedarikci.Telefon), "Telefon");
            GridYardimcisi.Kolon(View, nameof(Tedarikci.Eposta), "E-posta");
        }
    }
}
