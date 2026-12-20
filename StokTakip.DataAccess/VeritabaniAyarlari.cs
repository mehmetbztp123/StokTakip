namespace StokTakip.DataAccess
{
    /// <summary>
    /// Bağlantı dizesi uygulama açılışında appsettings.json'dan okunup buraya atanır.
    /// Bağlantı dizesi koda yazılmaz ve repoya yüklenmez.
    /// </summary>
    public static class VeritabaniAyarlari
    {
        public static string BaglantiDizesi { get; set; } = string.Empty;
    }
}
