using StokTakip.Business.Abstract;
using StokTakip.Business.Exceptions;
using StokTakip.DataAccess.Abstract;
using StokTakip.Entities.Concrete;

namespace StokTakip.Business.Concrete
{
    public class KategoriService : ServiceBase<Kategori>
    {
        private readonly IKategoriRepository _kategoriRepository;

        public KategoriService(IKategoriRepository repository) : base(repository)
        {
            _kategoriRepository = repository;
        }

        protected override void Dogrula(Kategori k, List<string> hatalar)
        {
            k.Ad = k.Ad?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(k.Ad))
                hatalar.Add("Kategori adı boş olamaz.");
            else if (k.Ad.Length > 100)
                hatalar.Add("Kategori adı en fazla 100 karakter olabilir.");
            else if (_kategoriRepository.AdVarMi(k.Ad, k.Id))
                hatalar.Add($"'{k.Ad}' adında bir kategori zaten var.");
        }

        protected override void SilmeKontrolu(Kategori k)
        {
            int adet = _kategoriRepository.UrunSayisi(k.Id);
            if (adet > 0)
                throw new IsKuraliException(
                    $"'{k.Ad}' kategorisinde {adet} ürün var. Önce ürünleri başka kategoriye taşıyın veya silin.");
        }
    }
}
