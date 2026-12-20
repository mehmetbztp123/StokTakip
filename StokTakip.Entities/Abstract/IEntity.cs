namespace StokTakip.Entities.Abstract
{
    /// <summary>
    /// Veritabanında saklanan tüm varlıkların ortak sözleşmesi.
    /// </summary>
    public interface IEntity
    {
        int Id { get; set; }
        DateTime OlusturmaTarihi { get; set; }
    }
}
