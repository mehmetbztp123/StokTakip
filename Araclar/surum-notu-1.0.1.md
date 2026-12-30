## StokTakip v1.0.1 — Envanter Yönetim Sistemi

Hata düzeltme sürümü.

### Düzeltilenler
- Kategoriler ve Tedarikçiler ekranında ilişki listesinin ("Urunler") tabloda `System.Collections...` metniyle sütun olarak görünmesi giderildi.
- Ürün Ekle / Düzenle penceresi büyütüldü; Açıklama alanı artık kesilmiyor.
- Stok Girişi / Çıkışı penceresindeki ürün açılır listesi genişletildi; ürün kodları tam görünüyor.

### Kurulum
1. Aşağıdaki **StokTakip_Kurulum_1.0.1.exe** dosyasını indirip çalıştırın.
2. Windows SmartScreen uyarısında "Ek bilgi" → "Yine de çalıştır" seçin (dosya imzalı değildir).
3. Sihirbazı tamamlayın. .NET ve SQL Server LocalDB kurulum dosyasına dahildir.

Önceki sürüm kuruluysa üzerine kurulabilir; veritabanı korunur.

Yapay zekâ asistanı için isteğe bağlı olarak [Ollama](https://ollama.com) kurup `ollama pull qwen3:8b` komutunu çalıştırın.
