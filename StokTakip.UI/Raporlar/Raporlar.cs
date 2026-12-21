using System.Globalization;
using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using StokTakip.Business.Dto;

namespace StokTakip.UI.Raporlar
{
    /// <summary>Tüm ürünlerin stok miktarı, değeri ve kritik durumu.</summary>
    public class StokDurumRaporu : RaporSablonu<UrunListeDto>
    {
        public StokDurumRaporu(List<UrunListeDto> urunler) : base(urunler) { }

        protected override string RaporBasligi => "Stok Durum Raporu";
        protected override string AltBaslik => $"{Veriler.Count} ürün";

        protected override IReadOnlyList<RaporKolonu> Kolonlar { get; } = new List<RaporKolonu>
        {
            new("Kod", nameof(UrunListeDto.Kod), 72),
            new("Ürün Adı", nameof(UrunListeDto.Ad), 200),
            new("Kategori", nameof(UrunListeDto.Kategori), 120),
            new("Stok", nameof(UrunListeDto.StokMiktari), 55, TextAlignment.MiddleRight),
            new("Kritik", nameof(UrunListeDto.KritikStok), 55, TextAlignment.MiddleRight),
            new("Birim Fiyat", nameof(UrunListeDto.BirimFiyat), 100, TextAlignment.MiddleRight, "{0:c2}"),
            new("Stok Değeri", nameof(UrunListeDto.StokDegeri), 125, TextAlignment.MiddleRight, "{0:c2}"),
        };

        /// <summary>Kritik seviyedeki ürünlerin stok hücresi kırmızı ve kalın yazılır.</summary>
        protected override void SatirBicimle(UrunListeDto satir, IReadOnlyDictionary<string, XRLabel> hucreler)
        {
            if (!satir.KritikSeviyede) return;
            var stok = hucreler[nameof(UrunListeDto.StokMiktari)];
            stok.ForeColor = Kirmizi;
            stok.Font = new DXFont("Segoe UI", 9f, DXFontStyle.Bold);
        }

        protected override IEnumerable<string> OzetSatirlari()
        {
            var tr = CultureInfo.CurrentCulture;
            yield return $"Toplam ürün: {Veriler.Count}";
            yield return $"Kritik seviyede: {Veriler.Count(u => u.KritikSeviyede)}";
            yield return $"Toplam stok adedi: {Veriler.Sum(u => u.StokMiktari).ToString("N0", tr)}";
            yield return $"Toplam stok değeri: {Veriler.Sum(u => u.StokDegeri).ToString("c2", tr)}";
        }
    }

    /// <summary>
    /// Yalnızca kritik seviyedeki ürünler: sipariş listesi olarak kullanılır.
    /// Stok Durum Raporu'ndan kalıtım alır, yalnızca başlığı ve özeti değiştirir.
    /// </summary>
    public class KritikStokRaporu : StokDurumRaporu
    {
        public KritikStokRaporu(List<UrunListeDto> urunler)
            : base(urunler.Where(u => u.KritikSeviyede).OrderBy(u => u.StokMiktari).ToList()) { }

        protected override string RaporBasligi => "Kritik Stok / Sipariş Listesi";
        protected override string AltBaslik => $"Sipariş verilmesi gereken {Veriler.Count} ürün";

        protected override IEnumerable<string> OzetSatirlari()
        {
            // Kritik seviyeyi 2 katına çıkaracak kadar sipariş önerilir
            int toplamOneri = Veriler.Sum(u => Math.Max(0, u.KritikStok * 2 - u.StokMiktari));
            yield return $"Kritik ürün sayısı: {Veriler.Count}";
            yield return $"Önerilen toplam sipariş: {toplamOneri} adet";
        }
    }

    /// <summary>Belirli bir dönemdeki stok giriş ve çıkış hareketleri.</summary>
    public class HareketRaporu : RaporSablonu<HareketListeDto>
    {
        private readonly string _donem;

        public HareketRaporu(List<HareketListeDto> hareketler, string donem) : base(hareketler)
        {
            _donem = donem;
        }

        protected override string RaporBasligi => "Stok Hareket Raporu";
        protected override string AltBaslik => $"{_donem} • {Veriler.Count} hareket";

        protected override IReadOnlyList<RaporKolonu> Kolonlar { get; } = new List<RaporKolonu>
        {
            new("Tarih", nameof(HareketListeDto.Tarih), 105, TextAlignment.MiddleLeft, "{0:dd.MM.yyyy HH:mm}"),
            new("Tür", nameof(HareketListeDto.Tur), 55, TextAlignment.MiddleCenter),
            new("Kod", nameof(HareketListeDto.UrunKodu), 72),
            new("Ürün", nameof(HareketListeDto.UrunAdi), 190),
            new("Miktar", nameof(HareketListeDto.Miktar), 60, TextAlignment.MiddleRight),
            new("Açıklama", nameof(HareketListeDto.Aciklama), 245),
        };

        /// <summary>Giriş yeşil, çıkış kırmızı yazılır.</summary>
        protected override void SatirBicimle(HareketListeDto satir, IReadOnlyDictionary<string, XRLabel> hucreler)
        {
            var tur = hucreler[nameof(HareketListeDto.Tur)];
            tur.ForeColor = satir.Tur == "Giriş" ? Yesil : Kirmizi;
            tur.Font = new DXFont("Segoe UI", 9f, DXFontStyle.Bold);
        }

        protected override IEnumerable<string> OzetSatirlari()
        {
            yield return $"Toplam giriş: {Veriler.Where(h => h.Tur == "Giriş").Sum(h => h.Miktar)} adet";
            yield return $"Toplam çıkış: {Veriler.Where(h => h.Tur == "Çıkış").Sum(h => h.Miktar)} adet";
        }
    }
}
