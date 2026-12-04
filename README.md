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
<br>
<img width="857" height="714" alt="sehirCatCiro" src="https://github.com/user-attachments/assets/bcba24fa-0680-4041-8388-b723942026db" />


<br>
<img width="1911" height="825" alt="filtreleme_Excel" src="https://github.com/user-attachments/assets/6f6d445f-0442-4f55-9a58-fe9946aff671" />

<br>
<img width="1013" height="405" alt="SureOlc" src="https://github.com/user-attachments/assets/0b06867a-8661-4583-bdae-edd91577f27f" />

<br>
<img width="847" height="765" alt="enCokCiro" src="https://github.com/user-attachments/assets/6ddfa808-d32c-4c6b-9f52-ecfa80fc3940" />

<br>
<img width="750" height="334" alt="siparisDurum" src="https://github.com/user-attachments/assets/98766f60-654d-478d-804a-30d0754f05bb" />

<br>
<img width="1411" height="279" alt="satisOzet" src="https://github.com/user-attachments/assets/e990312b-f695-4900-ad0c-a2e3b5ac35bb" />

<br>
<img width="988" height="779" alt="enCokSATAU" src="https://github.com/user-attachments/assets/cabdeb0b-8a2c-47b5-b9cb-922c4f262ef5" />

<br>
<img width="750" height="334" alt="ctgilk10" src="https://github.com/user-attachments/assets/d4472b75-ac4a-44f0-a2a3-ac4508ada91f" />

<br>
<img width="730" height="312" alt="aylikSatis" src="https://github.com/user-attachments/assets/c6caeeba-7665-4b4b-b024-e72496d4c3ae" />

<br>
<img width="1320" height="517" alt="enCokSatanUrunler" src="https://github.com/user-attachments/assets/33a07896-232f-4cd6-b145-2ca852a9c006" />

<br>
<img width="992" height="865" alt="satisAnalizi" src="https://github.com/user-attachments/assets/74c3c46e-c7b4-476c-9bbc-304a00014472" />

<br>

<img width="750" height="334" alt="sehirilk10Ciro" src="https://github.com/user-attachments/assets/9eb918ad-881a-4f1e-bfe4-c0aad27c55e6" />


