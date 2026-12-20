namespace StokTakip.Business.Dto
{
    /// <summary>Ürün listesinde (grid) gösterilecek düz veri.</summary>
    public class UrunListeDto
    {
        public int Id { get; set; }
        public string Kod { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public string Tedarikci { get; set; } = string.Empty;
        public int StokMiktari { get; set; }
        public int KritikStok { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal StokDegeri { get; set; }
        public bool KritikSeviyede { get; set; }
    }

    /// <summary>Hareket geçmişi listesinde gösterilecek düz veri.</summary>
    public class HareketListeDto
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string Tur { get; set; } = string.Empty;
        public string UrunKodu { get; set; } = string.Empty;
        public string UrunAdi { get; set; } = string.Empty;
        public int Miktar { get; set; }
        public string? Aciklama { get; set; }
    }

    /// <summary>Gösterge panelindeki kategori grafiği için.</summary>
    public class KategoriOzetDto
    {
        public string Kategori { get; set; } = string.Empty;
        public int UrunSayisi { get; set; }
        public decimal StokDegeri { get; set; }
    }

    /// <summary>Gösterge panelindeki günlük giriş/çıkış grafiği için.</summary>
    public class GunlukHareketDto
    {
        public DateTime Gun { get; set; }
        public int GirisMiktari { get; set; }
        public int CikisMiktari { get; set; }
        public int HareketSayisi { get; set; }
    }
}
