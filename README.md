<h1 align="center">🚀 SalesERP</h1>

**SalesERP**, tedarik ve dağıtım sektöründe faaliyet gösteren işletmelerin saha satış, sipariş ve stok yönetimi süreçlerini tek bir merkezden yönetebilmesi için geliştirdiğim bir web uygulamasıdır. Saha çalışanı müşteriyi seçer, ürünleri ve stok durumunu görür, ardından siparişi oluşturur. Merkez ekibi ise siparişleri, stok girişlerini, faturaları ve ödemeleri aynı sistemden takip eder.

Bir ürünün **stoğa girişinden müşteriye satışına ve ödemesinin alınmasına kadar** uzanan süreç, SalesERP'de bir araya gelir.

## 🎯 Neden geliştirdim?

Siparişler telefon, mesaj ve ayrı tablolar üzerinden takip edildiğinde bilgiler dağılabiliyor. Hangi üründen ne kadar kaldığını, siparişin hangi aşamada olduğunu veya ödemenin yapılıp yapılmadığını görmek zorlaşıyor.

SalesERP bu süreci iki çalışma alanıyla kolaylaştırır:

- **Saha satış paneli:** Müşteri seçimi, ürün kataloğu, stok görüntüleme, sepet ve sipariş oluşturma.
- **Yönetim paneli:** Sipariş onayı ve teslimat takibi, ürün ve stok yönetimi, fatura, ödeme, taksit ve kullanıcı yönetimi.

## 🧱 Projenin teknik yapısı

Proje, her bölümün belirli bir işi üstlendiği **çok katmanlı bir yapıda** geliştirilmiştir:

```text
SalesERP.Entity          Ürün, müşteri ve sipariş gibi temel veri modelleri
SalesERP.DataAccess      Veritabanı işlemleri ve EF Core migration'ları
SalesERP.DTO             Katmanlar arasında taşınan veriler
SalesERP.Business        İş kuralları ve servisler
Shared                   Ortak doğrulama ve yetkilendirme bileşenleri
SalesERP.Api             Arayüzün kullandığı REST API
SalesERP.UI              Yönetim ve saha satış ekranları
```

## 🛠️ Kullanılan Teknolojiler ve Tasarım Yaklaşımları

### Kullanılan Teknolojiler

| Alan | Teknolojiler |
| :--- | :--- |
| **Uygulama** | C#, .NET 8, ASP.NET Core MVC, ASP.NET Core Web API |
| **Veritabanı** | PostgreSQL, Entity Framework Core, Npgsql |
| **Arayüz** | HTML, CSS, JavaScript, Razor Views, Bootstrap, jQuery |
| **Kimlik ve güvenlik** | ASP.NET Core Identity, JWT, Hashids |
| **Doğrulama ve veri dönüşümü** | FluentValidation, AutoMapper |
| **Arama ve listeleme** | Gridify, X.PagedList |
| **Geliştirme araçları** | Docker Compose, Swagger |
| **Test altyapısı** | xUnit, Moq, FluentAssertions, Playwright, Testcontainers |

### Mimari ve Tasarım Yaklaşımları

| Alan | Kullanılan yaklaşım |
| :--- | :--- |
| **Yazılım mimarisi** | N-Tier Architecture |
| **Veri erişimi** | Repository Pattern |
| **İş mantığı** | Service Layer (Manager) |
| **Bağımlılık yönetimi** | Dependency Injection |
| **Arayüz mimarisi** | MVC Areas, ViewComponents |


## 📸 Ekran Görüntüleri

### 1. Müşteri seçimi

Saha çalışanı, kayıtlı müşterileri görüntüleyebilir, arama yapabilir, şehir ve ilçeye göre filtreleyebilir ve ilgili müşteriyi seçerek sipariş oluşturma sürecini başlatabilir.

![Saha satış müşteri seçimi](docs/images/screenshots/Customer-1.png)

![Saha satış müşteri listesi](docs/images/screenshots/Customer-2.png)

### 2. Ürün kataloğu

Saha çalışanı, ürünleri görselleri, fiyatları ve güncel stok bilgileriyle birlikte görüntüleyebilir ve ihtiyaç duyulan ürünleri sepete ekleyebilir.

![Saha satış ürün kataloğu](docs/images/screenshots/Product-1.png)

![Ürün kataloğunun devamı](docs/images/screenshots/Product-2.png)

### 3. Sepet

Saha çalışanı, sepete eklediği ürünleri, ürün miktarlarını ve toplam sipariş tutarını görüntüleyebilir.

![Ürün sepeti](docs/images/screenshots/Product-3.png)

### 4. Sipariş oluşturma

Saha çalışanı, teslimat adresini ve sipariş notunu girerek ürünleri ve toplam tutarı kontrol edebilir, ardından siparişi merkeze iletebilir.

![Sipariş oluşturma ekranı](docs/images/screenshots/Sipariş-1.png)

![Sipariş özeti ve merkeze gönderme](docs/images/screenshots/Sipariş-2.png)

### 5. Yönetim paneli

Merkez ekibi, yönetim paneli üzerinden günlük operasyonları, son siparişleri ve güncel stok durumunu takip edebilir.

![Yönetim paneli özeti](docs/images/screenshots/Admin-Dashboard.png)

Ürün listesinde fiyatlar, stok miktarları ve ürün bilgileri yönetilir.

![Yönetim paneli ürün listesi](docs/images/screenshots/Admin-Product.png)

Müşteri listesinde sektör, bölge ve iletişim bilgileri görüntülenir; kayıtlar aranabilir ve filtrelenebilir.

![Yönetim paneli müşteri listesi](docs/images/screenshots/Admin-Customer.png)

Merkez ekibi, ürünlerin stok girişlerini, tedarikçi bilgilerini, miktarlarını ve alış fiyatlarını takip edebilir.

![Yönetim paneli stok kabul listesi](https://github.com/user-attachments/assets/774521c7-123b-4cce-b959-05ed26a3d4a1)

Yeni müşteriler iletişim, sektör ve adres bilgileriyle kaydedilebilir.

![Yönetim paneli müşteri ekleme](docs/images/screenshots/Customer-Ekleme%20sayfası.png)
