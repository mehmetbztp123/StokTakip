using Microsoft.EntityFrameworkCore;
using StokTakip.DataAccess.Abstract;
using StokTakip.Entities.Abstract;

namespace StokTakip.DataAccess.Concrete
{
    /// <summary>
    /// Entity Framework Core ile çalışan generic repository.
    /// Özel repository'ler bu sınıftan kalıtım alır.
    /// </summary>
    public class EfRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly StokTakipContext Context;
        protected readonly DbSet<T> Tablo;

        public EfRepository(StokTakipContext context)
        {
            Context = context;
            Tablo = context.Set<T>();
        }

        public virtual List<T> HepsiniGetir() => Tablo.OrderBy(x => x.Id).ToList();

        public virtual T? Getir(int id) => Tablo.Find(id);

        public virtual void Ekle(T entity) => Tablo.Add(entity);

        public virtual void Guncelle(T entity) => Tablo.Update(entity);

        public virtual void Sil(T entity) => Tablo.Remove(entity);

        public int Kaydet() => Context.SaveChanges();

        public void DegisiklikleriGeriAl(T entity)
        {
            var entry = Context.Entry(entity);
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.State = EntityState.Detached;
                    break;
                case EntityState.Modified:
                case EntityState.Deleted:
                    entry.Reload();
                    break;
            }
        }
    }
}
