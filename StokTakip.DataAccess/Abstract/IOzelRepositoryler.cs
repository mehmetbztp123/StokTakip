using StokTakip.Entities.Concrete;

namespace StokTakip.DataAccess.Abstract
{
    public interface IKategoriRepository : IRepository<Kategori>
    {
        bool AdVarMi(string ad, int haricId);
        int UrunSayisi(int kategoriId);
    }

    public interface ITedarikciRepository : IRepository<Tedarikci>
    {
    }

    public interface IUrunRepository : IRepository<Urun>
    {
        List<Urun> DetayliListe();
        List<Urun> KritikStoktakiler();
        bool KodVarMi(string kod, int haricId);
        int HareketSayisi(int urunId);
    }

    public interface IStokHareketRepository : IRepository<StokHareketi>
    {
        List<StokHareketi> SonHareketler(int adet);
    }
}
