## StokTakip v1.0.0 — Envanter Yönetim Sistemi

Nesne Tabanlı Programlama dersi dönem projesinin ilk teslim sürümü.

### Kurulum
1. Aşağıdaki **StokTakip_Kurulum_1.0.0.exe** dosyasını indirin.
2. Çalıştırın ve kurulum sihirbazını tamamlayın (yönetici onayı istenir).
3. Masaüstündeki **StokTakip** kısayolundan uygulamayı açın.

- .NET çalışma ortamı kurulum dosyasının içindedir; ayrıca kurulması gerekmez.
- SQL Server LocalDB bilgisayarda yoksa kurulum sırasında otomatik kurulur.
- Yapay zekâ asistanı için [Ollama](https://ollama.com) kurulu olmalı ve `ollama pull qwen3:8b` komutuyla model indirilmelidir (isteğe bağlı; uygulamanın diğer bölümleri Ollama olmadan çalışır).

### Özellikler
- Gösterge paneli (özet kartlar, kategori ve günlük hareket grafikleri)
- Ürün, kategori ve tedarikçi yönetimi (CRUD, doğrulama)
- Stok giriş / çıkış hareketleri ve hareket geçmişi
- DevExpress XtraReports ile PDF raporları (Stok Durum, Kritik Stok, Hareket)
- Yerel yapay zekâ (Ollama) ile stok analizi ve soru-cevap asistanı

### Teknolojiler
C# · .NET 10 · Windows Forms · DevExpress 26.2 · Entity Framework Core 10 · SQL Server LocalDB · Ollama
