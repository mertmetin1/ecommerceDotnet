# RISKS.md — Riskler, Püf Noktalar, Dikkat Edilecekler

## Güvenlik Riskleri

### 1. JWT Secret Key
**Risk:** Zayıf veya tahmin edilebilir secret key
**Çözüm:** Min 32 karakter, rastgele üretilmiş
```bash
# Güçlü key üret
openssl rand -base64 64
```

### 2. Şifre Hash'leme
**Risk:** Şifreleri düz metin saklamak
**Çözüm:** BCrypt kullan, minimum cost factor 12
```csharp
BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
```

### 3. SQL Injection
**Risk:** Ham SQL sorgusu
**Çözüm:** EF Core parametreli sorgular kullan, FromSqlRaw'dan kaçın
```csharp
// YANLIŞ
_context.Products.FromSqlRaw($"SELECT * WHERE name = '{name}'");

// DOĞRU
_context.Products.Where(p => p.Name == name);
```

### 4. CORS Açığı
**Risk:** Tüm origin'lere izin vermek
**Çözüm:** Sadece frontend URL'ine izin ver
```csharp
// YANLIŞ
builder.Services.AddCors(o => o.AddPolicy("All", b => b.AllowAnyOrigin()));

// DOĞRU
builder.Services.AddCors(o => o.AddPolicy("Frontend", b =>
    b.WithOrigins("http://localhost:5173").AllowAnyMethod().AllowAnyHeader()));
```

### 5. Sensitive Data API'de
**Risk:** User entity'sini direkt dönmek (passwordHash açığa çıkar)
**Çözüm:** Her zaman DTO döndür, passwordHash asla DTO'ya ekleme

---

## Mimari Riskler

### 6. Katman İhlali
**Risk:** API katmanından doğrudan DbContext kullanmak
**Çözüm:** API → Application → Infrastructure sırasını kır

### 7. Fat Controller
**Risk:** Tüm iş mantığını controller'a yazmak
**Çözüm:** Controller sadece HTTP işlemi yapsın, logic handler'da

```csharp
// YANLIŞ - Fat Controller
[HttpPost]
public async Task<IActionResult> CreateProduct(CreateProductDto dto)
{
    var product = new Product { ... };
    // 50 satır iş mantığı...
    await _context.SaveChangesAsync();
    return Ok();
}

// DOĞRU - Sadece MediatR'a delege et
[HttpPost]
public async Task<IActionResult> CreateProduct(CreateProductCommand command)
{
    var result = await _mediator.Send(command);
    return CreatedAtAction(nameof(GetProduct), new { id = result.Id }, result);
}
```

### 8. N+1 Query Problemi
**Risk:** Döngü içinde DB sorgusu
**Çözüm:** Include ile eager loading kullan

```csharp
// YANLIŞ - Her product için ayrı category sorgusu (N+1)
var products = await _context.Products.ToListAsync();
foreach (var p in products) { var cat = p.Category; } // N sorgu!

// DOĞRU - Tek sorgu
var products = await _context.Products.Include(p => p.Category).ToListAsync();
```

---

## .NET'e Geçiş Riskleri (Python'dan Gelenler İçin)

### 9. async/await Karıştırma
**Risk:** Async metot içinde .Result veya .Wait() kullanmak → Deadlock!

```csharp
// YANLIŞ - Deadlock riski
var product = _repository.GetProductAsync(id).Result;

// DOĞRU
var product = await _repository.GetProductAsync(id);
```

### 10. Dependency Injection Scope
**Risk:** Yanlış lifetime ile servisi kaydetmek

```csharp
// Kural:
builder.Services.AddScoped<IProductRepository, ProductRepository>();   // İstek bazlı (genellikle bu)
builder.Services.AddSingleton<ICacheService, CacheService>();          // Uygulama boyunca tek
builder.Services.AddTransient<IEmailService, EmailService>();          // Her injection'da yeni
```

### 11. Migration Unutmak
**Risk:** Entity değiştirip migration oluşturmayı unutmak
**Çözüm:** Her entity değişikliğinde migration oluştur

```bash
dotnet ef migrations add <anlamlı-isim>
dotnet ef database update
```

---

## Frontend Riskleri

### 12. Token Güvenli Saklama
**Risk:** LocalStorage'da token saklamak (XSS açığı)
**Çözüm:**
- Access token: Memory'de (Zustand store)
- Refresh token: HttpOnly Cookie (backend set etmeli)

### 13. Race Condition
**Risk:** Birden fazla eş zamanlı API çağrısı
**Çözüm:** React Query'nin cache ve deduplication özelliğini kullan

### 14. Infinite Re-render
**Risk:** useEffect dependency array'i yanlış kullanmak
**Çözüm:** React Query kullan, manuel useEffect'i minimize et

---

## Geliştirme Süreci Riskleri

### 15. Scope Creep
**Risk:** "Şunu da ekleyeyim" diye genişletmek
**Çözüm:** P1 özelliklerini bitir, sonra P2'ye geç

### 16. Git'e Sır Commit Etmek
**Risk:** appsettings.json veya .env git'e gitmek
**Çözüm:** .gitignore'u projeyi başlatmadan önce ayarla

### 17. Test Yazmayı Ertelemek
**Risk:** "Sonra yazarım" diyip hiç yazmamak
**Çözüm:** En azından kritik handler'lar için unit test yaz

---

## Püf Noktalar

**EF Core:**
- AsNoTracking() kullan okuma sorgularında → daha hızlı
- Migration'ları anlamlı isimle oluştur (AddProductTable değil InitialCreate)

**JWT:**
- Access token kısa tut (15 dk), refresh token uzun (7 gün)
- Refresh token'ı veritabanında sakla → invalidate edebilelim

**API Tasarımı:**
- Endpoint'leri versiyonla: /api/v1/products
- Pagination olmadan liste döndürme
- HTTP status code'ları doğru kullan (201 Create, 204 NoContent, 404 NotFound)

**Performans:**
- Büyük listelerde Select() ile sadece gerekli kolonları çek
- Index'leri ekle: Email, CategoryId, UserId gibi foreign key'ler
