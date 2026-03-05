# API_SPEC.md — API Endpoint Spesifikasyonu

Base URL: `http://localhost:5000/api/v1`

Auth gerektiren endpoint'lerde header:
```
Authorization: Bearer <access_token>
```

---

## Auth Endpoints

### POST /auth/register
```json
Request:
{
  "firstName": "Ahmet",
  "lastName": "Yılmaz",
  "email": "ahmet@example.com",
  "password": "Passw0rd!"
}

Response 201:
{
  "message": "Kayıt başarılı"
}
```

### POST /auth/login
```json
Request:
{
  "email": "ahmet@example.com",
  "password": "Passw0rd!"
}

Response 200:
{
  "accessToken": "eyJ...",
  "refreshToken": "abc123...",
  "expiresIn": 900
}
```

### POST /auth/refresh
```json
Request:
{
  "refreshToken": "abc123..."
}

Response 200:
{
  "accessToken": "eyJ...",
  "refreshToken": "def456..."
}
```

### POST /auth/logout
```
Auth: Bearer token gerekli

Response 200:
{ "message": "Çıkış yapıldı" }
```

---

## Ürün Endpoints

### GET /products
```
Query params:
  page=1&pageSize=12
  search=laptop
  categoryId=1
  minPrice=100&maxPrice=5000
  sortBy=price&sortOrder=asc

Response 200:
{
  "items": [...],
  "totalCount": 50,
  "page": 1,
  "pageSize": 12,
  "totalPages": 5
}
```

### GET /products/{id}
```json
Response 200:
{
  "id": 1,
  "name": "Laptop",
  "description": "...",
  "price": 15000.00,
  "stock": 10,
  "imageUrl": "...",
  "category": {
    "id": 1,
    "name": "Elektronik"
  }
}
```

### POST /products (Admin)
```json
Request:
{
  "name": "Laptop",
  "description": "...",
  "price": 15000.00,
  "stock": 10,
  "imageUrl": "...",
  "categoryId": 1
}

Response 201:
{ "id": 1, ... }
```

### PUT /products/{id} (Admin)
### DELETE /products/{id} (Admin)

---

## Kategori Endpoints

### GET /categories
### POST /categories (Admin)
### PUT /categories/{id} (Admin)
### DELETE /categories/{id} (Admin)

---

## Sepet Endpoints

### GET /cart (Auth)
```json
Response 200:
{
  "items": [
    {
      "id": 1,
      "product": { "id": 1, "name": "Laptop", "price": 15000 },
      "quantity": 2,
      "subtotal": 30000
    }
  ],
  "total": 30000
}
```

### POST /cart/items (Auth)
```json
Request:
{
  "productId": 1,
  "quantity": 2
}
```

### PUT /cart/items/{id} (Auth)
```json
Request:
{
  "quantity": 3
}
```

### DELETE /cart/items/{id} (Auth)

---

## Sipariş Endpoints

### POST /orders (Auth)
```json
Request:
{
  "shippingAddress": "İstanbul, Türkiye"
}

Response 201:
{
  "id": 1,
  "status": "Pending",
  "totalAmount": 30000,
  "items": [...]
}
```

### GET /orders (Auth) — Kendi siparişleri
### GET /orders/{id} (Auth)
### GET /admin/orders (Admin) — Tüm siparişler
### PUT /admin/orders/{id}/status (Admin)
```json
Request:
{
  "status": "Processing"
}
```

---

## Hata Formatı (Tutarlı)

```json
400 Bad Request:
{
  "status": 400,
  "message": "Validation failed",
  "errors": ["Name is required", "Price must be positive"]
}

401 Unauthorized:
{
  "status": 401,
  "message": "Token geçersiz veya süresi dolmuş"
}

403 Forbidden:
{
  "status": 403,
  "message": "Bu işlem için yetkiniz yok"
}

404 Not Found:
{
  "status": 404,
  "message": "Ürün bulunamadı"
}

500 Internal Server Error:
{
  "status": 500,
  "message": "Sunucu hatası"
}
```
