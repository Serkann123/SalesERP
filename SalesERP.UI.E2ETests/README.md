# SalesERP UI canlı E2E testleri

Bu proje Docker üzerinde geçici PostgreSQL veritabanı açar, migrationları uygular, gerçek API ve UI uygulamalarını boş portlarda başlatır ve Chromium ile kullanıcı davranışlarını test eder.

## Visual Studio ile çalıştırma

1. Docker Desktop açık ve Engine running olmalıdır.
2. Solution bir kez Build > Rebuild Solution ile derlenmelidir.
3. Test Explorer aramasına `SalesERP.UI.E2ETests` yazılmalıdır.
4. Görünen gruba sağ tıklanıp Run seçilmelidir.

Chromium ilk çalıştırmada test altyapısı tarafından otomatik indirilir. Test tamamlanınca API/UI süreçleri ve PostgreSQL containerı otomatik kapatılır.

Tarayıcının yaptığı işlemleri ekranda izlemek için Visual Studio'yu şu ortam değişkeniyle başlatın:

```text
SALESERP_UI_HEADED=1
```

PowerShell örneği:

```powershell
$env:SALESERP_UI_HEADED="1"
devenv .\SalesERP.sln
```

## Kapsam

- Gerçek login/logout, CSRF ve returnUrl
- Admin liste, create ve update sayfalarının tamamı
- Hashli güncelleme/permission bağlantıları
- Category tam UI CRUD
- AJAX arama, filtre, pagination altyapısı
- Açıklama genişletme, modal, toast, sidebar ve tema JavaScriptleri
- FieldSales müşteri, katalog, ürün modalı, sepet ve sipariş ekranı
- Mobil/masaüstü telefon davranışı
- Dark/light tema kalıcılığı
- Responsive yatay taşma kontrolleri
- Yerel CSS/JS/görsel istek hataları ve JavaScript console/page error kontrolleri
- Temel erişilebilirlik kontrolleri
