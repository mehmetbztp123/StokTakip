using Microsoft.EntityFrameworkCore.Design;

namespace StokTakip.DataAccess
{
    /// <summary>
    /// Yalnızca geliştirme sırasında "dotnet ef migrations add ..." komutu için kullanılır.
    /// Uygulama çalışırken bağlantı dizesi appsettings.json'dan okunur.
    /// </summary>
    public class TasarimZamaniFabrikasi : IDesignTimeDbContextFactory<StokTakipContext>
    {
        public StokTakipContext CreateDbContext(string[] args)
        {
            VeritabaniAyarlari.BaglantiDizesi =
                @"Server=(localdb)\MSSQLLocalDB;Database=StokTakipDb;Trusted_Connection=True;TrustServerCertificate=True;";
            return new StokTakipContext();
        }
    }
}
