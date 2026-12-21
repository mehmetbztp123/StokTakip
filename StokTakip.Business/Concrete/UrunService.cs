using StokTakip.Business.Abstract;
using StokTakip.Business.Dto;
using StokTakip.Business.Exceptions;
using StokTakip.DataAccess.Abstract;
using StokTakip.Entities.Concrete;

namespace StokTakip.Business.Concrete
{
    public class UrunService : ServiceBase<Urun>
    {
        private readonly IUrunRepository _urunRepository;

        public UrunService(IUrunRepository repository) : base(repository)
        {
            _urunRepository = repository;
        }

        public List<UrunListeDto> ListeGetir() =>
            _urunRepository.DetayliListe().Select(DtoyaCevir).ToList();

        public List<UrunListeDto> KritikStoklar() =>
            _urunRepository.KritikStoktakiler().Select(DtoyaCevir).ToList();

        /// <summary>Kategorilere göre ürün sayısı ve toplam stok değeri.</summary>
        public List<KategoriOzetDto> KategoriOzetleri() =>
            ListeGetir()
                .GroupBy(u => u.Kategori)
                .Select(g => new KategoriOzetDto
                {
                    Kategori = g.Key,
                    UrunSayisi = g.Count(),
                    StokDegeri = g.Sum(u => u.StokDegeri)
                })
                .OrderByDescending(k => k.StokDegeri)
                .ToList();

        private static UrunListeDto DtoyaCevir(Urun u) => new()
        {
            Id = u.Id,
            Kod = u.Kod,
            Ad = u.Ad,
            Kategori = u.Kategori?.Ad ?? "-",
            Tedarikci = u.Tedarikci?.FirmaAdi ?? "-",
            StokMiktari = u.StokMiktari,
            KritikStok = u.KritikStok,
            BirimFiyat = u.BirimFiyat,
            StokDegeri = u.StokDegeri,
            KritikSeviyede = u.KritikSeviyede
        };

        protected override void Dogrula(Urun u, List<string> hatalar)
        {
            u.Kod = u.Kod?.Trim().ToUpperInvariant() ?? string.Empty;
            u.Ad = u.Ad?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(u.Kod))
                hatalar.Add("Ürün kodu boş olamaz.");
            else if (_urunRepository.KodVarMi(u.Kod, u.Id))
                hatalar.Add($"'{u.Kod}' kodlu bir ürün zaten var.");

            if (string.IsNullOrWhiteSpace(u.Ad))
                hatalar.Add("Ürün adı boş olamaz.");

            if (u.KategoriId <= 0)
                hatalar.Add("Bir kategori seçmelisiniz.");

            if (u.BirimFiyat < 0)
                hatalar.Add("Birim fiyat negatif olamaz.");

            // Not: Kritik stok negatif olamaz kuralı Urun sınıfının içinde (kapsülleme) korunur.
        }

        /// <summary>
        /// Stok hareketi olan ürün silinemez: hareket geçmişi (iz kaydı) korunur.
        /// </summary>
        protected override void SilmeKontrolu(Urun u)
        {
            int adet = _urunRepository.HareketSayisi(u.Id);
            if (adet > 0)
                throw new IsKuraliException(
                    $"'{u.Ad}' ürününün {adet} stok hareketi var. Hareket geçmişi korunması gerektiği için bu ürün silinemez.");
        }
    }
}
