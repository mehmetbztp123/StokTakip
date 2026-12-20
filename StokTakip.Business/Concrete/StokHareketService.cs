using StokTakip.Business.Abstract;
using StokTakip.Business.Dto;
using StokTakip.Business.Exceptions;
using StokTakip.DataAccess.Abstract;
using StokTakip.Entities.Concrete;

namespace StokTakip.Business.Concrete
{
    /// <summary>
    /// Stok giriş/çıkış işlemleri. Hareket kaydı ile ürün stoğunun güncellenmesi
    /// aynı SaveChanges çağrısında (tek işlem) yapılır.
    /// </summary>
    public class StokHareketService : ServiceBase<StokHareketi>
    {
        private readonly IStokHareketRepository _hareketRepository;
        private readonly IUrunRepository _urunRepository;

        public StokHareketService(IStokHareketRepository hareketRepository, IUrunRepository urunRepository)
            : base(hareketRepository)
        {
            _hareketRepository = hareketRepository;
            _urunRepository = urunRepository;
        }

        public List<HareketListeDto> SonHareketler(int adet = 500) =>
            _hareketRepository.SonHareketler(adet).Select(h => new HareketListeDto
            {
                Id = h.Id,
                Tarih = h.Tarih,
                Tur = h.TurAdi,          // çok biçimli özellik
                UrunKodu = h.Urun.Kod,
                UrunAdi = h.Urun.Ad,
                Miktar = h.Miktar,
                Aciklama = h.Aciklama
            }).ToList();

        /// <summary>
        /// Son N günün her biri için toplam giriş ve çıkış miktarı.
        /// Hareket olmayan günler de 0 değeriyle listede yer alır.
        /// </summary>
        public List<GunlukHareketDto> GunlukOzet(int gunSayisi)
        {
            var baslangic = DateTime.Today.AddDays(-(gunSayisi - 1));
            var hareketler = _hareketRepository.SonHareketler(5000)
                                               .Where(h => h.Tarih >= baslangic)
                                               .ToList();

            return Enumerable.Range(0, gunSayisi)
                .Select(i => baslangic.AddDays(i))
                .Select(gun =>
                {
                    var gununHareketleri = hareketler.Where(h => h.Tarih.Date == gun).ToList();
                    return new GunlukHareketDto
                    {
                        Gun = gun,
                        GirisMiktari = gununHareketleri.OfType<GirisHareketi>().Sum(h => h.Miktar),
                        CikisMiktari = gununHareketleri.OfType<CikisHareketi>().Sum(h => h.Miktar),
                        HareketSayisi = gununHareketleri.Count
                    };
                })
                .ToList();
        }

        /// <summary>
        /// Hareketi kaydeder ve stoğa uygular. GirisHareketi veya CikisHareketi
        /// gönderilebilir; hangi davranışın çalışacağına nesnenin kendisi karar verir.
        /// </summary>
        public override void Ekle(StokHareketi hareket)
        {
            var hatalar = new List<string>();
            Dogrula(hareket, hatalar);
            if (hatalar.Count > 0)
                throw new IsKuraliException(hatalar);

            var urun = _urunRepository.Getir(hareket.UrunId)
                ?? throw new IsKuraliException("Seçilen ürün bulunamadı.");

            try
            {
                hareket.Uygula(urun);   // Çıkışta yetersiz stok kontrolü burada yapılır
            }
            catch (InvalidOperationException ex)
            {
                throw new IsKuraliException(ex.Message);
            }

            hareket.OlusturmaTarihi = DateTime.Now;
            _hareketRepository.Ekle(hareket);
            _hareketRepository.Kaydet();   // ürün ve hareket aynı context'te → tek seferde kaydedilir
        }

        public override void Guncelle(StokHareketi entity) =>
            throw new IsKuraliException("Stok hareketleri düzenlenemez. Hatalı bir hareket için ters yönde yeni bir hareket girin.");

        public override void Sil(int id) =>
            throw new IsKuraliException("Stok hareketleri silinemez (iz kaydı korunur).");

        protected override void Dogrula(StokHareketi h, List<string> hatalar)
        {
            if (h.UrunId <= 0)
                hatalar.Add("Bir ürün seçmelisiniz.");

            if (h.Miktar <= 0)
                hatalar.Add("Miktar 0'dan büyük olmalıdır.");

            if (h.Tarih > DateTime.Now.AddMinutes(5))
                hatalar.Add("Hareket tarihi ileri bir tarih olamaz.");
        }
    }
}
