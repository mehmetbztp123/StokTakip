using StokTakip.Entities.Abstract;

namespace StokTakip.Business.Abstract
{
    public interface IService<T> where T : BaseEntity
    {
        List<T> HepsiniGetir();
        T? Getir(int id);
        void Ekle(T entity);
        void Guncelle(T entity);
        void Sil(int id);
    }
}
