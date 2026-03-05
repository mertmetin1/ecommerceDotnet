# ARCHITECTURE.md — Mimari Kararlar

## Genel Mimari

```
┌─────────────────────────────────────────┐
│              FRONTEND (React)           │
│         localhost:5173 / port 3000      │
└──────────────────┬──────────────────────┘
                   │ HTTP (REST API)
                   │ JSON
┌──────────────────▼──────────────────────┐
│           BACKEND (ASP.NET Core)        │
│              localhost:5000             │
│                                         │
│  ┌──────────┐  ┌──────────────────────┐ │
│  │   Auth   │  │    Business Logic    │ │
│  │  (JWT)   │  │   (MediatR/CQRS)    │ │
│  └──────────┘  └──────────────────────┘ │
└──────────────────┬──────────────────────┘
                   │ EF Core
┌──────────────────▼──────────────────────┐
│           PostgreSQL Database           │
│              localhost:5432             │
└─────────────────────────────────────────┘
```

---

## Backend — Clean Architecture

Django'dan geliyorsan şöyle düşün:
- Django'da her şey tek projede → .NET'te katmanlara ayrılır

```
backend/
├── ECommerce.API/              → Presentation Layer (Controllers, Middleware)
│   ├── Controllers/
│   ├── Middleware/
│   └── Program.cs
│
├── ECommerce.Application/      → Business Logic (Django'daki services gibi)
│   ├── Features/
│   │   ├── Products/
│   │   │   ├── Commands/       → Veri değiştiren işlemler (Create, Update, Delete)
│   │   │   ├── Queries/        → Veri okuyan işlemler (GetAll, GetById)
│   │   │   └── Validators/
│   │   ├── Orders/
│   │   ├── Cart/
│   │   └── Auth/
│   ├── Interfaces/             → Repository ve servis sözleşmeleri
│   ├── DTOs/                   → Pydantic model muadili
│   └── Mappings/               → Entity <-> DTO dönüşümleri
│
├── ECommerce.Domain/           → Entities, Business Rules (Django modelleri gibi ama saf)
│   ├── Entities/
│   │   ├── Product.cs
│   │   ├── Category.cs
│   │   ├── Order.cs
│   │   ├── OrderItem.cs
│   │   ├── Cart.cs
│   │   └── User.cs
│   └── Enums/
│       └── OrderStatus.cs
│
└── ECommerce.Infrastructure/   → Dış dünyayla bağlantı (DB, dosya, email vb.)
    ├── Data/
    │   ├── AppDbContext.cs
    │   └── Migrations/
    ├── Repositories/
    └── Services/
```

### Neden Clean Architecture?

- Her katman bağımsız test edilebilir
- DB değişirse sadece Infrastructure katmanı değişir
- İş mantığı framework'e bağımlı değil
- Türkiye kurumsal projelerinde standart

---

## CQRS Pattern (MediatR ile)

FastAPI'daki route handler + service ayrımı gibi düşün:

```
Kullanıcı → Controller → MediatR → Handler → Repository → DB
                         (bus)
```

**Command** = Veri değiştirir (POST, PUT, DELETE)
```
CreateProductCommand → CreateProductCommandHandler → DB'ye yazar
```

**Query** = Veri okur (GET)
```
GetProductsQuery → GetProductsQueryHandler → DB'den okur
```

### Neden CQRS?

- Okuma ve yazma işlemleri ayrı → optimize edilebilir
- Her işlem kendi handler'ında → test yazması kolay
- Mikroservise geçişte doğal fit

---

## Auth Mimarisi

```
Register → Hash password (BCrypt) → DB'ye kaydet
Login    → Şifre kontrol → JWT Access Token (15dk) + Refresh Token (7gün) üret
Request  → Authorization: Bearer <token> → Middleware doğrular → Controller'a geçer
```

**JWT Payload:**
```json
{
  "sub": "user-id",
  "email": "user@email.com",
  "role": "Customer | Admin",
  "exp": 1234567890
}
```

---

## Frontend Mimarisi

```
frontend/
├── src/
│   ├── api/            → Axios instance + tüm API çağrıları
│   ├── components/     → Tekrar kullanılan UI bileşenleri
│   ├── pages/          → Sayfa bileşenleri (route'a karşılık gelir)
│   ├── hooks/          → Custom React hooks
│   ├── store/          → Global state (Zustand)
│   ├── types/          → TypeScript tip tanımları
│   └── utils/          → Yardımcı fonksiyonlar
```

---

## Veritabanı Şeması (Genel)

```
Users
  id, email, passwordHash, firstName, lastName, role, createdAt

Categories
  id, name, slug, description

Products
  id, name, slug, description, price, stock, imageUrl, categoryId, createdAt

Carts
  id, userId, createdAt

CartItems
  id, cartId, productId, quantity

Orders
  id, userId, status, totalAmount, createdAt

OrderItems
  id, orderId, productId, quantity, unitPrice
```

---

## API Tasarım Prensipleri

- RESTful endpoint isimlendirme
- Versiyonlama: `/api/v1/...`
- Tutarlı hata formatı:
```json
{
  "status": 400,
  "message": "Validation failed",
  "errors": ["Name is required"]
}
```
- Pagination: `?page=1&pageSize=10`
- Filtreleme: `?category=electronics&minPrice=100`
