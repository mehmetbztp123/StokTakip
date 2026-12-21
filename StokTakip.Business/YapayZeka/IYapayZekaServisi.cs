namespace StokTakip.Business.YapayZeka
{
    /// <summary>
    /// Yapay zekâ sağlayıcısından bağımsız arayüz. İleride Ollama yerine
    /// Gemini/OpenAI gibi bir bulut servisi eklenirse yalnızca yeni bir sınıf yazılır.
    /// </summary>
    public interface IYapayZekaServisi
    {
        string SaglayiciAdi { get; }
        Task<string> SorAsync(string soru, CancellationToken iptal = default);

        /// <summary>Cevabı parça parça (üretildikçe) döndürür; arayüz bekletmeden yazmaya başlar.</summary>
        IAsyncEnumerable<string> AkisliSorAsync(string soru, CancellationToken iptal = default);

        /// <summary>Servise ulaşılabiliyor ve model kullanıma hazır mı? Hazır değilse nedenini döndürür.</summary>
        Task<(bool Hazir, string Mesaj)> DurumKontrolAsync(CancellationToken iptal = default);
    }
}
