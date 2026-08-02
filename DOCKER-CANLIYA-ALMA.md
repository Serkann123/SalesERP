# SalesERP'yi Docker ile çalıştırma

## 1. Gerekenler

Sunucuda Docker Engine ile Docker Compose eklentisi kurulu olmalıdır. Proje klasöründe aşağıdaki komutları çalıştırın.

## 2. Ortam dosyasını hazırlama

Linux/macOS:

```bash
cp .env.example .env
```

Windows PowerShell:

```powershell
Copy-Item .env.example .env
```

`.env` içindeki `POSTGRES_PASSWORD`, `JWT_SIGNING_KEY` ve `PUBLIC_URL` değerlerini değiştirin. `.env` dosyasını GitHub'a göndermeyin. İlk IP/HTTP denemesinde `COOKIE_SECURE=false` kalabilir; HTTPS alan adını bağladıktan sonra bunu `true` yapın.

Güçlü JWT anahtarı üretmek için Linux'ta:

```bash
openssl rand -base64 64
```

## 3. Başlatma

```bash
docker compose up -d --build
```

İlk açılışta PostgreSQL hazırlanır ve mevcut EF Core migration'ları API tarafından otomatik uygulanır. Uygulamayı `http://SUNUCU_IP:8080` adresinden açın.

## 4. Kontrol komutları

```bash
docker compose ps
docker compose logs -f api ui
```

Çalışan servisleri durdurmak için:

```bash
docker compose down
```

Bu komut verileri silmez. Veritabanı ve yüklenen görseller Docker volume'larında kalır.

## 5. Yeni sürümü yayınlama

Proje dosyalarını güncelledikten sonra:

```bash
docker compose up -d --build
```

## Önemli

- `docker compose down -v` komutu veritabanı ve yüklenen dosya volume'larını siler; yedek almadan kullanmayın.
- Alan adı ve gerçek HTTPS için sunucunun önüne Nginx, Caddy veya hosting panelinizin reverse proxy'sini kurun. `PUBLIC_URL` tam dış adresiniz olmalıdır.
- PostgreSQL portu dışarı açılmadı; yalnızca uygulama ağı içinden erişilebilir.
