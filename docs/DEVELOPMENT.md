# DEVELOPMENT.md — Geliştirme Süreci ve Kurallar

## Geliştirme Ortamı Gereksinimleri

```
.NET 9 SDK
Node.js 20+
PostgreSQL 16 (veya Docker)
Git
VS Code + C# Dev Kit extension
```

---

## Git Kuralları

### Branch Stratejisi

```
main          → Production, direkt commit yasak
develop       → Geliştirme ana branch'i
feature/xxx   → Yeni özellik
bugfix/xxx    → Bug düzeltme
```

### Commit Mesajı Formatı

```
feat: ürün listeleme endpoint'i eklendi
fix: sepet toplam hesaplama hatası düzeltildi
refactor: order service ayrı katmana taşındı
docs: API spec güncellendi
chore: NuGet paketleri güncellendi
```

### PR Kuralları

- Her özellik için ayrı branch
- Main'e direkt push yapma
- PR açmadan önce develop ile merge et

---

## Backend Geliştirme Kuralları

### Klasör Yapısına Uy

Her özellik için şu yapıyı takip et:
```
Features/
  Products/
    Commands/
      CreateProductCommand.cs
      CreateProductCommandHandler.cs
    Queries/
      GetProductsQuery.cs
      GetProductsQueryHandler.cs
    Validators/
      CreateProductCommandValidator.cs
    DTOs/
      ProductDto.cs
      CreateProductDto.cs
```

### Asenkron Yaz

```csharp
// YANLIŞ
public Product GetProduct(int id)
{
    return _context.Products.Find(id);
}

// DOĞRU
public async Task<Product> GetProductAsync(int id)
{
    return await _context.Products.FindAsync(id);
}
```

### Repository Pattern

Controller → doğrudan DbContext kullanma.
Her zaman repository veya handler üzerinden git.

### DTO Kullan

Entity'leri doğrudan dönme. Her zaman DTO döndür.

```csharp
// YANLIŞ - Entity direkt dönüyor
public async Task<Product> GetProduct(int id) { ... }

// DOĞRU - DTO dönüyor
public async Task<ProductDto> GetProduct(int id) { ... }
```

### Validation

FluentValidation kullan, controller'da manuel kontrol yapma.

```csharp
public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
    }
}
```

### Hata Yönetimi

Global exception middleware kullan, her controller'da try-catch yazma.

---

## Frontend Geliştirme Kuralları

### Klasör Yapısına Uy

```
src/
  api/
    auth.ts       → Auth API çağrıları
    products.ts   → Ürün API çağrıları
    orders.ts
  components/
    ui/           → Button, Input gibi genel bileşenler
    products/     → ProductCard, ProductList
    cart/
  pages/
    HomePage.tsx
    ProductDetailPage.tsx
    CartPage.tsx
  hooks/
    useAuth.ts
    useCart.ts
  store/
    authStore.ts  → Zustand store
    cartStore.ts
  types/
    product.ts    → TypeScript type tanımları
    order.ts
```

### TypeScript Tip Tanımla

```typescript
// YANLIŞ
const [products, setProducts] = useState<any[]>([]);

// DOĞRU
interface Product {
  id: number;
  name: string;
  price: number;
}
const [products, setProducts] = useState<Product[]>([]);
```

### React Query ile API Çağrısı

```typescript
// YANLIŞ - useEffect + useState karmaşası
useEffect(() => {
  fetch('/api/products').then(...)
}, []);

// DOĞRU - React Query
const { data, isLoading, error } = useQuery({
  queryKey: ['products'],
  queryFn: () => getProducts()
});
```

### Axios Instance (Merkezi)

```typescript
// src/api/axiosInstance.ts
const api = axios.create({
  baseURL: 'http://localhost:5000/api/v1',
});

// Interceptor ile token otomatik ekle
api.interceptors.request.use((config) => {
  const token = useAuthStore.getState().token;
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});
```

---

## Geliştirme Sırası (Backend)

1. Domain entities yaz
2. DbContext ve migration
3. Repository interface'leri tanımla
4. Auth feature (Register/Login)
5. Product & Category feature
6. Cart feature
7. Order feature
8. Swagger test et

## Geliştirme Sırası (Frontend)

1. Vite projesi kur, routing ayarla
2. Axios instance ve API katmanı
3. Auth sayfaları (Login/Register)
4. Ürün listeleme
5. Ürün detay
6. Sepet
7. Sipariş
8. Admin paneli
