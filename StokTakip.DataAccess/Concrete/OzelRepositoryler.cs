using Microsoft.EntityFrameworkCore;
using StokTakip.DataAccess.Abstract;
using StokTakip.Entities.Concrete;

namespace StokTakip.DataAccess.Concrete
{
    public class KategoriRepository : EfRepository<Kategori>, IKategoriRepository
    {
        public KategoriRepository(StokTakipContext context) : base(context) { }

        public override List<Kategori> HepsiniGetir() => Tablo.OrderBy(k => k.Ad).ToList();

        public bool AdVarMi(string ad, int haricId) =>
            Tablo.Any(k => k.Ad == ad && k.Id != haricId);

        public int UrunSayisi(int kategoriId) =>
            Context.Urunler.Count(u => u.KategoriId == kategoriId);
    }

    public class TedarikciRepository : EfRepository<Tedarikci>, ITedarikciRepository
    {
        public TedarikciRepository(StokTakipContext context) : base(context) { }

        public override List<Tedarikci> HepsiniGetir() => Tablo.OrderBy(t => t.FirmaAdi).ToList();
    }

    public class UrunRepository : EfRepository<Urun>, IUrunRepository
    {
        public UrunRepository(StokTakipContext context) : base(context) { }

        public List<Urun> DetayliListe() =>
            Tablo.Include(u => u.Kategori)
                 .Include(u => u.Tedarikci)
                 .OrderBy(u => u.Kod)
                 .ToList();

        public List<Urun> KritikStoktakiler() =>
            Tablo.Include(u => u.Kategori)
                 .Include(u => u.Tedarikci)
                 .Where(u => u.StokMiktari <= u.KritikStok)
                 .OrderBy(u => u.StokMiktari)
                 .ToList();

        public bool KodVarMi(string kod, int haricId) =>
            Tablo.Any(u => u.Kod == kod && u.Id != haricId);

        public int HareketSayisi(int urunId) =>
            Context.StokHareketleri.Count(h => h.UrunId == urunId);
    }

    public class StokHareketRepository : EfRepository<StokHareketi>, IStokHareketRepository
    {
        public StokHareketRepository(StokTakipContext context) : base(context) { }

        public List<StokHareketi> SonHareketler(int adet) =>
            Tablo.Include(h => h.Urun)
                 .OrderByDescending(h => h.Tarih)
                 .ThenByDescending(h => h.Id)
                 .Take(adet)
                 .ToList();
    }
}
