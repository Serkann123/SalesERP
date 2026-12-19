# SalesERP — Saha Satış, Sipariş ve Stok Yönetim Platformu

**SalesERP**, ürün satan bir işletmenin saha ekibi ile merkez ofis arasındaki işleri yönetmek için geliştirdiğim web uygulamasıdır. Saha çalışanı müşteriyi seçer, ürünleri ve stok durumunu görür, ardından siparişi oluşturur. Merkez ekibi ise siparişleri, stok girişlerini, faturaları ve ödemeleri aynı sistemden takip eder.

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

Örneğin saha çalışanı sipariş oluşturduğunda ekran isteği API'ye iletir. İş kuralları siparişi değerlendirir; veritabanı işlemleri kaydı PostgreSQL'e yazar. Bu ayrım, kodun düzenli kalmasını ve özelliklerin ayrı ayrı test edilmesini kolaylaştırır.

## 🛠️ Kullanılan Teknolojiler ve Tasarım Yaklaşımları

| Alan | Teknolojiler ve yaklaşımlar |
| :--- | :--- |
| **Uygulama** | C#, .NET 8, Web API |
| **Veritabanı** | PostgreSQL, Entity Framework Core, Npgsql |
| **Arayüz** | Razor Views, Bootstrap, jQuery |
| **Kimlik ve güvenlik** | ASP.NET Core Identity, JWT, Hashids |
| **Doğrulama ve veri dönüşümü** | FluentValidation, AutoMapper |
| **Arama ve listeleme** | Gridify, X.PagedList |
| **Geliştirme araçları** | Docker Compose, Swagger |
| **Test altyapısı** | xUnit, Moq, FluentAssertions, Playwright, Testcontainers |

Projede **çok katmanlı mimari** kullanılır. Veri erişimi için **Repository**, iş kuralları için **Service/Manager** yaklaşımı uygulanır. Yönetim ve saha satış ekranları **MVC Areas** ile ayrılır; ortak arayüz parçaları **ViewComponents** ile yeniden kullanılır. Servislerin otomatik kaydında **Scrutor** kullanılır.

## 📸 Ekran Görüntüleri

Ekranlar, saha çalışanının müşteriyi seçmesinden siparişi merkeze göndermesine kadar izlediği sırayla gösterilmiştir. Son bölümde yönetim paneli yer alır.

### 1. Müşteri seçimi

Saha çalışanı müşterileri arayabilir, şehir ve ilçeye göre filtreleyebilir ve siparişi başlatacağı müşteriyi seçebilir.

![Saha satış müşteri seçimi](docs/images/screenshots/Customer-1.png)

![Saha satış müşteri listesi](docs/images/screenshots/Customer-2.png)

### 2. Ürün kataloğu

Seçilen müşteri için ürünler, görselleri, fiyatları ve stok durumlarıyla listelenir.

![Saha satış ürün kataloğu](docs/images/screenshots/Product-1.png)

![Ürün kataloğunun devamı](docs/images/screenshots/Product-2.png)

### 3. Sepet

Saha çalışanı seçtiği ürünlerin miktarlarını ve toplam tutarı sepetten kontrol eder.

![Ürün sepeti](docs/images/screenshots/Product-3.png)

### 4. Sipariş oluşturma

Teslimat adresi ve sipariş notu girilir; ürünler ve toplam tutar kontrol edilerek sipariş merkeze gönderilir.

![Sipariş oluşturma ekranı](docs/images/screenshots/Sipariş-1.png)

![Sipariş özeti ve merkeze gönderme](docs/images/screenshots/Sipariş-2.png)

### 5. Yönetim paneli

Merkez ekibi günlük operasyonları, son siparişleri ve stok durumunu yönetim panelinden izler.

![Yönetim paneli özeti](docs/images/screenshots/Admin-Dashboard.png)

Ürün listesinde fiyatlar, stok miktarları ve ürün bilgileri yönetilir.

![Yönetim paneli ürün listesi](docs/images/screenshots/Admin-Product.png)

Müşteri listesinde sektör, bölge ve iletişim bilgileri görüntülenir; kayıtlar aranabilir ve filtrelenebilir.

![Yönetim paneli müşteri listesi](docs/images/screenshots/Admin-Customer.png)

Yeni müşteriler iletişim, sektör ve adres bilgileriyle kaydedilebilir.

![Yönetim paneli müşteri ekleme](docs/images/screenshots/Customer-Ekleme%20sayfası.png)
