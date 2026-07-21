# Stok ve sipariş akışı

## Uygulama sırası

1. Veritabanı bağlantı ayarlarını kontrol edin.
2. `dotnet ef database update --project SalesERP.DataAccess --startup-project SalesERP.Api` komutuyla `20260721190000_ImplementInventoryWorkflow` migration'ını uygulayın.
3. `dotnet build SalesERP.sln` komutunu çalıştırın.
4. `dotnet test SalesERP.InventoryTests/SalesERP.InventoryTests.csproj` komutunu çalıştırın.
5. Yetkili kullanıcıyla `GET /api/Inventory/consistency` çağrısını yapın. `isConsistent: true` beklenir.

## İş kuralları

- Yeni ürün stoğu `0` başlar; ürün oluşturma/güncelleme ekranından stok değiştirilemez.
- Stok yalnızca stok kabulü, stok kabul düzeltmesi, sipariş onayı ve sipariş iptaliyle değişir.
- FieldSales sepeti `Pending` sipariş oluşturur. Fiyat ve toplamlar API'de güncel ürün fiyatıyla yeniden hesaplanır.
- `Pending -> Confirmed` geçişinde stok atomik olarak kontrol edilip düşülür.
- `Confirmed -> Cancelled` geçişinde stok geri eklenir.
- `Confirmed -> Shipped -> Delivered` durum akışı uygulanır; kargoya verilmiş/teslim edilmiş sipariş iptal edilemez.
- Stok hareketleri ve sipariş detayları yalnızca okunabilir; doğrudan create/update/delete endpointleri yoktur.
- Stok kabul güncelleme/geri alma işlemleri ve sipariş durum geçişleri transaction ile çalışır. Koşullu SQL güncellemeleri aynı stoğun eş zamanlı isteklerle eksiye düşmesini engeller.

## Tutarlılık kontrolü

`Product.StockQuantity`, aktif stok hareketlerinin işaretli toplamıyla karşılaştırılır:

- Artış: `OpeningBalance`, `StockEntry`, `StockEntryCorrectionIncrease`, `SaleCancellation`
- Azalış: `StockEntryCorrectionDecrease`, `Sale`

Tutarsız ürünler `GET /api/Inventory/consistency` sonucundaki `inconsistencies` alanında listelenir.
