namespace StokTakip.Entities.Abstract
{
    /// <summary>
    /// Tüm varlıkların kalıtım aldığı soyut temel sınıf.
    /// Ortak alanlar (Id, oluşturma tarihi) tek yerde tanımlanır.
    /// </summary>
    public abstract class BaseEntity : IEntity
    {
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}
