# 🚀 ASP.NET Core MVC (.NET 8) SalesPulse — Satış Analiz Paneli
M&Y Yazılım Eğitim Akademi Danışmanlık bünyesinde aldığım eğitim sürecinde öğrendiklerimi pratiğe dökerek Dapper ve SQL Server ile uçtan uca bir satış analiz uygulaması geliştirdim. Amacım hazır bir CRUD yapısı oluşturmanın ötesine geçerek LocalDB üzerindeki SalesPulse veritabanına Stored Procedure'ler aracılığıyla erişen; KPI, sipariş ve müşteri analizlerini tek bir MVC Web projesinde buluşturan sürdürülebilir bir yapı ortaya koymaktı. Çünkü inanarak ve severek yapılan iş, er ya da geç başarıya ulaşır.

## 🛠️ Mimari ve Teknik Detaylar
- **MVC Mimarisi:** ASP.NET Core MVC (.NET 8) standartlarına uygun Controller, Razor View, DTO ve Service ayrımıyla sınıf içi DapperApp.Web düzeninde tek Web projesi kurgulandı.
- **Veri Erişimi:** ORM yerine Dapper + `Microsoft.Data.SqlClient`; sorgular `CommandDefinition` ve gerekirse `CommandType.StoredProcedure` ile çalıştırıldı.
- **Şema & SP:** `01_schema.sql`, `02_indexes.sql`, `03_stored_procedures.sql` ile SalesPulse tabloları, indeksler ve `sp_GetDashboardKpis`, `sp_GetOrdersPaged`, `sp_GetTopCustomersByRevenue`, `sp_GetOrderDetail` prosedürleri tanımlandı.
- **Toplu Veri:** Konsol generator `SqlBulkCopy` ile şehir, müşteri, ürün ve sipariş satırlarını basar; ağırlıklı katalog ile gerçekçi dağılım üretir.
- **DTO:** Ekran JSON’u `DashboardPayload`, `OrderFilter` / `PagedResult`, `AnalyticsPayload` gibi tiplerle taşındı; KPI aggregasyonu SQL tarafında kaldı.
- **DI:** `Extensions/ServiceRegistrations.cs` içinde `AppDbContext`, `IDashboardService`, `IOrderService`, `IAnalyticsService` scoped kayıtlandı.
- **Sayfalama:** Sipariş listesi `OFFSET/FETCH` ve sıralanabilir kolonlarla SP üzerinden döner.
- **Çoklu Sonuç:** Sipariş detayı `QueryMultiple` ile header + satırlar tek round-trip’te okundu.
- **CSV:** UTF-8 BOM ve TR Excel için `;` ayırıcı.
- **Arayüz:** Chart.js grafikleri, tarih aralığı, Bootstrap 5 ve özel `site.css` kartları.
## 📌 Uygulama Modülleri
▫️ **Veri & Altyapı**
- 🗄️ SalesPulse şema, indeks ve stored procedure script’leri
- 📦 DataGenerator konsolu — bulk insert ile seed
- 🔌 `AppDbContext` — LocalDB bağlantısı
▫️ **Kontrol Paneli**
- 📊 KPI kartları — sipariş, ciro, müşteri, ortalama sepet
- 📈 Aylık satış — ciro (sol eksen) ve sipariş adedi (sağ eksen)
- 🏙️ Kategori / şehir ilk 10
- 🍩 Sipariş durum pastası
- 🏆 En çok satan ürünler tablosu
▫️ **Sipariş Keşfi**
- 🔎 Filtre — metin, tarih, şehir, durum, tutar aralığı
- ↕️ Kolon başlığından sıralama
- 📄 Sayfalama (25 kayıt)
- 🧾 Modal detay — `QueryMultiple`
- ⬇️ CSV indirme
▫️ **Satış Analizi**
- 🔁 Tekrar müşteri oranı — dönem + önceki dönem karşılaştırması
- 👥 En çok ciro bırakan müşteriler (`HAVING` + SP)
- 📍 Şehir cirosu ve kategori-ay çizgisi
- 🛒 En çok satan ürünler
▫️ **Süre Ölçümü (ekstra)**
- ⏱️ `Stopwatch` ile pano, sipariş listesi ve analiz sorgu süreleri (ms)
## 💻 Kullanılan Teknoloji Yığını
**Backend & Framework:** ASP.NET Core MVC (.NET 8) │ C# │ Dapper │ Microsoft.Data.SqlClient  
**Veritabanı:** SQL Server LocalDB │ T-SQL (şema, indeks, stored procedure) │ SqlBulkCopy  
**Konfigürasyon:** `appsettings.json` (`ConnectionStrings:SqlConnection`)  
**Frontend & UI:** Razor Views │ Bootstrap 5 │ Chart.js │ HTML5 / CSS3 │ JavaScript (IIFE)
## 💡 Kazanımlar & Deneyim
M&Y Yazılım Eğitim Akademi Danışmanlık bünyesinde aldığım eğitim sürecinde, öğrendiklerimi pratiğe dökerek SalesPulse satış panelini geliştirdim. Bu çalışma sayesinde yalnızca bir dashboard çizmiş olmadım; aynı zamanda Dapper ile parametreli SQL ve stored procedure kullanımı, SQL tarafında KPI aggregasyonu, `OFFSET/FETCH` sayfalama, `QueryMultiple` ile çoklu result set, `HAVING` ile tekrar müşteri / top müşteri analitiği, `SqlBulkCopy` ile tohum veri ve Chart.js + Razor üzerinden JSON tabanlı arayüz konularında da deneyim kazandım.
Eğitim sürecime katkı sağlayan, bilgi ve tecrübeleriyle gelişimime destek olan Murat Yücedağ ve Erhan Gündüz hocalarıma emekleri için teşekkür ederim.
