using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace StokTakip.Business.YapayZeka
{
    /// <summary>
    /// Bilgisayarda yerel çalışan Ollama modeline HttpClient ile istek atar.
    /// API anahtarı gerektirmez; internet bağlantısı olmadan da çalışır.
    /// </summary>
    public class OllamaServisi : IYapayZekaServisi
    {
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(3) };

        private readonly string _adres;
        private readonly string _model;

        public OllamaServisi(string adres, string model)
        {
            _adres = adres.TrimEnd('/');
            _model = model;
        }

        public string SaglayiciAdi => $"Ollama ({_model})";

        public async Task<string> SorAsync(string soru, CancellationToken iptal = default)
        {
            var istek = new OllamaIstek
            {
                Model = _model,
                Prompt = soru,
                Stream = false
            };

            try
            {
                using var yanit = await Http.PostAsJsonAsync($"{_adres}/api/generate", istek, iptal);

                if (!yanit.IsSuccessStatusCode)
                {
                    string detay = await yanit.Content.ReadAsStringAsync(iptal);
                    throw new YapayZekaException(
                        $"Ollama hata döndürdü ({(int)yanit.StatusCode}). Model yüklü mü? 'ollama pull {_model}' komutunu deneyin.\n{detay}");
                }

                var sonuc = await yanit.Content.ReadFromJsonAsync<OllamaYanit>(cancellationToken: iptal);
                return sonuc?.Response?.Trim() ?? "(Boş yanıt)";
            }
            catch (HttpRequestException ex)
            {
                throw new YapayZekaException(
                    $"Ollama'ya bağlanılamadı ({_adres}). Ollama uygulamasının açık olduğundan emin olun.", ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new YapayZekaException("Yapay zekâ yanıtı zaman aşımına uğradı.", ex);
            }
        }

        private class OllamaIstek
        {
            [JsonPropertyName("model")] public string Model { get; set; } = string.Empty;
            [JsonPropertyName("prompt")] public string Prompt { get; set; } = string.Empty;
            [JsonPropertyName("stream")] public bool Stream { get; set; }
        }

        private class OllamaYanit
        {
            [JsonPropertyName("response")] public string? Response { get; set; }
        }
    }

    public class YapayZekaException : Exception
    {
        public YapayZekaException(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }
}
