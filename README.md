<p align="center"><img src="StokTakip.UI/Assets/logo_yatay_koyu.png" alt="StokTakip" width="420"></p>

# Stok Takip Sistemi

Nesne Tabanlı Programlama dersi dönem projesi. Küçük bir işletmenin ürün, kategori, tedarikçi ve stok giriş/çıkış hareketlerini takip eden, yapay zekâ destekli bir Windows masaüstü uygulaması.

## Özellikler

- **Gösterge paneli:** özet kartlar (toplam ürün, kritik stok, stok değeri, son 7 gün hareket), kategori dağılımı ve 14 günlük giriş/çıkış grafikleri, sipariş verilmesi gereken ürünler
- **Modern arayüz:** DevExpress Fluent Design pencere, daraltılabilir sol menü, açılış ekranı, tema seçimi
- **Ürün yönetimi:** ekleme, listeleme, güncelleme ve silme (CRUD), kritik stok seviyesindeki ürünlerin kırmızı renkle vurgulanması
- **Kategori ve tedarikçi yönetimi:** doğrudan tablo üzerinde ekleme ve düzenleme, satır bazında doğrulama
- **Stok hareketleri:** giriş/çıkış kaydı, yetersiz stok kontrolü, renkli hareket geçmişi
- **PDF raporları (DevExpress XtraReports):** Stok Durum Raporu, Kritik Stok / Sipariş Listesi ve Hareket Raporu; önizleme, yazdırma ve PDF olarak kaydetme
- **Dışa aktarma:** listeleri Excel (.xlsx) ve PDF olarak kaydetme
- **Yapay zekâ asistanı:** kritik stok analizi, sipariş önerisi ve stok verisi hakkında doğal dille soru-cevap (Ollama ile yerel model)
- **Örnek veri:** 6 kategori, 6 tedarikçi, 36 ürün ve son 30 güne yayılmış stok hareketleri ilk açılışta otomatik eklenir

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / Platform | C#, .NET 10, Windows Forms |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz | DevExpress WinForms 26.2 (FluentDesignForm, AccordionControl, GridControl, ChartControl, LayoutControl, LookUpEdit, Fluent Splash Screen) |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core 10 (Code-First, Migrations) |
| Yapay zekâ | Ollama (yerel LLM), HttpClient ile REST API çağrısı |

## Mimari

Proje dört katmandan oluşur:

```
StokTakip.Entities    → Varlık sınıfları (Urun, Kategori, Tedarikci, StokHareketi...)
StokTakip.DataAccess  → EF Core DbContext ve repository sınıfları
StokTakip.Business    → İş kuralları, doğrulama, yapay zekâ servisleri
StokTakip.UI          → DevExpress formları
```

### Kullanılan OOP kavramları

| Kavram | Nerede |
|---|---|
| Soyut sınıf | `BaseEntity`, `StokHareketi`, `ServiceBase<T>`, `KayitListeFormu<T>`, `YuvarlakKart` |
| Arayüz (interface) | `IEntity`, `IRepository<T>`, `IUrunRepository`, `IService<T>`, `IYapayZekaServisi` |
| Kalıtım | `GirisHareketi`/`CikisHareketi` → `StokHareketi`, `UrunService` → `ServiceBase<Urun>`, `KategoriForm` → `KayitListeFormu<Kategori>`, `KpiKarti`/`BaslikBandi` → `YuvarlakKart` |
| Çok biçimlilik | `StokHareketi.StokEtkisi`, `TurAdi`, `Uygula()` alt sınıflarda farklı davranır; servislerde `Dogrula()` override edilir |
| Kapsülleme | `Urun.StokMiktari` dışarıdan değiştirilemez (yalnızca stok hareketleriyle değişir), `Urun.KritikStok` negatif değerde hata fırlatır, hesaplanan `KritikSeviyede` ve `StokDegeri` özellikleri |
| Generic yapılar | `IRepository<T>`, `EfRepository<T>`, `ServiceBase<T>`, `KayitListeFormu<T>` |
| Koleksiyonlar | `List<T>`, `ICollection<T>`, `BindingList<T>` |
| İstisna yönetimi | Özel `IsKuraliException` ve `YapayZekaException`, merkezi hata gösterimi (`Mesaj.Hata`) |

## Veritabanı

| Tablo | Açıklama | İlişki |
|---|---|---|
| Kategoriler | Ürün kategorileri | 1 kategori → N ürün |
| Tedarikciler | Tedarikçi firmalar | 1 tedarikçi → N ürün (isteğe bağlı) |
| Urunler | Ürün bilgileri ve stok miktarı | — |
| StokHareketleri | Giriş/çıkış kayıtları (`HareketTuru` sütunu ile tek tabloda kalıtım) | 1 ürün → N hareket |

- Veritabanı şeması **EF Core Migrations** ile yönetilir (`StokTakip.DataAccess/Migrations`). Uygulama açılışta bekleyen Migration'ları otomatik uygular.
- Veritabanı boşsa örnek veriler (6 kategori, 6 tedarikçi, 36 ürün ve son 30 günün hareketleri) eklenir. Her ürünün stoğu "açılış stoğu" girişi ve sonraki hareketlerle oluşur; yani **stok = girişler − çıkışlar** her zaman tutar.
- Stok hareketleri silinemez ve düzenlenemez; hareketi olan ürün de silinemez (iz kaydı korunur).
- Şemada değişiklik yapıldığında yeni Migration oluşturmak için: `Araclar\migration-olustur.bat YeniMigrationAdi`
- Veritabanını sıfırlayıp örnek verilere dönmek için (ör. demo öncesi): `Araclar\veritabani-sifirla.bat`

## Kurulum ve Çalıştırma

1. Gereksinimler: Visual Studio 2026 (.NET masaüstü geliştirme), DevExpress 26.2, SQL Server Express LocalDB
2. Repoyu klonlayın ve `StokTakip.slnx` dosyasını açın.
3. `StokTakip.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın.
4. LocalDB'nin çalıştığından emin olun:
   ```
   sqllocaldb start MSSQLLocalDB
   ```
5. (Yapay zekâ için) [Ollama](https://ollama.com) kurun ve bir model indirin:
   ```
   ollama pull qwen3:8b
   ```
   Daha düşük donanımlı bilgisayarlarda `qwen3:4b` de kullanılabilir.
   Farklı bir model kullanacaksanız `appsettings.json` içindeki `Model` değerini değiştirin.
6. `StokTakip.UI` projesini başlangıç projesi yapıp **F5** ile çalıştırın.

## Kurulum Dosyası (Setup .exe) Oluşturma

1. [Inno Setup 6](https://jrsoftware.org/isinfo.php) kurun (`winget install JRSoftware.InnoSetup`).
2. (İsteğe bağlı) `SqlLocalDB.msi` dosyasını `Setup/redist` klasörüne koyun; böylece kurulum, LocalDB'si olmayan bilgisayarlara LocalDB'yi de kurar (ayrıntılar `Setup/redist/BENIOKU.txt`).
3. `Setup/setup-olustur.bat` dosyasını çalıştırın.
4. Kurulum dosyası `Setup/Output/StokTakip_Kurulum_1.0.1.exe` olarak oluşur.

Kurulum dosyası .NET çalışma ortamını içerir; hedef bilgisayarda ayrıca .NET kurulumu gerekmez.

## Proje Raporu

- [StokTakip_Proje_Raporu.pdf](Rapor/StokTakip_Proje_Raporu.pdf) — YMH219 dönem projesi raporu (PDF)
- [StokTakip_Proje_Raporu.docx](Rapor/StokTakip_Proje_Raporu.docx) — aynı raporun düzenlenebilir Word sürümü
- [Rapor/ekranlar](Rapor/ekranlar) — uygulama ve kurulum ekran görüntüleri
- [Rapor/pdf](Rapor/pdf) — uygulamanın ürettiği örnek PDF raporlar

## Yapay Zekâ Kullanımı Hakkında Not

Uygulamanın yapay zekâ özelliği yerel bir Ollama modeli ile çalışır. Geliştirme sürecinde kod yazımında yapay zekâ araçlarından da yararlanılmıştır; bu durum proje raporunda belirtilmiştir.
