using StokTakip.Entities.Concrete;

namespace StokTakip.DataAccess
{
    /// <summary>
    /// Uygulamayı denemek ve sunumda göstermek için örnek veriler (6 kategori, 6 tedarikçi, 36 ürün).
    ///
    /// Önemli: Ürünlerin stok miktarı doğrudan yazılmaz. Her ürün önce bir "açılış stoğu"
    /// girişiyle başlar, ardından son 30 güne yayılmış giriş/çıkış hareketleri sırayla
    /// uygulanır (StokHareketi.Uygula). Böylece her ürün için
    ///     stok = toplam giriş - toplam çıkış
    /// kuralı her zaman tutar ve stok hiçbir an eksiye düşmez.
    ///
    /// Veriler yalnızca veritabanında hiç ürün yokken (ilk açılışta) eklenir.
    /// </summary>
    public static class OrnekVeriYukleyici
    {
        // (Kod, Ad, Kategori, Tedarikçi, Birim Fiyat, Hedef Stok, Kritik Seviye)
        private static readonly (string Kod, string Ad, string Kat, string? Ted, decimal Fiyat, int Stok, int Kritik)[] Urunler =
        {
            ("ELK-001", "Kablosuz Mouse", "Elektronik", "Teknoloji A.Ş.", 349.90m, 45, 10),
            ("ELK-002", "USB-C Şarj Kablosu", "Elektronik", "Teknoloji A.Ş.", 129.90m, 6, 15),
            ("ELK-003", "Mekanik Klavye", "Elektronik", "Teknoloji A.Ş.", 1899.00m, 12, 5),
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

            ("KRT-001", "A4 Fotokopi Kağıdı (500'lü)", "Kırtasiye", "Ofis Dünyası Ltd.", 189.50m, 3, 20),
            ("KRT-002", "Tükenmez Kalem (Mavi)", "Kırtasiye", "Ofis Dünyası Ltd.", 12.50m, 240, 50),
            ("KRT-003", "Spiralli Defter A4", "Kırtasiye", "Ofis Dünyası Ltd.", 54.90m, 180, 40),
            ("KRT-004", "Zımba Makinesi", "Kırtasiye", "Ofis Dünyası Ltd.", 189.00m, 25, 8),
            ("KRT-005", "Yapışkanlı Not Kağıdı", "Kırtasiye", "Ofis Dünyası Ltd.", 34.90m, 12, 30),
            ("KRT-006", "Geniş Klasör", "Kırtasiye", "Ofis Dünyası Ltd.", 69.90m, 95, 25),
            ("KRT-007", "Fosforlu Kalem (4'lü)", "Kırtasiye", "Ofis Dünyası Ltd.", 89.90m, 48, 15),
            ("KRT-008", "Yazıcı Toneri", "Kırtasiye", "Bilişim Dağıtım A.Ş.", 1599.00m, 5, 4),

            ("TMZ-001", "Yüzey Temizleyici 1L", "Temizlik", null, 79.90m, 18, 10),
            ("TMZ-002", "Bulaşık Deterjanı 1.5L", "Temizlik", "Hijyen Kimya A.Ş.", 119.90m, 40, 12),
            ("TMZ-003", "Kağıt Havlu (12'li)", "Temizlik", "Hijyen Kimya A.Ş.", 249.90m, 7, 10),
            ("TMZ-004", "El Dezenfektanı 500ml", "Temizlik", "Hijyen Kimya A.Ş.", 89.90m, 55, 15),
            ("TMZ-005", "Jumbo Çöp Poşeti", "Temizlik", "Hijyen Kimya A.Ş.", 79.90m, 33, 10),

            ("MOB-001", "Ergonomik Ofis Sandalyesi", "Ofis Mobilyası", "Mobilya Ofis San. Tic.", 7499.00m, 6, 3),
            ("MOB-002", "Çalışma Masası 140cm", "Ofis Mobilyası", "Mobilya Ofis San. Tic.", 5999.00m, 4, 2),
            ("MOB-003", "3 Çekmeceli Dosya Dolabı", "Ofis Mobilyası", "Mobilya Ofis San. Tic.", 3299.00m, 1, 2),
            ("MOB-004", "Monitör Kolu", "Ofis Mobilyası", "Mobilya Ofis San. Tic.", 1199.00m, 13, 4),

            ("AMB-001", "Koli 40x30x30 (25'li)", "Ambalaj", "Paket Ambalaj Ltd.", 449.00m, 18, 10),
            ("AMB-002", "Koli Bandı (6'lı)", "Ambalaj", "Paket Ambalaj Ltd.", 129.90m, 64, 20),
            ("AMB-003", "Balonlu Naylon 50m", "Ambalaj", "Paket Ambalaj Ltd.", 389.00m, 9, 5),
            ("AMB-004", "Streç Film 2.5kg", "Ambalaj", "Paket Ambalaj Ltd.", 299.00m, 3, 6),
        };

        private static readonly string[] GirisNotlari = { "Tedarikçi sevkiyatı", "Haftalık sipariş", "Acil tedarik", "Kampanya alımı" };
        private static readonly string[] CikisNotlari = { "Satış", "Departman talebi", "Kurumsal sipariş", "Mağaza transferi", "Fire / hasarlı ürün" };

        public static void Yukle(StokTakipContext db)
        {
            if (db.Urunler.Any())
                return;   // Veritabanında zaten veri var; hiçbir şeye dokunma

            // ---- Kategoriler ----
            var kategoriler = new Dictionary<string, Kategori>
            {
                ["Elektronik"] = new() { Ad = "Elektronik", Aciklama = "Elektronik cihaz ve aksesuarlar" },
                ["Bilgisayar Bileşenleri"] = new() { Ad = "Bilgisayar Bileşenleri", Aciklama = "Donanım ve yedek parçalar" },
                ["Kırtasiye"] = new() { Ad = "Kırtasiye", Aciklama = "Ofis ve okul malzemeleri" },
                ["Temizlik"] = new() { Ad = "Temizlik", Aciklama = "Temizlik ürünleri" },
                ["Ofis Mobilyası"] = new() { Ad = "Ofis Mobilyası", Aciklama = "Masa, sandalye ve dolaplar" },
                ["Ambalaj"] = new() { Ad = "Ambalaj", Aciklama = "Kargo ve paketleme malzemeleri" },
            };
            db.Kategoriler.AddRange(kategoriler.Values);

            // ---- Tedarikçiler ----
            var tedarikciler = new Dictionary<string, Tedarikci>
            {
                ["Teknoloji A.Ş."] = new() { FirmaAdi = "Teknoloji A.Ş.", YetkiliKisi = "Ali Yılmaz", Telefon = "0212 555 10 10", Eposta = "satis@teknoloji.com" },
                ["Ofis Dünyası Ltd."] = new() { FirmaAdi = "Ofis Dünyası Ltd.", YetkiliKisi = "Ayşe Demir", Telefon = "0312 444 20 20", Eposta = "info@ofisdunyasi.com" },
                ["Bilişim Dağıtım A.Ş."] = new() { FirmaAdi = "Bilişim Dağıtım A.Ş.", YetkiliKisi = "Mert Kaya", Telefon = "0216 333 40 40", Eposta = "siparis@bilisimdagitim.com" },
                ["Mobilya Ofis San. Tic."] = new() { FirmaAdi = "Mobilya Ofis San. Tic.", YetkiliKisi = "Zeynep Şahin", Telefon = "0232 222 50 50", Eposta = "bilgi@mobilyaofis.com" },
                ["Paket Ambalaj Ltd."] = new() { FirmaAdi = "Paket Ambalaj Ltd.", YetkiliKisi = "Emre Çelik", Telefon = "0224 111 60 60", Eposta = "satis@paketambalaj.com" },
                ["Hijyen Kimya A.Ş."] = new() { FirmaAdi = "Hijyen Kimya A.Ş.", YetkiliKisi = "Elif Arslan", Telefon = "0262 777 70 70", Eposta = "musteri@hijyenkimya.com" },
            };
            db.Tedarikciler.AddRange(tedarikciler.Values);

            // ---- Ürünler ve hareketleri ----
            var rastgele = new Random(2026);   // sabit tohum: her bilgisayarda aynı veriler
            var bugun = DateTime.Today;

            foreach (var v in Urunler)
            {
                var urun = new Urun
                {
                    Kod = v.Kod,
                    Ad = v.Ad,
                    Kategori = kategoriler[v.Kat],
                    Tedarikci = v.Ted != null ? tedarikciler[v.Ted] : null,
                    BirimFiyat = v.Fiyat,
                    KritikStok = v.Kritik
                    // StokMiktari yazılmaz: 0'dan başlar, yalnızca hareketlerle değişir
                };
                db.Urunler.Add(urun);

                foreach (var hareket in HareketleriUret(urun, v.Stok, rastgele, bugun))
                {
                    hareket.Uygula(urun);          // çıkışta yetersiz stok kontrolü burada yapılır
                    db.StokHareketleri.Add(hareket);
                }
            }

            db.SaveChanges();
        }

        /// <summary>
        /// Bir ürün için tarih sırasına göre hareketler üretir; sonuçta stok tam olarak
        /// <paramref name="hedefStok"/> olur ve hiçbir an eksiye düşmez.
        ///
        /// Yöntem: bugünkü (hedef) stoktan başlayıp geçmişe doğru gidilir.
        /// Geçmişe giderken bir çıkış, önceki stoğu artırır; bir giriş ise azaltır
        /// (bu yüzden giriş miktarı o anki stoğu aşamaz). En başta kalan miktar
        /// 30 gün önceki "açılış stoğu" olur.
        /// </summary>
        private static List<StokHareketi> HareketleriUret(Urun urun, int hedefStok, Random r, DateTime bugun)
        {
            var hareketler = new List<StokHareketi>();
            int stok = hedefStok;   // geriye doğru giderken "o günden sonraki" stok

            for (int gun = 0; gun <= 29; gun++)
            {
                if (r.NextDouble() > 0.25) continue;   // her gün hareket olmaz

                var tarih = bugun.AddDays(-gun).AddHours(r.Next(9, 18)).AddMinutes(r.Next(0, 60));
                if (tarih > DateTime.Now) continue;    // gelecekte hareket olmaz

                bool giris = stok >= 5 && r.NextDouble() < 0.35;
                if (giris)
                {
                    int miktar = r.Next(5, Math.Min(30, stok) + 1);
                    stok -= miktar;   // girişten önce stok daha azdı
                    hareketler.Add(Yeni(urun, true, miktar, tarih, GirisNotlari[r.Next(GirisNotlari.Length)]));
                }
                else
                {
                    int miktar = r.Next(1, 12);
                    stok += miktar;   // çıkıştan önce stok daha fazlaydı
                    hareketler.Add(Yeni(urun, false, miktar, tarih, CikisNotlari[r.Next(CikisNotlari.Length)]));
                }
            }

            // 30 gün önceki açılış stoğu (kalan miktar)
            if (stok > 0)
                hareketler.Add(Yeni(urun, true, stok, bugun.AddDays(-30).AddHours(9), "Açılış stoğu"));

            // Uygulama sırası: eskiden yeniye
            hareketler.Reverse();
            return hareketler;
        }

        private static StokHareketi Yeni(Urun urun, bool giris, int miktar, DateTime tarih, string aciklama)
        {
            StokHareketi h = giris ? new GirisHareketi() : new CikisHareketi();
            h.Urun = urun;
            h.Miktar = miktar;
            h.Tarih = tarih;
            h.Aciklama = aciklama;
            return h;
        }
    }
}
