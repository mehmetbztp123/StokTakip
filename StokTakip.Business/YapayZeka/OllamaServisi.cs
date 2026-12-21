using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace StokTakip.Business.YapayZeka
{
    /// <summary>
    /// Bilgisayarda yerel çalışan Ollama modeline HttpClient ile istek atar.
    /// API anahtarı gerektirmez; internet bağlantısı olmadan da çalışır.
    /// </summary>
    public class OllamaServisi : IYapayZekaServisi
    {
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(10) };

        private readonly string _adres;
        private readonly string _model;

        public OllamaServisi(string adres, string model)
        {
            _adres = adres.TrimEnd('/');
            _model = model;
        }

        public string SaglayiciAdi => $"Ollama ({_model})";

        private OllamaIstek IstekOlustur(string soru, bool akis) => new()
        {
            Model = _model,
            Prompt = soru,
            Stream = akis,
            Dusunme = false,                               // "düşünme" modunu kapatır (qwen3 vb.)
            Secenekler = new OllamaSecenekler { BaglamUzunlugu = 8192 }
        };

        public async Task<string> SorAsync(string soru, CancellationToken iptal = default)
        {
            var istek = IstekOlustur(soru, akis: false);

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
                string metin = MetniTemizle(sonuc?.Response);
                return string.IsNullOrWhiteSpace(metin) ? "(Boş yanıt)" : metin;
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

        /// <summary>
        /// Ollama'nın akış (stream) modu: her satırda bir JSON parçası gelir,
        /// "response" alanındaki metin üretildikçe çağırana iletilir.
        /// </summary>
        public async IAsyncEnumerable<string> AkisliSorAsync(string soru,
            [EnumeratorCancellation] CancellationToken iptal = default)
        {
            using var mesaj = new HttpRequestMessage(HttpMethod.Post, $"{_adres}/api/generate")
            {
                Content = JsonContent.Create(IstekOlustur(soru, akis: true))
            };

            HttpResponseMessage yanit;
            try
            {
                yanit = await Http.SendAsync(mesaj, HttpCompletionOption.ResponseHeadersRead, iptal);
            }
            catch (HttpRequestException ex)
            {
                throw new YapayZekaException(
                    $"Ollama'ya bağlanılamadı ({_adres}). Ollama uygulamasının açık olduğundan emin olun.", ex);
            }

            using (yanit)
            {
                if (!yanit.IsSuccessStatusCode)
                {
                    string detay = await yanit.Content.ReadAsStringAsync(iptal);
                    throw new YapayZekaException(
                        $"Ollama hata döndürdü ({(int)yanit.StatusCode}). Model yüklü mü? 'ollama pull {_model}' komutunu deneyin.\n{detay}");
                }

                using var akis = await yanit.Content.ReadAsStreamAsync(iptal);
                using var okuyucu = new StreamReader(akis);
                string? satir;
                while ((satir = await okuyucu.ReadLineAsync(iptal)) != null)
                {
                    if (string.IsNullOrWhiteSpace(satir)) continue;
                    var parca = JsonSerializer.Deserialize<OllamaYanit>(satir);
                    if (!string.IsNullOrEmpty(parca?.Response))
                        yield return parca.Response;
                    if (parca?.Bitti == true) yield break;
                }
            }
        }

        public async Task<(bool Hazir, string Mesaj)> DurumKontrolAsync(CancellationToken iptal = default)
        {
            try
            {
                using var zamanAsimi = CancellationTokenSource.CreateLinkedTokenSource(iptal);
                zamanAsimi.CancelAfter(TimeSpan.FromSeconds(5));

                var liste = await Http.GetFromJsonAsync<OllamaModelListesi>($"{_adres}/api/tags", zamanAsimi.Token);
                var modeller = liste?.Modeller?.Select(m => m.Ad).ToList() ?? new List<string>();

                bool yuklu = modeller.Any(m => string.Equals(m, _model, StringComparison.OrdinalIgnoreCase)
                                          || string.Equals(m, _model + ":latest", StringComparison.OrdinalIgnoreCase));
                return yuklu
                    ? (true, $"Hazır • {_model}")
                    : (false, $"'{_model}' modeli yüklü değil. Yüklü modeller: {(modeller.Count > 0 ? string.Join(", ", modeller) : "yok")}");
            }
            catch (Exception)
            {
                return (false, "Ollama'ya ulaşılamadı. Ollama uygulamasını başlatın.");
            }
        }

        /// <summary>
        /// Model çıktısını ekranda düz metin olarak göstermeye hazırlar:
        /// - &lt;think&gt;...&lt;/think&gt; "düşünme" bloklarını (henüz kapanmamış olanı da) siler,
        /// - Markdown işaretlerini (**kalın**, # başlık, `kod`) kaldırır.
        /// Akış sırasında yarım metin üzerinde de güvenle çalışır.
        /// </summary>
        public static string MetniTemizle(string? metin)
        {
            if (string.IsNullOrEmpty(metin)) return string.Empty;
            metin = Regex.Replace(metin, @"<think>.*?(</think>|$)", string.Empty, RegexOptions.Singleline);
            metin = metin.Replace("**", string.Empty).Replace("__", string.Empty).Replace("`", string.Empty);
            metin = Regex.Replace(metin, @"^\s{0,3}#{1,6}\s*", string.Empty, RegexOptions.Multiline);
            return metin.Trim();
        }

        private class OllamaIstek
        {
            [JsonPropertyName("model")] public string Model { get; set; } = string.Empty;
            [JsonPropertyName("prompt")] public string Prompt { get; set; } = string.Empty;
            [JsonPropertyName("stream")] public bool Stream { get; set; }
            [JsonPropertyName("think")] public bool Dusunme { get; set; }
            [JsonPropertyName("options")] public OllamaSecenekler? Secenekler { get; set; }
        }

        private class OllamaSecenekler
        {
            // Modelin bir seferde okuyabileceği metin uzunluğu (token). Stok verisi sığsın diye artırıldı.
            [JsonPropertyName("num_ctx")] public int BaglamUzunlugu { get; set; }
        }

        private class OllamaModelListesi
        {
            [JsonPropertyName("models")] public List<OllamaModel>? Modeller { get; set; }
        }

        private class OllamaModel
        {
            [JsonPropertyName("name")] public string Ad { get; set; } = string.Empty;
        }

        private class OllamaYanit
        {
            [JsonPropertyName("response")] public string? Response { get; set; }
            [JsonPropertyName("done")] public bool Bitti { get; set; }
        }
    }

    public class YapayZekaException : Exception
    {
        public YapayZekaException(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }
}
