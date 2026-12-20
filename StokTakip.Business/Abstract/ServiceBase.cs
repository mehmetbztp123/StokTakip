using StokTakip.Business.Exceptions;
using StokTakip.DataAccess.Abstract;
using StokTakip.Entities.Abstract;

namespace StokTakip.Business.Abstract
{
    /// <summary>
    /// Tüm servislerin ortak CRUD akışı. Her alt sınıf kendi doğrulama
    /// kurallarını Dogrula metodunu ezerek (override) tanımlar.
    /// </summary>
    public abstract class ServiceBase<T> : IService<T> where T : BaseEntity
    {
        protected readonly IRepository<T> Repository;

        protected ServiceBase(IRepository<T> repository)
        {
            Repository = repository;
        }

        public virtual List<T> HepsiniGetir() => Repository.HepsiniGetir();

        public virtual T? Getir(int id) => Repository.Getir(id);

        public virtual void Ekle(T entity)
        {
            Kontrol(entity);
            entity.OlusturmaTarihi = DateTime.Now;
            Repository.Ekle(entity);
            Repository.Kaydet();
        }

        public virtual void Guncelle(T entity)
        {
            try
            {
                Kontrol(entity);
            }
            catch
            {
                Repository.DegisiklikleriGeriAl(entity);
                throw;
            }
            Repository.Guncelle(entity);
            Repository.Kaydet();
        }

        public virtual void Sil(int id)
        {
            var entity = Repository.Getir(id)
                ?? throw new IsKuraliException("Silinecek kayıt bulunamadı.");

            SilmeKontrolu(entity);
            Repository.Sil(entity);
            Repository.Kaydet();
        }

        private void Kontrol(T entity)
        {
            var hatalar = new List<string>();
            Dogrula(entity, hatalar);
            if (hatalar.Count > 0)
                throw new IsKuraliException(hatalar);
        }

        /// <summary>Alt sınıfların doldurması gereken doğrulama kuralları.</summary>
        protected abstract void Dogrula(T entity, List<string> hatalar);

        /// <summary>Silme öncesi ek kontrol (varsayılan: yok).</summary>
        protected virtual void SilmeKontrolu(T entity) { }
    }
}
