# SalesERP API Test Rehberi

Bu paket API katmanını altı ayrı açıdan denetleyen `SalesERP.Api.Tests` projesini içerir. Entity bazlı ayrıntılı kapsam için `API_ENTITY_TEST_MATRIX.md` dosyasına bakın.

## Kapsam

| Test türü | Kapsanan davranışlar |
|---|---|
| Unit | Stok tutarlılık hesabı, hareket işaretleri, manager–repository delegasyonu, kategori silme iş kuralı |
| Validation | 12 create DTO validatorü, zorunlu alanlar, min/max sınırlar, negatif/0 değerler, parola, telefon, HTML/XSS girdisi |
| Repository / Database | Aktif kayıt filtresi, soft-delete, PK sırası, Include, tüm ana ve birleşik anahtarların EF modeli |
| API Integration | Gerçek ASP.NET Core middleware/controller pipeline, CRUD sözleşmesi, 400/401/404 yanıtları, restore girdileri |
| Security | Tüm controllerların authorization sözleşmesi, güvenlik başlıkları, hatada stack trace sızmaması, kullanıcı enumeration kontrolü |
| Performance / Load | 50 eşzamanlı istek ve isteğe bağlı 15 saniye/20 worker sürekli yük senaryosu |

## Gereksinimler

- .NET 8 SDK
- Paketleri ilk kez indirmek için NuGet erişimi
- API'nin normal çalışması için PostgreSQL; standart testlerin veritabanı izole InMemory veritabanıdır ve gerçek veriyi değiştirmez.

## Çalıştırma

Visual Studio Test Explorer'dan tüm testleri çalıştırabilir veya çözüm klasöründe:

```powershell
dotnet restore
dotnet test SalesERP.sln --configuration Release
```

Kod kapsamı raporu:

```powershell
dotnet test SalesERP.Api.Tests/SalesERP.Api.Tests.csproj --collect:"XPlat Code Coverage"
```

Yalnız belirli gruplar:

```powershell
dotnet test SalesERP.Api.Tests/SalesERP.Api.Tests.csproj --filter "FullyQualifiedName~Validation"
dotnet test SalesERP.Api.Tests/SalesERP.Api.Tests.csproj --filter "FullyQualifiedName~Security"
dotnet test SalesERP.Api.Tests/SalesERP.Api.Tests.csproj --filter "Category=Performance"
```

Uzun yük testi varsayılan koşuda bilinçli olarak pas geçer. Açmak için:

```powershell
$env:SALESERP_RUN_LOAD_TESTS="1"
dotnet test SalesERP.Api.Tests/SalesERP.Api.Tests.csproj --filter "Category=Load"
```

Linux/macOS:

```bash
SALESERP_RUN_LOAD_TESTS=1 dotnet test SalesERP.Api.Tests/SalesERP.Api.Tests.csproj --filter "Category=Load"
```

## Önemli not

Performans eşikleri geliştirme makinesindeki entegrasyon pipeline'ı içindir. Canlıya benzer kesin kapasite ölçümü ayrıca staging ortamında, gerçek PostgreSQL ve gerçek ağ topolojisiyle yapılmalıdır. Testler hiçbir canlı veritabanına bağlanmaz ve migration çalıştırmaz.
