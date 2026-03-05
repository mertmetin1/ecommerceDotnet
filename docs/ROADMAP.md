# ROADMAP.md — Elle Yazarak Geliştirme Rehberi

Elle yazacaksın. Her satırı anlayarak yaz, kopyala yapıştır yapma.
Parantez içleri "neden böyle" sorusunu cevaplar.
→ işareti "bunu yap" demek.

---

# TEMEL KAVRAMLAR — Başlamadan Önce Oku

---

## .NET Nedir?

Microsoft'un geliştirme platformu. Python gibi bir dil değil, üzerine dil yazılan altyapı.
C# bu platform üzerinde çalışan dil. Sen C# yazacaksın, .NET çalıştıracak.

## NuGet Nedir?

Python'daki `pip`'in karşılığı. Paket yöneticisi.
`dotnet add package MediatR` = `pip install mediatR`
Paketler `.csproj` dosyasına kaydedilir. `requirements.txt` gibi.

## venv Gerekli mi?

**Hayır.** .NET'te venv yok, gerek de yok.
Her `.csproj` zaten izole bağımlılık listesi tutar.
`dotnet restore` paketi otomatik indirir, sanal ortam kurmana gerek yok.

## Solution (.sln) Nedir?

Birden fazla projeyi bir arada tutan üst dosya.
Tek bir `ECommerce.sln` var, içinde 4 proje var.
VS Code bunu açınca tümünü görürsün.

## classlib vs webapi Nedir?

`dotnet new webapi` = HTTP isteklerini dinleyen proje (çalıştırılabilir)
`dotnet new classlib` = Kütüphane. Kendi başına çalışmaz, başka proje tarafından kullanılır.
Domain, Application, Infrastructure = classlib (bağımsız, test edilebilir)
API = webapi (uygulamayı ayağa kaldıran)

## Entity Framework Core (EF Core) Nedir?

Python'daki Django ORM veya SQLAlchemy'nin karşılığı.
C# sınıflarından otomatik SQL ve tablo oluşturur.
Sen C# yaz, o veritabanıyla konuşur.

```
Python Django:   class Product(models.Model): ...
.NET EF Core:    public class Product : BaseEntity { ... }
```

Migration = Django'daki `makemigrations` + `migrate` mantığı.

## Migration Nedir?

Entity sınıfın değiştiğinde veritabanı şemasını güncelleyen sistem.
```
dotnet ef migrations add AdıKoy  →  django makemigrations
dotnet ef database update        →  django migrate
```

## MediatR Nedir?

Katmanlar arası haberleşme aracı. CQRS pattern'ini uygular.
Controller direkt service'i çağırmak yerine MediatR'a "şunu yap" der.
MediatR doğru Handler'ı bulup çalıştırır.

```
Controller → _mediator.Send(new CreateProductCommand()) → Handler → Repository → DB
```

Neden? Her işlem kendi izole Handler'ında. Test etmesi kolay, bağımlılık az.

## CQRS Nedir?

Command Query Responsibility Segregation.
Okuma (Query) ve yazma (Command) işlemlerini ayır demek.

```
Command = Veri değiştirir: CreateProduct, UpdateProduct, DeleteProduct
Query   = Veri okur:       GetProducts, GetProductById
```

## FluentValidation Nedir?

Pydantic'in karşılığı. Request validation için.
```
Python Pydantic:     class ProductSchema(BaseModel): price: float = Field(gt=0)
FluentValidation:    RuleFor(x => x.Price).GreaterThan(0);
```

## AutoMapper Nedir?

Entity → DTO dönüşümünü otomatikleştirir.
Her alanı elle kopyalamak yerine: `CreateMap<Product, ProductDto>()` yaz, o halleder.

## DTO (Data Transfer Object) Nedir?

Entity'yi direkt dönme. PasswordHash, hassas veriler açığa çıkar.
DTO = Kullanıcıya göndereceğin temiz veri şablonu.

```
Entity (DB'deki):  User { Id, Email, PasswordHash, RefreshToken... }
DTO (API'den dönen): UserDto { Id, Email, FirstName, LastName }
```

## Dependency Injection (DI) Nedir?

Sınıflar birbirini `new` ile oluşturmaz, framework oluşturup verir.
`Program.cs`'te `builder.Services.AddScoped<IProductRepository, ProductRepository>()` yazarsın.
Sonra `ProductService` sınıfına constructor'da `IProductRepository` istersin, framework verir.

```
Scoped    = Her HTTP isteğinde bir tane oluştur (genellikle bu)
Singleton = Uygulama boyunca tek bir tane
Transient = Her injection'da yeni bir tane
```

## Clean Architecture Katmanları Ne İşe Yarar?

```
Domain          → Entity'ler. Hiçbir şeye bağımlı değil. Saf C#.
Application     → İş mantığı. Sadece Domain'i bilir. DB'den habersiz.
Infrastructure  → DB, JWT, dış servisler. Application'ı implement eder.
API             → HTTP. Controller'lar. Application'a komut verir.
```

Neden? DB değişirse sadece Infrastructure değişir. İş mantığı dokunulmaz kalır.

## Klasörler Ne İşe Yarar?

```
Entities/       → Veritabanı tablo şablonları (Django models.py gibi)
Enums/          → Sabit değer listeleri (OrderStatus: Pending, Shipped...)
Interfaces/     → Sözleşmeler. "Bu sınıf şu metodları içermeli" kuralı.
Repositories/   → Veritabanı işlemleri (Django'da ORM kullanımı)
Features/       → Her özellik kendi klasöründe (Auth, Products, Cart...)
Commands/       → Veri değiştiren işlemler
Queries/        → Veri okuyan işlemler
DTOs/           → API'den gelen/giden veri şablonları
Validators/     → FluentValidation kuralları
Behaviors/      → MediatR pipeline. Her command'dan önce çalışır.
Middleware/     → Her HTTP isteğinden önce/sonra çalışan kod (hata yakalama)
Extensions/     → Program.cs'i temiz tutmak için servis kayıtlarını grupla
```

---

# BÖLÜM 0 — HAZIRLIK

---

## ADIM 0.1 — Terminali Aç, Klasörü Hazırla

→ VS Code aç
→ Terminal aç (Ctrl + `)
→ Şunu çalıştır:

```
cd D:/projects/ecommerce
```

---

## ADIM 0.2 — Git Başlat

```
git init
git add .gitignore README.md
git commit -m "chore: project setup"
```

Her özelliği bitirince commit atacaksın. Commit mesajı formatı:
- `feat:` yeni özellik
- `fix:` hata düzeltme
- `chore:` yapılandırma, paket vb.

---

# BÖLÜM 1 — BACKEND

---

## ADIM 1 — Solution Kur

### 1.1 — backend klasörüne gir

```
cd D:/projects/ecommerce/backend
```

### 1.2 — Solution ve 4 proje oluştur

Her komutu ayrı ayrı çalıştır, ne yaptığını izle:

```
dotnet new sln -n ECommerce
```
(Solution = projeleri bir arada tutan üst yapı, Django'daki ana klasör gibi)

```
dotnet new webapi -n ECommerce.API
```
(HTTP isteklerini karşılayan katman. Django'daki urls.py + views.py gibi)

```
dotnet new classlib -n ECommerce.Application
```
(İş mantığı katmanı. Django'daki services.py gibi)

```
dotnet new classlib -n ECommerce.Domain
```
(Entity'ler. Django'daki models.py gibi ama saf C#, DB'den habersiz)

```
dotnet new classlib -n ECommerce.Infrastructure
```
(DB, dış servisler. Django'daki ORM kullanımı burada)

### 1.3 — Projeleri solution'a bağla

```
dotnet sln add ECommerce.API/ECommerce.API.csproj
dotnet sln add ECommerce.Application/ECommerce.Application.csproj
dotnet sln add ECommerce.Domain/ECommerce.Domain.csproj
dotnet sln add ECommerce.Infrastructure/ECommerce.Infrastructure.csproj
```

### 1.4 — Katmanlar arası referansları kur

(Hangi katman kimi görebilir kuralı)

```
dotnet add ECommerce.API/ECommerce.API.csproj reference ECommerce.Application/ECommerce.Application.csproj
dotnet add ECommerce.API/ECommerce.API.csproj reference ECommerce.Infrastructure/ECommerce.Infrastructure.csproj
dotnet add ECommerce.Application/ECommerce.Application.csproj reference ECommerce.Domain/ECommerce.Domain.csproj
dotnet add ECommerce.Infrastructure/ECommerce.Infrastructure.csproj reference ECommerce.Application/ECommerce.Application.csproj
dotnet add ECommerce.Infrastructure/ECommerce.Infrastructure.csproj reference ECommerce.Domain/ECommerce.Domain.csproj
```

### 1.5 — NuGet paketlerini kur

```
dotnet add ECommerce.Application package MediatR
dotnet add ECommerce.Application package FluentValidation
dotnet add ECommerce.Application package AutoMapper

dotnet add ECommerce.Infrastructure package Microsoft.EntityFrameworkCore
dotnet add ECommerce.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add ECommerce.Infrastructure package Microsoft.EntityFrameworkCore.Design
dotnet add ECommerce.Infrastructure package BCrypt.Net-Next

dotnet add ECommerce.API package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add ECommerce.API package Swashbuckle.AspNetCore
dotnet add ECommerce.API package Serilog.AspNetCore
dotnet add ECommerce.API package Serilog.Sinks.Console
dotnet add ECommerce.API package MediatR
dotnet add ECommerce.API package FluentValidation.AspNetCore
dotnet add ECommerce.API package AutoMapper
dotnet add ECommerce.API package Microsoft.EntityFrameworkCore.Design
```

### 1.6 — Build test

```
dotnet build
```

Hata yoksa devam et. Hata varsa oku, çöz.

### 1.7 — VS Code'da aç

```
code .
```

Sol panelde 4 klasör görüyor olmalısın.

### 1.8 — Klasör yapısını oluştur

Her klasörü VS Code'da sağ tık → New Folder ile oluştur:

```
ECommerce.Domain/
  Entities/
  Enums/

ECommerce.Application/
  Features/
    Auth/
      Commands/
      DTOs/
      Validators/
    Products/
      Commands/
      Queries/
      DTOs/
      Validators/
    Categories/
      Commands/
      Queries/
      DTOs/
    Cart/
      Commands/
      Queries/
      DTOs/
    Orders/
      Commands/
      Queries/
      DTOs/
  Interfaces/
  Mappings/
  Behaviors/
  Common/
    Exceptions/

ECommerce.Infrastructure/
  Data/
  Repositories/
  Services/

ECommerce.API/
  Controllers/
  Middleware/
  Extensions/
```

---

## ADIM 2 — Domain Entity'leri Yaz

(Önce entity'ler, sonra DB. Sebebi: entity'ler saf C#, test edilmesi kolay)

### 2.1 — BaseEntity.cs

`ECommerce.Domain/Entities/BaseEntity.cs` dosyası oluştur ve yaz:

```csharp
namespace ECommerce.Domain.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
```

Ne yaptın: Tüm entity'lerin ortak alanlarını bir yerde topladın.
`abstract` = doğrudan new'lenemez, miras alınır.
`DateTime?` = nullable, UpdatedAt başta boş olabilir.

### 2.2 — User.cs

`ECommerce.Domain/Entities/User.cs`:

```csharp
namespace ECommerce.Domain.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Customer";
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }

    public Cart? Cart { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
```

Ne yaptın: Kullanıcı tablosunu tanımladın.
`= string.Empty` = null değil boş string başlangıç değeri.
`ICollection<Order>` = bir kullanıcının birden fazla siparişi olabilir (1-N ilişki).

### 2.3 — Category.cs

`ECommerce.Domain/Entities/Category.cs`:

```csharp
namespace ECommerce.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
```

### 2.4 — Product.cs

`ECommerce.Domain/Entities/Product.cs`:

```csharp
namespace ECommerce.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
```

Ne yaptın: `CategoryId` foreign key, `Category` navigation property.
`null!` = "şu an null ama kullanırken dolu olacak" diyorsun derleyiciye.

### 2.5 — Cart.cs ve CartItem.cs

`ECommerce.Domain/Entities/Cart.cs`:

```csharp
namespace ECommerce.Domain.Entities;

public class Cart : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
```

`ECommerce.Domain/Entities/CartItem.cs`:

```csharp
namespace ECommerce.Domain.Entities;

public class CartItem : BaseEntity
{
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
}
```

### 2.6 — OrderStatus.cs (Enum)

`ECommerce.Domain/Enums/OrderStatus.cs`:

```csharp
namespace ECommerce.Domain.Enums;

public enum OrderStatus
{
    Pending = 0,
    Processing = 1,
    Shipped = 2,
    Delivered = 3,
    Cancelled = 4
}
```

Ne yaptın: Sipariş durumlarını sayısal değil anlamlı isimlerle tanımladın.

### 2.7 — Order.cs ve OrderItem.cs

`ECommerce.Domain/Entities/Order.cs`:

```csharp
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities;

public class Order : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
```

`ECommerce.Domain/Entities/OrderItem.cs`:

```csharp
namespace ECommerce.Domain.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

Önemli: `UnitPrice` ayrı saklanıyor çünkü ürün fiyatı ileride değişebilir.
Sipariş anındaki fiyatı kayıt altına almak zorundasın.

### 2.8 — Build Test

```
dotnet build
```

Hata yoksa commit:
```
git add .
git commit -m "feat: add domain entities"
```

---

## ADIM 3 — Infrastructure Katmanı

### 3.1 — AppDbContext.cs

`ECommerce.Infrastructure/Data/AppDbContext.cs`:

```csharp
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.Status)
            .HasConversion<string>();
    }
}
```

Ne yaptın: Django'daki settings.py + ORM konfigürasyonunun karşılığı.
`HasPrecision(18,2)` = para değerleri için zorunlu, yoksa EF Core yanlış tip kullanır.
`HasConversion<string>()` = enum DB'de sayı değil "Pending" şeklinde saklanır, okunması kolay.

### 3.2 — appsettings.json

`ECommerce.API/appsettings.json` dosyasını aç, şunu yaz:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ecommerce;Username=postgres;Password=SENIN_SIFREN"
  },
  "JwtSettings": {
    "SecretKey": "bu-key-en-az-32-karakter-olmali-simdi-degistir-123",
    "Issuer": "ECommerceAPI",
    "Audience": "ECommerceClient",
    "AccessTokenExpiryMinutes": 15,
    "RefreshTokenExpiryDays": 7
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

`SENIN_SIFREN` yerine PostgreSQL kurulumunda belirlediğin şifreyi yaz.

### 3.3 — Program.cs'e DbContext ekle

`ECommerce.API/Program.cs` dosyasını aç.
Mevcut içeriği sil, sıfırdan yaz:

```csharp
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
```

### 3.4 — İlk Migration

```
dotnet ef migrations add InitialCreate --project ECommerce.Infrastructure --startup-project ECommerce.API
dotnet ef database update --project ECommerce.Infrastructure --startup-project ECommerce.API
```

pgAdmin'i aç, `ecommerce` veritabanına bağlan, tabloları gör.
Tablolar oluştuysa devam et.

Commit:
```
git add .
git commit -m "feat: add database context and initial migration"
```

---

## ADIM 4 — Repository Interface'leri ve Implementasyonları

### 4.1 — Interface'leri yaz

`ECommerce.Application/Interfaces/IUserRepository.cs`:

```csharp
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByRefreshTokenAsync(string refreshToken);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
}
```

`ECommerce.Application/Interfaces/IProductRepository.cs`:

```csharp
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search,
        int? categoryId, decimal? minPrice, decimal? maxPrice,
        string? sortBy, string? sortOrder);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
}
```

`ECommerce.Application/Interfaces/ICategoryRepository.cs`:

```csharp
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}
```

`ECommerce.Application/Interfaces/ICartRepository.cs` ve
`ECommerce.Application/Interfaces/IOrderRepository.cs` için de aynı mantıkla yaz.

### 4.2 — Repository Implementasyonları

`ECommerce.Infrastructure/Repositories/UserRepository.cs`:

```csharp
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
        => await _context.Users.FindAsync(id);

    public async Task<User?> GetByEmailAsync(string email)
        => await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email.ToLower());

    public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        => await _context.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
}
```

Diğer repository'leri de aynı mantıkla yaz:
- `ProductRepository.cs` → GetPagedAsync için Where + Skip + Take kullan
- `CategoryRepository.cs`
- `CartRepository.cs` → GetByUserIdAsync ekle (sepeti user'a göre bul)
- `OrderRepository.cs` → GetByUserIdAsync ekle

### 4.3 — DI Kaydı

`ECommerce.Infrastructure/Extensions/InfrastructureExtensions.cs`:

```csharp
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        return services;
    }
}
```

`Program.cs`'e ekle:

```csharp
builder.Services.AddInfrastructure();
```

---

## ADIM 5 — Application Katmanı Altyapısı

### 5.1 — Custom Exception'lar

`ECommerce.Application/Common/Exceptions/NotFoundException.cs`:

```csharp
namespace ECommerce.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"'{name}' ({key}) bulunamadı.") { }
}
```

`ECommerce.Application/Common/Exceptions/ValidationException.cs`:

```csharp
using FluentValidation.Results;

namespace ECommerce.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public List<string> Errors { get; }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : base("Doğrulama hatası oluştu.")
    {
        Errors = failures.Select(f => f.ErrorMessage).ToList();
    }
}
```

`ECommerce.Application/Common/Exceptions/UnauthorizedException.cs`:

```csharp
namespace ECommerce.Application.Common.Exceptions;

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message = "Yetkisiz erişim.")
        : base(message) { }
}
```

### 5.2 — Validation Behavior

`ECommerce.Application/Behaviors/ValidationBehavior.cs`:

```csharp
using FluentValidation;
using MediatR;
using ValidationException = ECommerce.Application.Common.Exceptions.ValidationException;

namespace ECommerce.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var failures = _validators
            .Select(v => v.Validate(context))
            .SelectMany(result => result.Errors)
            .Where(failure => failure != null)
            .ToList();

        if (failures.Any())
            throw new ValidationException(failures);

        return await next();
    }
}
```

Ne yaptın: Her command gelmeden önce otomatik validasyon çalışır.
Handler'larda ayrıca validasyon yazman gerekmez.

### 5.3 — AutoMapper Profili

`ECommerce.Application/Mappings/MappingProfile.cs`:

```csharp
using AutoMapper;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Application.Features.Categories.DTOs;
using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name));

        CreateMap<Category, CategoryDto>();

        CreateMap<Order, OrderDto>();
        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name));
    }
}
```

### 5.4 — Application DI Extension

`ECommerce.Application/Extensions/ApplicationExtensions.cs`:

```csharp
using System.Reflection;
using ECommerce.Application.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        return services;
    }
}
```

`Program.cs`'e ekle:

```csharp
builder.Services.AddApplication();
```

---

## ADIM 6 — Auth Feature

### 6.1 — DTOs

`ECommerce.Application/Features/Auth/DTOs/RegisterDto.cs`:

```csharp
namespace ECommerce.Application.Features.Auth.DTOs;

public record RegisterDto(
    string FirstName,
    string LastName,
    string Email,
    string Password);
```

`LoginDto.cs`:
```csharp
public record LoginDto(string Email, string Password);
```

`AuthResponseDto.cs`:
```csharp
public record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn);
```

`RefreshTokenDto.cs`:
```csharp
public record RefreshTokenDto(string RefreshToken);
```

### 6.2 — JWT Service Interface

`ECommerce.Application/Interfaces/IJwtService.cs`:

```csharp
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}
```

### 6.3 — JWT Service Implementation

`ECommerce.Infrastructure/Services/JwtService.cs`:

```csharp
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Infrastructure.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateAccessToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["JwtSettings:SecretKey"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry = int.Parse(_config["JwtSettings:AccessTokenExpiryMinutes"]!);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
        };

        var token = new JwtSecurityToken(
            issuer: _config["JwtSettings:Issuer"],
            audience: _config["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiry),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
}
```

Infrastructure DI extension'a ekle:
```csharp
services.AddScoped<IJwtService, JwtService>();
```

### 6.4 — Register Command

`ECommerce.Application/Features/Auth/Commands/RegisterCommand.cs`:

```csharp
using ECommerce.Application.Features.Auth.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public record RegisterCommand(RegisterDto Dto) : IRequest<Unit>;
```

`ECommerce.Application/Features/Auth/Commands/RegisterCommandHandler.cs`:

```csharp
using BCrypt.Net;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using FluentValidation.Results;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Unit>
{
    private readonly IUserRepository _userRepository;

    public RegisterCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Unit> Handle(RegisterCommand request, CancellationToken ct)
    {
        var existing = await _userRepository.GetByEmailAsync(request.Dto.Email);
        if (existing != null)
            throw new ValidationException(new[]
            {
                new ValidationFailure("Email", "Bu email adresi zaten kayıtlı.")
            });

        var user = new User
        {
            FirstName = request.Dto.FirstName,
            LastName = request.Dto.LastName,
            Email = request.Dto.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Dto.Password, workFactor: 12)
        };

        await _userRepository.AddAsync(user);
        return Unit.Value;
    }
}
```

### 6.5 — Register Validator

`ECommerce.Application/Features/Auth/Validators/RegisterCommandValidator.cs`:

```csharp
using ECommerce.Application.Features.Auth.Commands;
using FluentValidation;

namespace ECommerce.Application.Features.Auth.Validators;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Dto.FirstName)
            .NotEmpty().WithMessage("Ad boş olamaz.")
            .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir.");

        RuleFor(x => x.Dto.LastName)
            .NotEmpty().WithMessage("Soyad boş olamaz.");

        RuleFor(x => x.Dto.Email)
            .NotEmpty().WithMessage("Email boş olamaz.")
            .EmailAddress().WithMessage("Geçerli bir email adresi girin.");

        RuleFor(x => x.Dto.Password)
            .NotEmpty().WithMessage("Şifre boş olamaz.")
            .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalı.")
            .Matches("[A-Z]").WithMessage("En az bir büyük harf içermeli.")
            .Matches("[0-9]").WithMessage("En az bir rakam içermeli.");
    }
}
```

### 6.6 — Login Command

`LoginCommand.cs`:

```csharp
using ECommerce.Application.Features.Auth.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public record LoginCommand(LoginDto Dto) : IRequest<AuthResponseDto>;
```

`LoginCommandHandler.cs`:

```csharp
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Features.Auth.DTOs;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Application.Features.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _config;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IJwtService jwtService,
        IConfiguration config)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _config = config;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await _userRepository.GetByEmailAsync(request.Dto.Email)
            ?? throw new UnauthorizedException("Email veya şifre hatalı.");

        var passwordValid = BCrypt.Net.BCrypt.Verify(request.Dto.Password, user.PasswordHash);
        if (!passwordValid)
            throw new UnauthorizedException("Email veya şifre hatalı.");

        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();
        var expiryDays = int.Parse(_config["JwtSettings:RefreshTokenExpiryDays"]!);

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(expiryDays);
        await _userRepository.UpdateAsync(user);

        var expiryMinutes = int.Parse(_config["JwtSettings:AccessTokenExpiryMinutes"]!);
        return new AuthResponseDto(accessToken, refreshToken, expiryMinutes * 60);
    }
}
```

### 6.7 — Auth Controller

`ECommerce.API/Controllers/AuthController.cs`:

```csharp
using System.Security.Claims;
using ECommerce.Application.Features.Auth.Commands;
using ECommerce.Application.Features.Auth.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        await _mediator.Send(new RegisterCommand(dto));
        return StatusCode(201, new { message = "Kayıt başarılı." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _mediator.Send(new LoginCommand(dto));
        return Ok(result);
    }
}
```

### 6.8 — JWT Middleware (Program.cs)

Program.cs'e auth konfigürasyonunu ekle:

```csharp
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

// builder.Services kısmına ekle:
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// app kısmında, MapControllers'dan önce:
app.UseAuthentication();
app.UseAuthorization();
```

### 6.9 — Test Et

```
dotnet run --project ECommerce.API
```

Tarayıcıda: `http://localhost:5000/swagger`

Sırayla dene:
- `/auth/register` → yeni kullanıcı oluştur
- `/auth/login` → token al
- Swagger'da sağ üst "Authorize" → `Bearer TOKEN` yapıştır

Commit:
```
git add .
git commit -m "feat: add auth feature with JWT"
```

---

## ADIM 7 — Global Exception Middleware

`ECommerce.API/Middleware/ExceptionMiddleware.cs`:

```csharp
using ECommerce.Application.Common.Exceptions;

namespace ECommerce.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hata: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message, errors) = ex switch
        {
            ValidationException ve => (400, "Doğrulama hatası.", ve.Errors),
            NotFoundException     => (404, ex.Message, (List<string>?)null),
            UnauthorizedException => (401, ex.Message, null),
            _                     => (500, "Sunucu hatası.", null)
        };

        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsJsonAsync(new
        {
            status = statusCode,
            message,
            errors
        });
    }
}
```

Program.cs'e ilk sıraya ekle:
```csharp
app.UseMiddleware<ExceptionMiddleware>();
```

---

## ADIM 8 — Product & Category Feature

Auth'u bitirdin, aynı mantıkla yaz:

### Her Feature için yapacakların:

**Category:**
1. `CategoryDto.cs` → id, name, description
2. `CreateCategoryDto.cs`, `UpdateCategoryDto.cs`
3. `CreateCategoryCommand.cs` + `Handler`
4. `UpdateCategoryCommand.cs` + `Handler`
5. `DeleteCategoryCommand.cs` + `Handler`
6. `GetCategoriesQuery.cs` + `Handler` → `List<CategoryDto>` döner
7. `GetCategoryByIdQuery.cs` + `Handler`
8. `CreateCategoryCommandValidator.cs`
9. `CategoriesController.cs`

**Product:**
1. `ProductDto.cs` → id, name, description, price, stock, imageUrl, categoryId, categoryName
2. `CreateProductDto.cs`, `UpdateProductDto.cs`
3. `PagedResultDto.cs` → genel kullan: `record PagedResultDto<T>(IEnumerable<T> Items, int TotalCount, int Page, int PageSize, int TotalPages)`
4. `CreateProductCommand.cs` + `Handler`
   - CategoryId geçerli mi kontrol et (NotFoundException fırlat değilse)
5. `UpdateProductCommand.cs` + `Handler`
6. `DeleteProductCommand.cs` + `Handler`
7. `GetProductsQuery.cs` + `Handler`
   - page, pageSize, search, categoryId, minPrice, maxPrice, sortBy, sortOrder parametreleri alır
   - Repository'deki GetPagedAsync'i çağır
   - `PagedResultDto<ProductDto>` döner
8. `GetProductByIdQuery.cs` + `Handler`
9. `CreateProductCommandValidator.cs`
   - Name boş olamaz, max 200 karakter
   - Price > 0
   - Stock >= 0
10. `ProductsController.cs`
    - GET /api/v1/products → herkese açık
    - GET /api/v1/products/{id} → herkese açık
    - POST /api/v1/products → `[Authorize(Roles = "Admin")]`
    - PUT /api/v1/products/{id} → `[Authorize(Roles = "Admin")]`
    - DELETE /api/v1/products/{id} → `[Authorize(Roles = "Admin")]`

Commit:
```
git add .
git commit -m "feat: add product and category features"
```

---

## ADIM 9 — Cart Feature

### İş Kuralları (Bunları handler'lara yaz):

- Kullanıcının sepeti yoksa otomatik oluştur
- Aynı ürün zaten sepetteyse quantity'yi artır, yeni kayıt açma
- Ürün eklerken stok kontrolü yap, yetersizse hata fırlat
- Quantity 0'a düşerse CartItem'ı sil

### Yapacakların:

1. `CartItemDto.cs` → id, productId, productName, productPrice, quantity, subtotal
2. `CartDto.cs` → items: List<CartItemDto>, total: decimal
3. `AddToCartDto.cs` → productId, quantity
4. `AddToCartCommand.cs` + `Handler` (iş kurallarını uygula)
5. `UpdateCartItemCommand.cs` + `Handler`
6. `RemoveFromCartCommand.cs` + `Handler`
7. `GetCartQuery.cs` + `Handler`
   - Kullanıcının sepetini getir (CartItem'ları Product ile birlikte)
   - Her item için subtotal = price * quantity hesapla
   - Genel toplamı hesapla
8. `CartController.cs`
   - Tüm endpoint'ler `[Authorize]` gerektirir
   - UserId'yi `User.FindFirstValue(ClaimTypes.NameIdentifier)` ile al

Commit:
```
git add .
git commit -m "feat: add cart feature"
```

---

## ADIM 10 — Order Feature

### İş Kuralları:

- Sepet boşsa hata fırlat
- Sipariş anındaki ürün fiyatını `OrderItem.UnitPrice`'a kaydet
- Sipariş sonrası her ürünün stokunu düş
- Sipariş sonrası sepeti boşalt (CartItem'ları sil)
- Ödeme mock: her zaman başarılı kabul et

### Yapacakların:

1. `OrderItemDto.cs` → productId, productName, quantity, unitPrice, subtotal
2. `OrderDto.cs` → id, status, totalAmount, shippingAddress, createdAt, items
3. `CreateOrderDto.cs` → shippingAddress
4. `UpdateOrderStatusDto.cs` → status (string)
5. `CreateOrderCommand.cs` + `Handler` (iş kurallarını uygula)
6. `UpdateOrderStatusCommand.cs` + `Handler`
7. `GetMyOrdersQuery.cs` + `Handler` → giriş yapan kullanıcının siparişleri
8. `GetOrderByIdQuery.cs` + `Handler`
9. `GetAllOrdersQuery.cs` + `Handler` → Admin için tüm siparişler
10. `OrdersController.cs`
    - POST /api/v1/orders → `[Authorize]`
    - GET /api/v1/orders → `[Authorize]` (kendi siparişleri)
    - GET /api/v1/orders/{id} → `[Authorize]`
    - GET /api/v1/admin/orders → `[Authorize(Roles = "Admin")]`
    - PUT /api/v1/admin/orders/{id}/status → `[Authorize(Roles = "Admin")]`

Commit:
```
git add .
git commit -m "feat: add order feature"
```

---

## ADIM 11 — Seed Data

`ECommerce.Infrastructure/Data/DataSeeder.cs`:

Program.cs başlarken çalışacak.
Şunları ekle:
- 1 Admin kullanıcı (email: admin@ecommerce.com, şifre: Admin123!)
- 4 kategori (Elektronik, Giyim, Kitap, Ev & Yaşam)
- 10-15 örnek ürün

Program.cs'e ekle:
```csharp
using var scope = app.Services.CreateScope();
var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
await seeder.SeedAsync();
```

---

## ADIM 12 — CORS ve Swagger Son Ayarlar

### CORS

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// app kısmında:
app.UseCors("Frontend");
```

### Swagger JWT Desteği

Swagger Authorize butonundan token girebilmek için:

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer TOKEN_BURAYA"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
```

### Backend Tamamlandı mı? Son Test:

- [ ] Register → Login → token al
- [ ] Admin token ile kategori ekle
- [ ] Ürün ekle
- [ ] Ürün listele (search=... ile)
- [ ] Sepete ürün ekle
- [ ] Sepeti görüntüle
- [ ] Sipariş oluştur
- [ ] Siparişleri listele
- [ ] Sipariş durumunu güncelle

Hepsi çalışıyorsa:
```
git add .
git commit -m "feat: complete backend"
```

---

# BÖLÜM 2 — FRONTEND

---

## ADIM 13 — Frontend Kurulum

```
cd D:/projects/ecommerce/frontend
npm create vite@latest . -- --template react-ts
npm install
npm install react-router-dom axios @tanstack/react-query zustand react-hook-form
npm install -D tailwindcss @tailwindcss/vite
```

### Tailwind Ayarla

`vite.config.ts`:
```typescript
import tailwindcss from '@tailwindcss/vite'
export default defineConfig({
  plugins: [react(), tailwindcss()],
})
```

`src/index.css` başına:
```css
@import "tailwindcss";
```

### Klasör Yapısını Oluştur

```
src/
  api/          → axiosInstance.ts, auth.ts, products.ts, cart.ts, orders.ts
  components/
    layout/     → Navbar.tsx, ProtectedRoute.tsx, AdminLayout.tsx
    ui/         → Button.tsx, Input.tsx, Badge.tsx, Spinner.tsx, Pagination.tsx
    products/   → ProductCard.tsx, ProductGrid.tsx, ProductFilters.tsx
    cart/       → CartItem.tsx
    admin/      → ProductForm.tsx
  pages/
  hooks/
  store/        → authStore.ts, cartStore.ts
  types/        → auth.ts, product.ts, cart.ts, order.ts
  utils/
```

---

## ADIM 14 — TypeScript Tipleri

`src/types/auth.ts`:
```typescript
export interface User {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: 'Customer' | 'Admin';
}
export interface LoginRequest { email: string; password: string; }
export interface RegisterRequest { firstName: string; lastName: string; email: string; password: string; }
export interface AuthResponse { accessToken: string; refreshToken: string; expiresIn: number; }
```

`src/types/product.ts`:
```typescript
export interface Category { id: number; name: string; description?: string; }

export interface Product {
  id: number; name: string; description?: string;
  price: number; stock: number; imageUrl?: string;
  categoryId: number; categoryName: string;
}

export interface PagedResult<T> {
  items: T[]; totalCount: number;
  page: number; pageSize: number; totalPages: number;
}

export interface ProductFilters {
  page?: number; pageSize?: number; search?: string;
  categoryId?: number; minPrice?: number; maxPrice?: number;
  sortBy?: 'name' | 'price'; sortOrder?: 'asc' | 'desc';
}
```

`src/types/cart.ts` ve `src/types/order.ts` da yaz.

---

## ADIM 15 — Axios ve Auth Store

`src/api/axiosInstance.ts`:
```typescript
import axios from 'axios';
import { useAuthStore } from '../store/authStore';

const api = axios.create({
  baseURL: 'http://localhost:5000/api/v1',
});

api.interceptors.request.use((config) => {
  const token = useAuthStore.getState().accessToken;
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (res) => res,
  (error) => {
    if (error.response?.status === 401) {
      useAuthStore.getState().logout();
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export default api;
```

`src/store/authStore.ts`:
```typescript
import { create } from 'zustand';
import { User } from '../types/auth';

interface AuthState {
  user: User | null;
  accessToken: string | null;
  setAuth: (user: User, token: string) => void;
  logout: () => void;
  isAuthenticated: () => boolean;
  isAdmin: () => boolean;
}

export const useAuthStore = create<AuthState>((set, get) => ({
  user: null,
  accessToken: null,
  setAuth: (user, accessToken) => set({ user, accessToken }),
  logout: () => set({ user: null, accessToken: null }),
  isAuthenticated: () => !!get().accessToken,
  isAdmin: () => get().user?.role === 'Admin',
}));
```

---

## ADIM 16 — API Fonksiyonları

`src/api/auth.ts`:
```typescript
import api from './axiosInstance';
import { AuthResponse, LoginRequest, RegisterRequest } from '../types/auth';

export const login = (data: LoginRequest) =>
  api.post<AuthResponse>('/auth/login', data).then(r => r.data);

export const register = (data: RegisterRequest) =>
  api.post('/auth/register', data);

export const logout = () =>
  api.post('/auth/logout');
```

`src/api/products.ts`, `src/api/cart.ts`, `src/api/orders.ts` da aynı mantıkla yaz.

---

## ADIM 17 — Routing ve Layout

`src/App.tsx`:
```typescript
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Navbar from './components/layout/Navbar';
import ProtectedRoute from './components/layout/ProtectedRoute';
// ... diğer importlar

const queryClient = new QueryClient();

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Navbar />
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/products" element={<ProductsPage />} />
          <Route path="/products/:id" element={<ProductDetailPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="/cart" element={<ProtectedRoute><CartPage /></ProtectedRoute>} />
          <Route path="/orders" element={<ProtectedRoute><OrdersPage /></ProtectedRoute>} />
          <Route path="/checkout" element={<ProtectedRoute><CheckoutPage /></ProtectedRoute>} />
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  );
}
```

`src/components/layout/ProtectedRoute.tsx`:
```typescript
import { Navigate } from 'react-router-dom';
import { useAuthStore } from '../../store/authStore';

export default function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const isAuthenticated = useAuthStore(s => s.isAuthenticated());
  return isAuthenticated ? <>{children}</> : <Navigate to="/login" replace />;
}
```

---

## ADIM 18 — Sayfaları Yaz

Sırayla yaz, her birini tarayıcıda test et:

### Login Sayfası
- `useForm` ile form
- `useMutation` ile login API çağrısı
- Başarılıysa `setAuth()` çağır, `/` a yönlendir
- Hata varsa mesaj göster

### Register Sayfası
- `useForm` ile form
- `useMutation` ile register API çağrısı
- Başarılıysa `/login` e yönlendir

### Ürün Listesi
- `useState` ile filtre state'i
- `useQuery` ile ürünleri çek
- `ProductCard`, `ProductFilters`, `Pagination` bileşenlerini kullan

### Ürün Detay
- `useParams` ile id al
- `useQuery` ile ürün çek
- Miktar input, Sepete Ekle butonu

### Sepet
- `useQuery` ile sepeti çek
- Artır/azalt: `useMutation` ile updateCartItem
- Kaldır: `useMutation` ile removeFromCart

### Checkout
- Adres formu
- `useMutation` ile createOrder

### Sipariş Geçmişi
- `useQuery` ile siparişleri çek
- Her siparişte durum badge'i

### Admin Paneli
- Ürün listesi tablo
- Modal form ile CRUD

Her sayfa bitince commit:
```
git commit -m "feat: add [sayfa_adı] page"
```

---

# BÖLÜM 3 — DEVOPS

---

## ADIM 19 — Docker

### Backend Dockerfile

`backend/Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore ECommerce.API/ECommerce.API.csproj
RUN dotnet publish ECommerce.API/ECommerce.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ECommerce.API.dll"]
```

### Frontend Dockerfile

`frontend/Dockerfile`:
```dockerfile
FROM node:20-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm install
COPY . .
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
```

`frontend/nginx.conf`:
```nginx
server {
    listen 80;
    root /usr/share/nginx/html;
    index index.html;
    location / { try_files $uri /index.html; }
}
```

### Docker Compose

`docker-compose.yml` (proje kökünde):
```yaml
services:
  db:
    image: postgres:16-alpine
    environment:
      POSTGRES_DB: ecommerce
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres123
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data

  api:
    build: ./backend
    ports:
      - "5000:8080"
    depends_on:
      - db
    environment:
      ConnectionStrings__DefaultConnection: "Host=db;Database=ecommerce;Username=postgres;Password=postgres123"
      JwtSettings__SecretKey: "docker-dev-secret-key-min-32-characters"
      ASPNETCORE_ENVIRONMENT: Development

  frontend:
    build: ./frontend
    ports:
      - "3000:80"
    depends_on:
      - api

volumes:
  pgdata:
```

Test:
```
docker-compose up --build
```

- Frontend: `http://localhost:3000`
- API: `http://localhost:5000/swagger`

---

## ADIM 20 — GitHub Actions

`.github/workflows/ci.yml`:

```yaml
name: CI

on:
  push:
    branches: [main]

jobs:
  backend:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '9.x'
      - run: dotnet restore
        working-directory: backend
      - run: dotnet build --no-restore
        working-directory: backend

  frontend:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-node@v4
        with:
          node-version: '20'
      - run: npm install
        working-directory: frontend
      - run: npm run build
        working-directory: frontend
```

---

# SON KONTROL LİSTESİ

## Backend
- [ ] Solution ve 4 katman kuruldu
- [ ] Domain entity'leri yazıldı
- [ ] Migration oluşturuldu ve DB'ye uygulandı
- [ ] Repository interface ve implementasyonları yazıldı
- [ ] Auth feature (Register/Login/JWT) çalışıyor
- [ ] Product ve Category feature çalışıyor
- [ ] Cart feature çalışıyor
- [ ] Order feature çalışıyor
- [ ] Global exception middleware eklendi
- [ ] Validation behavior eklendi
- [ ] CORS ayarlandı
- [ ] Swagger JWT desteği eklendi
- [ ] Seed data eklendi

## Frontend
- [ ] React + Vite + TypeScript kuruldu
- [ ] TypeScript tipleri tanımlandı
- [ ] Axios instance konfigüre edildi
- [ ] Auth store yazıldı
- [ ] Routing ayarlandı
- [ ] Login ve Register sayfaları yazıldı
- [ ] Ürün listesi ve detay sayfaları yazıldı
- [ ] Sepet sayfası yazıldı
- [ ] Checkout ve sipariş sayfaları yazıldı
- [ ] Admin paneli yazıldı
- [ ] Tam akış test edildi

## DevOps
- [ ] Backend Dockerfile yazıldı
- [ ] Frontend Dockerfile yazıldı
- [ ] Docker Compose yazıldı
- [ ] docker-compose up --build çalışıyor
- [ ] GitHub'a push edildi
- [ ] GitHub Actions pipeline çalışıyor
