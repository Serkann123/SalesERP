# SalesERP API — Entity Test Matrisi

Bu sürüm ilk 80 testin tamamını korur ve entity/iş akışı bazlı testleri ekler.

| Alan | Test edilen başlıklar |
|---|---|
| Category | Create, duplicate aktif, pasif kaydı yeniden açma, trim, read, Gridify filter, update, ilişkili ürün varken pasifleştirme/silme, soft-delete, restore ve restore çakışması |
| Customer | Create, telefon normalizasyonu, duplicate telefon, pasif kaydı yeniden açma, read, update, soft-delete, restore ve telefon çakışması |
| Product | Create/read sözleşmesi, validation, sıralama policy’si, geçersiz update/delete, stoklu ürün iş kuralı, aktif kategoriye bağlı restore |
| ProductEntry | Create/update/reverse için success, validation, not-found ve conflict HTTP eşlemeleri; stok hesaplama ve restore güvenliği |
| Order | Read, geçersiz/missing ID, checkout kullanıcı claim’i, pending oluşturma sonuçları, confirm/cancel/ship/deliver durum sonuçları |
| OrderDetail | Read, geçersiz/missing ID, mapping, validation ve authorization |
| StockMovement | Read, geçersiz/missing ID, mapping, hareket işareti ve stok tutarlılık hesabı |
| Invoice | Create/read/update/soft-delete, validation, parent order zorunlu restore |
| Payment | Create/read/update/soft-delete, validation, aktif invoice zorunlu restore |
| Installment | Create/read/update/soft-delete, 1–120 sınırı, aktif invoice zorunlu restore |
| User | ID, create, Identity duplicate hatası, route/body ID eşleşmesi, claim, update/delete, son admin ve kendi hesabını kapatma conflict’leri, restore aktif rol/duplicate kontrolü |
| Role | Create/update/delete, duplicate Identity hatası, ID eşleşmesi, restore duplicate; permission yönetimi policy standardı |
| RolePermission | Read/update policy matrisi, Admin koruma sözleşmesi ve teknik/gizli permission kuralları |
| Lookup | 11 lookup endpoint’inin hem izinli `200` hem izinsiz `403` dalı |
| Auth/JWT | Login enumeration, refresh geçerli/geçersiz, revoke çağrısı, `401`, rate-limit altyapısı ve güvenlik başlıkları |
| Ortak altyapı | Create/update validatorleri, HTML/XSS, telefon, tarih/trim JSON converter, repository active filter, soft-delete, Include, PK modeli, `401/403/404`, malformed JSON |
| Performance | 50 concurrent request; ortam değişkeniyle 15 saniye/20 worker sürekli yük |

## Çalıştırma

```powershell
dotnet restore
dotnet test SalesERP.sln --configuration Release
```

Visual Studio’da `Test Explorer` → `SalesERP.Api.Tests` → `Run` ile de çalışır.

Uzun yük senaryosu:

```powershell
$env:SALESERP_RUN_LOAD_TESTS="1"
dotnet test SalesERP.Api.Tests/SalesERP.Api.Tests.csproj --filter "Category=Load"
```

Testler uygulamanın gerçek veritabanını kullanmaz. Entegrasyon testleri izole InMemory veritabanında çalışır. PostgreSQL’e özgü `FOR UPDATE`, eşzamanlı transaction ve gerçek sorgu planı davranışlarının kesin testi için ayrıca staging PostgreSQL üzerinde load/transaction testi yapılmalıdır.
