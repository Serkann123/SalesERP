# SalesERP gerçek PostgreSQL/Docker testleri

`SalesERP.Api.Tests/PostgreSql` klasöründeki testler EF Core InMemory kullanmaz. Her test çalıştırmasında Docker üzerinde geçici bir `postgres:16-alpine` container'ı açar, projenin gerçek migration'larını uygular ve API'yi gerçek JWT + PostgreSQL ile çalıştırır. Normal geliştirme/üretim veritabanına bağlanmaz.

## Gerekenler

- Docker Desktop açık olmalı.
- .NET 8 SDK kurulu olmalı.
- İlk çalıştırmada NuGet ve PostgreSQL image indirmesi için internet bulunmalı.

## Visual Studio

1. Docker Desktop'ı açıp tamamen başlamasını bekleyin.
2. Solution'a sağ tıklayıp **Restore NuGet Packages** seçin.
3. **Test > Test Explorer** penceresini açın.
4. Arama kutusuna `PostgreSql` yazıp gerçek DB testlerini ayrı çalıştırabilir veya **Run All Tests** ile bütün testleri çalıştırabilirsiniz.

## Terminal

Tüm testler:

```powershell
dotnet test SalesERP.sln --configuration Release
```

Yalnızca gerçek PostgreSQL testleri:

```powershell
dotnet test SalesERP.Api.Tests/SalesERP.Api.Tests.csproj --configuration Release --filter "FullyQualifiedName~PostgreSql"
```

## Kapsam

- Migration ve gerçek PostgreSQL şeması
- Foreign key ve birleşik primary key kısıtları
- Category, Customer, Product, Invoice, Payment ve Installment CRUD/soft-delete
- Gridify contains, sıralama, pagination, Türkçe/özel karakter ve geçersiz sorgular
- Gerçek Identity login, imzalı JWT, pasif kullanıcı ve değiştirilmiş token
- Hash'li refresh token, rotation, tekrar kullanım ailesi iptali ve revoke
- Gerçek RolePermission tablolarından 403/200 yetki değişimi
- Login rate limit ve kullanıcı adına göre partition
- Stok kabul, miktar düzeltme, `FOR UPDATE`, geri alma ve rollback
- Pending/Confirmed/Cancelled/Shipped/Delivered sipariş akışları
- Aynı siparişin eş zamanlı onayı ve son stok için yarış
- StockMovement tutarlılığı
- Restore listeleme, çakışma ve bağlı üst kayıt kontrolleri
- 11 lookup endpoint'i ve JWT'siz 401 matrisi

Container test sonunda otomatik kaldırılır. Test yarıda kesilirse Docker Desktop içinden `saleserp_tests` isimli geçici container güvenle silinebilir.
