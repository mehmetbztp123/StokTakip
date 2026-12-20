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
    }
}
