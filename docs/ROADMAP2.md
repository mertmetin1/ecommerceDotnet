# ROADMAP2.md — Production-Ready Devam Rehberi

Bu doküman `ROADMAP.md` tamamlandıktan sonra gelir.
Amaç: projeyi **işe girişte güçlü gösterecek** seviyeden, **production-ready** seviyeye taşımak.

Bu kez odak:
- Performans
- Ölçeklenebilirlik
- Dayanıklılık
- Gözlemlenebilirlik
- Güvenlik
- Test kalitesi

> Elle yazacaksın. Her adımda önce küçük uygula, sonra test et, sonra commit at.

---

# BÖLÜM 4 — PERFORMANCE & SCALING

## ADIM 21 — Redis Cache (Ürün/Kategori + Token/Session Stratejisi)

### 21.1 — Redis'i compose'a ekle

`docker-compose.yml` içine ekle:

```yaml
  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
```

API için env ekle:

```yaml
  api:
    environment:
      Redis__ConnectionString: "redis:6379"
```

(Neden: DB’ye her istekte gitmek yerine sıcak veriyi RAM’den alırsın.)

### 21.2 — API tarafında Redis bağlantısı

API projesine paket:

```bash
dotnet add ECommerce.API package Microsoft.Extensions.Caching.StackExchangeRedis
```

`Program.cs`:

```csharp
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:ConnectionString"] ?? "localhost:6379";
    options.InstanceName = "ecommerce:";
});
```

### 21.3 — Cache servis katmanı

`Application/Interfaces/ICacheService.cs`:

```csharp
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan ttl);
    Task RemoveAsync(string key);
}
```

`Infrastructure/Services/RedisCacheService.cs` içinde `IDistributedCache` + `System.Text.Json` ile implement et.

### 21.4 — Query tarafında cache kullan

Önce şuralarda uygula:
- `GetProductsQueryHandler`
- `GetCategoriesQueryHandler`

Örnek akış:
1. Cache key üret (`products:{page}:{pageSize}:{search}...`)
2. Cache var mı bak
3. Varsa dön
4. Yoksa DB’den al, cache’e set et, dön

### 21.5 — Invalidation stratejisi

Aşağıdaki command handler’larda cache temizle:
- `Create/Update/DeleteProduct`
- `Create/Update/DeleteCategory`

Basit başlangıç: ilgili pattern’e göre key sil.
İleri seviye: tag/prefix ile toplu invalidation.

### 21.6 — Token/session için Redis

Refresh token’ı DB + Redis hibrit tutabilirsin:
- Redis key: `refresh:{userId}:{tokenId}`
- TTL: refresh expiry kadar
- Logout/rotation’da key sil

(Neden: revoke/rotation kontrolü hızlı olur.)

Commit:

```bash
git commit -m "feat: add redis cache and cache invalidation"
```

---

## ADIM 22 — Queue + Async İşler (RabbitMQ ile)

### 22.1 — RabbitMQ ekle

`docker-compose.yml`:

```yaml
  rabbitmq:
    image: rabbitmq:3-management
    ports:
      - "5672:5672"
      - "15672:15672"
```

Panel: `http://localhost:15672` (`guest/guest`)

### 22.2 — Paket ve temel publisher

```bash
dotnet add ECommerce.Infrastructure package RabbitMQ.Client
```

`IEventBus` interface + `RabbitMqEventBus` implement et.

### 22.3 — Sipariş sonrası async event

`CreateOrderCommandHandler` içinde sync e-mail veya ağır işi yapma.
Onun yerine publish et:
- Event: `OrderCreatedEvent`
- Payload: `OrderId`, `UserId`, `TotalAmount`, `CreatedAt`

### 22.4 — Consumer (BackgroundService)

`Infrastructure/Services/OrderCreatedConsumer.cs` yaz.
Bu servis:
- kuyruğu dinler
- log/audit yazar
- (ileride mail/sms/fatura üretimi)

`Program.cs`:

```csharp
builder.Services.AddHostedService<OrderCreatedConsumer>();
```

### 22.5 — Outbox pattern (önerilen)

Production’da event kaybını önlemek için:
- DB’de `OutboxMessages` tablosu
- Transaction içinde hem order hem outbox yaz
- Background worker outbox’tan publish eder

Commit:

```bash
git commit -m "feat: add rabbitmq async order events"
```

---

## ADIM 23 — DB Optimizasyonu

### 23.1 — Index planı

Ek index önerileri:
- `Products(Name)` (search)
- `Products(CategoryId, Price)` (filter/sort)
- `Orders(UserId, CreatedAt)`
- `OrderItems(OrderId)`
- `CartItems(CartId, ProductId)` unique

`OnModelCreating` örnek:

```csharp
modelBuilder.Entity<Product>()
    .HasIndex(p => p.Name);

modelBuilder.Entity<CartItem>()
    .HasIndex(ci => new { ci.CartId, ci.ProductId })
    .IsUnique();
```

Migration al, uygula.

### 23.2 — Sorgu iyileştirme

- Gereksiz `Include` kaldır
- Read-only query’de `AsNoTracking()` kullan
- Büyük listelerde projection kullan (`Select`)

### 23.3 — DbContext pooling

`Program.cs`:

```csharp
builder.Services.AddDbContextPool<AppDbContext>(options =>
    options.UseNpgsql(connString));
```

### 23.4 — Connection pool tuning

Connection string’e ek:

```text
Maximum Pool Size=200;Minimum Pool Size=10;Timeout=15;
```

(Ortamına göre ayarla; körlemesine 200 verme.)

### 23.5 — Read replica (ileri)

Read query’leri replica’ya yönlendirecek `IReadDbContext` stratejisi kur.
Başlangıçta şart değil; ama mülakatta güçlü konu.

Commit:

```bash
git commit -m "perf: optimize database indexes and query patterns"
```

---

# BÖLÜM 5 — RESILIENCE & RELIABILITY

## ADIM 24 — Rate Limiting + Idempotency + Retry/Circuit Breaker

### 24.1 — Rate limiting

`Program.cs`:

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("api", o =>
    {
        o.PermitLimit = 100;
        o.Window = TimeSpan.FromMinutes(1);
        o.QueueLimit = 20;
    });
});

app.UseRateLimiter();
```

Kritik endpoint’lere policy uygula.

### 24.2 — Idempotency (özellikle POST /orders)

- Header: `Idempotency-Key`
- DB tablosu: key + response + status + expiry
- Aynı key gelirse aynı response’u dön

(Neden: client retry’de çift sipariş oluşmasın.)

### 24.3 — Retry + Circuit breaker

External HTTP servisler için `Polly` kullan:

```bash
dotnet add ECommerce.Infrastructure package Polly.Extensions.Http
```

- 3 retry (exponential backoff)
- 30sn circuit open
- timeout policy

Commit:

```bash
git commit -m "feat: add rate limiting idempotency and resilience policies"
```

---

# BÖLÜM 6 — OBSERVABILITY

## ADIM 25 — Log + Metrics + Tracing + Alerting

### 25.1 — Structured logging

Serilog’u JSON formatlı kullan:
- `RequestId`, `UserId`, `Path`, `ElapsedMs`, `StatusCode`

Correlation ID middleware ekle.

### 25.2 — OpenTelemetry

Paketler:

```bash
dotnet add ECommerce.API package OpenTelemetry.Extensions.Hosting
dotnet add ECommerce.API package OpenTelemetry.Instrumentation.AspNetCore
dotnet add ECommerce.API package OpenTelemetry.Instrumentation.Http
dotnet add ECommerce.API package OpenTelemetry.Instrumentation.Runtime
dotnet add ECommerce.API package OpenTelemetry.Exporter.Prometheus.AspNetCore
dotnet add ECommerce.API package OpenTelemetry.Exporter.OpenTelemetryProtocol
```

- Trace exporter: Jaeger/OTLP
- Metric exporter: Prometheus

### 25.3 — Health checks

```csharp
builder.Services.AddHealthChecks()
    .AddNpgSql(connString)
    .AddRedis(redisConn)
    .AddRabbitMQ(rabbitConn);

app.MapHealthChecks("/health");
```

### 25.4 — Alerting

Minimum alarm seti:
- 5xx oranı > %2
- p95 latency > 800ms
- DB bağlantı hatası
- Queue birikimi > threshold

Commit:

```bash
git commit -m "chore: add telemetry health checks and observability"
```

---

# BÖLÜM 7 — TEST KALİTESİ

## ADIM 26 — Unit + Integration + Load Test

### 26.1 — Unit test (Application)

Proje ekle:

```bash
dotnet new xunit -n ECommerce.Application.Tests
```

Paketler:

```bash
dotnet add ECommerce.Application.Tests package Moq
dotnet add ECommerce.Application.Tests package FluentAssertions
```

Testle:
- `CreateOrderCommandHandler`
- `AddToCartCommandHandler`
- `LoginCommandHandler`

### 26.2 — Integration test (API)

`WebApplicationFactory` + `Testcontainers` (Postgres/Redis/Rabbit) kullan.
Gerçek endpoint akışı test et:
- register/login
- add cart
- create order
- update status

### 26.3 — Load test (k6)

`tests/load/orders.js` örnek:
- 50 VU, 2 dakika
- checkout endpoint
- hedef: hata oranı < %1

### 26.4 — Coverage threshold

CI’da minimum coverage koy (örn %70).

Commit:

```bash
git commit -m "test: add unit integration and load tests"
```

---

# BÖLÜM 8 — SECURITY HARDENING

## ADIM 27 — Token Güvenliği + Secret Yönetimi + Prod Konfig

### 27.1 — Refresh token rotation + reuse detection

Akış:
1. Refresh çağrısı gelince eski token invalid
2. Yeni refresh token üret
3. Eski token tekrar kullanılırsa tüm session revoke

### 27.2 — Secret yönetimi

Dev:

```bash
dotnet user-secrets init --project backend/ECommerce.API
dotnet user-secrets set "JwtSettings:SecretKey" "..."
```

Prod:
- Azure Key Vault / AWS Secrets Manager / Vault
- `appsettings.json` içinde gerçek secret tutma

### 27.3 — CORS prod ayarı

Dev’de geniş olabilir, prod’da sadece gerçek frontend domain’i izinli olsun.

### 27.4 — Security headers

Eklenmesi gerekenler:
- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `Referrer-Policy`
- `Content-Security-Policy` (frontend tarafı da dahil)

### 27.5 — Auth sertleştirme

- Brute force koruması (login throttle)
- Hesap kilitleme (geçici)
- Audit log (login başarısız/başarılı)

### 27.6 — Dependency ve image scan

- .NET `dotnet list package --vulnerable`
- Docker image scan (`trivy`)
- CI’da zorunlu quality gate

Commit:

```bash
git commit -m "security: harden auth secret management and headers"
```

---

# BÖLÜM 9 — DEPLOYMENT OLGUNLUĞU

## ADIM 28 — Deployment Stratejisi (Opsiyonel ama güçlü)

- Blue/Green veya Canary deployment
- Zero-downtime migration stratejisi
- Rollback planı
- Environment bazlı config (`appsettings.Production.json`)
- Horizontal autoscaling (CPU + RPS bazlı)

Commit:

```bash
git commit -m "devops: add deployment strategy and rollback plan"
```

---

# SON KONTROL — PRODUCTION READINESS CHECKLIST

## Performans
- [ ] Redis cache aktif
- [ ] Cache invalidation stratejisi var
- [ ] Kritik query’ler optimize
- [ ] DB index planı uygulandı

## Ölçeklenebilirlik
- [ ] RabbitMQ event akışı çalışıyor
- [ ] Outbox pattern (en az temel) var
- [ ] Rate limit aktif
- [ ] Idempotency order endpoint’te aktif

## Gözlemlenebilirlik
- [ ] Structured log + correlation id
- [ ] Metrics + tracing dashboard
- [ ] Health checks + alertler

## Kalite
- [ ] Unit testler
- [ ] Integration testler
- [ ] Load test raporu
- [ ] CI coverage threshold

## Güvenlik
- [ ] Refresh token rotation
- [ ] Secrets manager entegrasyonu
- [ ] Prod CORS/safety headers
- [ ] Dependency & image vulnerability scan

---

# ÇALIŞMA TAVSİYESİ (2 Haftalık Sprint)

## Hafta 1
- Gün 1-2: Redis cache
- Gün 3-4: RabbitMQ + async event
- Gün 5: DB index + query tuning

## Hafta 2
- Gün 1: Rate limit + idempotency
- Gün 2: Retry/circuit breaker
- Gün 3: Observability
- Gün 4: Test kapsamı
- Gün 5: Security hardening + demo hazırlığı

---

# MÜLAKATTA NASIL ANLATACAKSIN?

Kısa anlatım şablonu:
1. "Clean Architecture + CQRS ile domain ayrımını kurdum."
2. "Read-heavy endpoint’leri Redis ile hızlandırdım, invalidation stratejisi ekledim."
3. "Sipariş sonrası süreçleri RabbitMQ ile async hale getirdim."
4. "Rate limiting, idempotency ve retry/circuit breaker ile dayanıklılık kattım."
5. "OpenTelemetry + health checks + CI test pipeline ile production gözlemlenebilirliğini tamamladım."

Bu cümleleri somut metrikle desteklersen (örn p95 latency önce/sonra) çok güçlü görünürsün.
