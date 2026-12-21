using System.Globalization;
using System.Text;
using StokTakip.Business.Dto;

namespace StokTakip.Business.YapayZeka
{
    /// <summary>
    /// Stok verisini yapay zekâya anlaşılır bir bağlam olarak hazırlar ve
    /// analiz / soru-cevap isteklerini yönetir.
    /// </summary>
    public class StokAsistani
    {
        private readonly IYapayZekaServisi _yz;
        private static readonly CultureInfo Tr = new("tr-TR");

        private const string SistemTalimati =
            "Sen bir küçük işletmenin stok/envanter danışmanısın. Yalnızca verilen verilere dayanarak, " +
            "Türkçe, kısa ve maddeler halinde cevap ver. Veride olmayan bir bilgiyi uydurma.";

        public StokAsistani(IYapayZekaServisi yapayZeka)
        {
            _yz = yapayZeka;
        }

        public string SaglayiciAdi => _yz.SaglayiciAdi;

        public Task<(bool Hazir, string Mesaj)> DurumKontrolAsync(CancellationToken iptal = default) =>
            _yz.DurumKontrolAsync(iptal);

        /// <summary>Kritik stokları ve son hareketleri analiz edip sipariş önerisi üretir (akışlı).</summary>
        public IAsyncEnumerable<string> StokAnaliziYapAsync(List<UrunListeDto> urunler, List<HareketListeDto> sonHareketler,
                                                            CancellationToken iptal = default)
        {
            var sb = new StringBuilder();
            sb.AppendLine(SistemTalimati);
            sb.AppendLine();
            sb.AppendLine(VeriBaglami(urunler, sonHareketler));
            sb.AppendLine("GÖREV:");
            sb.AppendLine("1. Kritik seviyedeki ürünleri öncelik sırasına göre listele.");
            sb.AppendLine("2. Son hareketlere bakarak her biri için önerilen sipariş miktarını ve gerekçesini yaz.");
            sb.AppendLine("3. Stokta fazla bekleyen (çok yüksek stok) ürün varsa belirt.");
            sb.AppendLine("4. Sonunda 2-3 cümlelik genel bir değerlendirme yap.");
            sb.AppendLine("Düz metin yaz; Markdown (**, #) kullanma.");

            return _yz.AkisliSorAsync(sb.ToString(), iptal);
        }

        /// <summary>Kullanıcının serbest sorusunu stok verisi bağlamıyla yanıtlar (akışlı).</summary>
        public IAsyncEnumerable<string> SoruSorAsync(string soru, List<UrunListeDto> urunler, List<HareketListeDto> sonHareketler,
                                                     CancellationToken iptal = default)
        {
            var sb = new StringBuilder();
            sb.AppendLine(SistemTalimati);
            sb.AppendLine();
            sb.AppendLine(VeriBaglami(urunler, sonHareketler));
            sb.AppendLine($"KULLANICININ SORUSU: {soru}");
            sb.AppendLine("Düz metin yaz; Markdown (**, #) kullanma.");

            return _yz.AkisliSorAsync(sb.ToString(), iptal);
        }

        private static string VeriBaglami(List<UrunListeDto> urunler, List<HareketListeDto> hareketler)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"BUGÜN: {DateTime.Now.ToString("d MMMM yyyy", Tr)}");
            sb.AppendLine();
            sb.AppendLine("ÜRÜNLER (Kod | Ad | Kategori | Stok | Kritik Seviye | Birim Fiyat | Durum):");
            foreach (var u in urunler)
            {
                sb.AppendLine($"- {u.Kod} | {u.Ad} | {u.Kategori} | {u.StokMiktari} | {u.KritikStok} | " +
                              $"{u.BirimFiyat.ToString("N2", Tr)} TL | {(u.KritikSeviyede ? "KRİTİK" : "normal")}");
            }

            sb.AppendLine();
            sb.AppendLine("SON STOK HAREKETLERİ (Tarih | Tür | Ürün | Miktar):");
            if (hareketler.Count == 0)
                sb.AppendLine("- Henüz hareket yok.");
            foreach (var h in hareketler.Take(50))
            {
                sb.AppendLine($"- {h.Tarih:dd.MM.yyyy} | {h.Tur} | {h.UrunKodu} {h.UrunAdi} | {h.Miktar}");
            }

            return sb.ToString();
        }
    }
}
