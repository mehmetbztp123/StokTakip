using StokTakip.Entities.Concrete;

namespace StokTakip.DataAccess
{
    /// <summary>
    /// Uygulamayı denemek ve sunumda göstermek için ek örnek veriler.
    /// Veriler yalnızca bir kez eklenir: "Ofis Mobilyası" kategorisi varsa hiçbir şey yapılmaz.
    /// Mevcut veritabanını silmeye gerek kalmadan çalışır.
    /// </summary>
    public static class OrnekVeriYukleyici
    {
        private const string IsaretKategori = "Ofis Mobilyası";

        public static void Yukle(StokTakipContext db)
        {
            if (db.Kategoriler.Any(k => k.Ad == IsaretKategori))
                return;

            // ---- Kategoriler (mevcut olanlar ada göre bulunur, yoksa eklenir) ----
            var kategoriler = new Dictionary<string, Kategori>();
            Kategori KategoriGetir(string ad, string aciklama)
            {
                var k = db.Kategoriler.FirstOrDefault(x => x.Ad == ad);
                if (k == null)
                {
                    k = new Kategori { Ad = ad, Aciklama = aciklama };
                    db.Kategoriler.Add(k);
                }
                kategoriler[ad] = k;
                return k;
            }

            KategoriGetir("Elektronik", "Elektronik cihaz ve aksesuarlar");
            KategoriGetir("Kırtasiye", "Ofis ve okul malzemeleri");
            KategoriGetir("Temizlik", "Temizlik ürünleri");
            KategoriGetir("Bilgisayar Bileşenleri", "Donanım ve yedek parçalar");
            KategoriGetir(IsaretKategori, "Masa, sandalye ve dolaplar");
            KategoriGetir("Ambalaj", "Kargo ve paketleme malzemeleri");

            // ---- Tedarikçiler ----
            var tedarikciler = new Dictionary<string, Tedarikci>();
            Tedarikci TedarikciGetir(string firma, string yetkili, string tel, string eposta)
            {
                var t = db.Tedarikciler.FirstOrDefault(x => x.FirmaAdi == firma);
                if (t == null)
                {
                    t = new Tedarikci { FirmaAdi = firma, YetkiliKisi = yetkili, Telefon = tel, Eposta = eposta };
                    db.Tedarikciler.Add(t);
                }
                tedarikciler[firma] = t;
                return t;
            }

            TedarikciGetir("Teknoloji A.Ş.", "Ali Yılmaz", "0212 555 10 10", "satis@teknoloji.com");
            TedarikciGetir("Ofis Dünyası Ltd.", "Ayşe Demir", "0312 444 20 20", "info@ofisdunyasi.com");
            TedarikciGetir("Bilişim Dağıtım A.Ş.", "Mert Kaya", "0216 333 40 40", "siparis@bilisimdagitim.com");
            TedarikciGetir("Mobilya Ofis San. Tic.", "Zeynep Şahin", "0232 222 50 50", "bilgi@mobilyaofis.com");
            TedarikciGetir("Paket Ambalaj Ltd.", "Emre Çelik", "0224 111 60 60", "satis@paketambalaj.com");
            TedarikciGetir("Hijyen Kimya A.Ş.", "Elif Arslan", "0262 777 70 70", "musteri@hijyenkimya.com");

            // ---- 30 yeni ürün ----
            // (Kod, Ad, Kategori, Tedarikçi, Fiyat, Stok, Kritik)
            var urunVerisi = new (string Kod, string Ad, string Kat, string? Ted, decimal Fiyat, int Stok, int Kritik)[]
            {
                ("ELK-004", "Bluetooth Kulaklık", "Elektronik", "Teknoloji A.Ş.", 899.90m, 34, 10),
                ("ELK-005", "27\" IPS Monitör", "Elektronik", "Teknoloji A.Ş.", 6499.00m, 8, 4),
                ("ELK-006", "Full HD Webcam", "Elektronik", "Teknoloji A.Ş.", 1249.00m, 4, 6),
                ("ELK-007", "Powerbank 20000 mAh", "Elektronik", "Teknoloji A.Ş.", 749.90m, 27, 10),
                ("ELK-008", "HDMI Kablo 2m", "Elektronik", "Bilişim Dağıtım A.Ş.", 149.90m, 60, 20),
                ("ELK-009", "Alüminyum Laptop Standı", "Elektronik", "Teknoloji A.Ş.", 549.00m, 15, 5),

                ("BLG-001", "SSD 1TB NVMe", "Bilgisayar Bileşenleri", "Bilişim Dağıtım A.Ş.", 2899.00m, 22, 8),
                ("BLG-002", "RAM 16GB DDR5", "Bilgisayar Bileşenleri", "Bilişim Dağıtım A.Ş.", 2399.00m, 9, 10),
                ("BLG-003", "Ekran Kartı 8GB", "Bilgisayar Bileşenleri", "Bilişim Dağıtım A.Ş.", 13499.00m, 3, 2),
                ("BLG-004", "Güç Kaynağı 650W", "Bilgisayar Bileşenleri", "Bilişim Dağıtım A.Ş.", 2199.00m, 11, 4),
                ("BLG-005", "İşlemci Soğutucu", "Bilgisayar Bileşenleri", "Bilişim Dağıtım A.Ş.", 899.00m, 2, 5),
                ("BLG-006", "Harici Disk 2TB", "Bilgisayar Bileşenleri", "Teknoloji A.Ş.", 2749.00m, 14, 5),

                ("KRT-003", "Spiralli Defter A4", "Kırtasiye", "Ofis Dünyası Ltd.", 54.90m, 180, 40),
                ("KRT-004", "Zımba Makinesi", "Kırtasiye", "Ofis Dünyası Ltd.", 189.00m, 25, 8),
                ("KRT-005", "Yapışkanlı Not Kağıdı", "Kırtasiye", "Ofis Dünyası Ltd.", 34.90m, 12, 30),
                ("KRT-006", "Geniş Klasör", "Kırtasiye", "Ofis Dünyası Ltd.", 69.90m, 95, 25),
                ("KRT-007", "Fosforlu Kalem (4'lü)", "Kırtasiye", "Ofis Dünyası Ltd.", 89.90m, 48, 15),
                ("KRT-008", "Yazıcı Toneri", "Kırtasiye", "Bilişim Dağıtım A.Ş.", 1599.00m, 5, 4),

                ("TMZ-002", "Bulaşık Deterjanı 1.5L", "Temizlik", "Hijyen Kimya A.Ş.", 119.90m, 40, 12),
                ("TMZ-003", "Kağıt Havlu (12'li)", "Temizlik", "Hijyen Kimya A.Ş.", 249.90m, 7, 10),
                ("TMZ-004", "El Dezenfektanı 500ml", "Temizlik", "Hijyen Kimya A.Ş.", 89.90m, 55, 15),
                ("TMZ-005", "Jumbo Çöp Poşeti", "Temizlik", "Hijyen Kimya A.Ş.", 79.90m, 33, 10),

                ("MOB-001", "Ergonomik Ofis Sandalyesi", IsaretKategori, "Mobilya Ofis San. Tic.", 7499.00m, 6, 3),
                ("MOB-002", "Çalışma Masası 140cm", IsaretKategori, "Mobilya Ofis San. Tic.", 5999.00m, 4, 2),
                ("MOB-003", "3 Çekmeceli Dosya Dolabı", IsaretKategori, "Mobilya Ofis San. Tic.", 3299.00m, 1, 2),
                ("MOB-004", "Monitör Kolu", IsaretKategori, "Mobilya Ofis San. Tic.", 1199.00m, 13, 4),

                ("AMB-001", "Koli 40x30x30 (25'li)", "Ambalaj", "Paket Ambalaj Ltd.", 449.00m, 18, 10),
                ("AMB-002", "Koli Bandı (6'lı)", "Ambalaj", "Paket Ambalaj Ltd.", 129.90m, 64, 20),
                ("AMB-003", "Balonlu Naylon 50m", "Ambalaj", "Paket Ambalaj Ltd.", 389.00m, 9, 5),
                ("AMB-004", "Streç Film 2.5kg", "Ambalaj", "Paket Ambalaj Ltd.", 299.00m, 3, 6),
            };

            var yeniUrunler = new List<Urun>();
            foreach (var v in urunVerisi)
            {
                if (db.Urunler.Any(u => u.Kod == v.Kod)) continue;

                var urun = new Urun
                {
                    Kod = v.Kod,
                    Ad = v.Ad,
                    Kategori = kategoriler[v.Kat],
                    Tedarikci = v.Ted != null ? tedarikciler[v.Ted] : null,
                    BirimFiyat = v.Fiyat,
                    StokMiktari = v.Stok,
                    KritikStok = v.Kritik
                };
                db.Urunler.Add(urun);
                yeniUrunler.Add(urun);
            }

            db.SaveChanges();

            // ---- Son 30 güne yayılmış örnek stok hareketleri (grafikler ve yapay zekâ için) ----
            // Not: Bunlar geçmiş kayıtlardır; ürünlerin güncel stok miktarı yukarıda verilmiştir.
            var tumUrunler = db.Urunler.ToList();
            var rastgele = new Random(2026);   // sabit tohum: her bilgisayarda aynı veriler
            string[] girisNotlari = { "Tedarikçi sevkiyatı", "Haftalık sipariş", "Acil tedarik", "Kampanya alımı" };
            string[] cikisNotlari = { "Satış", "Departman talebi", "Kurumsal sipariş", "Mağaza transferi", "Fire / hasarlı ürün" };

            for (int gun = 30; gun >= 0; gun--)
            {
                int hareketSayisi = rastgele.Next(1, 5);
                for (int i = 0; i < hareketSayisi; i++)
                {
                    var urun = tumUrunler[rastgele.Next(tumUrunler.Count)];
                    bool giris = rastgele.NextDouble() < 0.4;
                    int miktar = giris ? rastgele.Next(5, 40) : rastgele.Next(1, 12);
                    var tarih = DateTime.Today.AddDays(-gun).AddHours(rastgele.Next(9, 18)).AddMinutes(rastgele.Next(0, 60));
                    if (tarih > DateTime.Now) tarih = DateTime.Now.AddMinutes(-rastgele.Next(5, 120));

                    StokHareketi hareket = giris ? new GirisHareketi() : new CikisHareketi();
                    hareket.UrunId = urun.Id;
                    hareket.Miktar = miktar;
                    hareket.Tarih = tarih;
                    hareket.Aciklama = giris
                        ? girisNotlari[rastgele.Next(girisNotlari.Length)]
                        : cikisNotlari[rastgele.Next(cikisNotlari.Length)];
                    db.StokHareketleri.Add(hareket);
                }
            }

            db.SaveChanges();
        }
    }
}
