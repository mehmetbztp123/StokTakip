using StokTakip.Entities.Abstract;

namespace StokTakip.DataAccess.Abstract
{
    /// <summary>
    /// Generic repository arayüzü: tüm varlıklar için ortak CRUD işlemleri.
    /// </summary>
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> HepsiniGetir();
        T? Getir(int id);
        void Ekle(T entity);
        void Guncelle(T entity);
        void Sil(T entity);
        int Kaydet();

        /// <summary>Doğrulamadan geçemeyen bir kaydın bellekteki değişikliklerini geri alır.</summary>
        void DegisiklikleriGeriAl(T entity);
    }
}
