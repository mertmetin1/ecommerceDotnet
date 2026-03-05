# DEVOPS.md — CI/CD, Docker, Deployment

## Geliştirme Ortamı (Docker Compose)

Local'de çalışırken tek komutla tüm ortamı ayağa kaldır:

```bash
docker-compose up -d
```

Bu komut şunları başlatır:
- PostgreSQL veritabanı
- Backend API
- pgAdmin (opsiyonel, DB yönetimi için)

### docker-compose.yml Yapısı (Referans)

```yaml
services:
  db:
    image: postgres:16
    environment:
      POSTGRES_DB: ecommerce
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
    ports:
      - "5432:5432"

  api:
    build: ./backend
    ports:
      - "5000:8080"
    depends_on:
      - db
    environment:
      ConnectionStrings__DefaultConnection: "Host=db;Database=ecommerce;..."
```

---

## GitHub Actions CI/CD

Her push'ta otomatik çalışır:

```
Push → GitHub Actions tetiklenir
         ↓
    Build & Test
         ↓
    Docker Image oluştur
         ↓
    Azure'a deploy et
```

### Pipeline Aşamaları

```yaml
# .github/workflows/backend.yml

1. Checkout code
2. Setup .NET 9
3. dotnet restore
4. dotnet build
5. dotnet test
6. Docker image build
7. Azure App Service deploy
```

---

## Azure Deployment

### Backend — Azure App Service

```
Azure App Service (Linux container)
  → Docker image'ı Azure Container Registry'den çeker
  → Otomatik restart, scaling
```

### Frontend — Azure Static Web Apps

```
Azure Static Web Apps
  → React build output'unu host eder
  → CDN ile hızlı
  → Ücretsiz tier yeterli
```

### Veritabanı — Azure Database for PostgreSQL

```
Azure Database for PostgreSQL Flexible Server
  → Managed, backup otomatik
  → SSL zorunlu
```

---

## Environment Variables (Secret Yönetimi)

Asla `.env` dosyasını git'e commit etme!

### Local Geliştirme

```json
// backend/appsettings.Development.json (git'e gitmiyor)
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ecommerce;Username=postgres;Password=postgres"
  },
  "JwtSettings": {
    "SecretKey": "local-secret-key-min-32-chars",
    "Issuer": "ECommerceAPI",
    "Audience": "ECommerceClient",
    "AccessTokenExpiry": 15,
    "RefreshTokenExpiry": 7
  }
}
```

### Production

Azure App Service → Configuration → Application Settings'e ekle:
```
ConnectionStrings__DefaultConnection = "..."
JwtSettings__SecretKey = "..."
```

---

## .gitignore — Kritik

Şunların git'e gitmediğinden emin ol:

```gitignore
# Backend
**/appsettings.Development.json
**/appsettings.Production.json
**/bin/
**/obj/

# Frontend
node_modules/
dist/
.env
.env.local

# Docker
.dockerignore

# IDE
.vscode/settings.json
```

---

## Migration Komutları (EF Core)

```bash
# Yeni migration oluştur
dotnet ef migrations add InitialCreate --project ECommerce.Infrastructure --startup-project ECommerce.API

# Veritabanına uygula
dotnet ef database update --project ECommerce.Infrastructure --startup-project ECommerce.API

# Son migration'ı geri al
dotnet ef migrations remove --project ECommerce.Infrastructure --startup-project ECommerce.API
```

---

## Monitoring

### Local
- Swagger UI: `http://localhost:5000/swagger`
- Serilog konsol çıktısı

### Production (Azure)
- Azure Application Insights (hata ve performans izleme)
- Azure Monitor (altyapı metrikleri)

---

## Checklist — Production'a Geçmeden Önce

- [ ] JWT secret key güçlü ve rastgele (min 32 karakter)
- [ ] HTTPS zorunlu
- [ ] CORS sadece frontend domain'ine açık
- [ ] Swagger production'da kapalı
- [ ] Tüm connection string'ler environment variable'dan geliyor
- [ ] Rate limiting aktif
- [ ] Error detayları production'da kullanıcıya dönmüyor
