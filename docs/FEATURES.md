# FEATURES.md — Özellik Listesi

## Öncelik Sırası

P1 = Mutlaka olacak (MVP)
P2 = Olursa iyi
P3 = Sonraya bırak

---

## Auth & Kullanıcı

| # | Özellik | Öncelik | Notlar |
|---|---------|---------|--------|
| 1 | Kayıt (email + şifre) | P1 | BCrypt hash |
| 2 | Giriş | P1 | JWT access + refresh token |
| 3 | Token yenileme | P1 | Refresh token endpoint |
| 4 | Çıkış | P1 | Refresh token invalidate |
| 5 | Profil görüntüleme | P2 | |
| 6 | Şifre değiştirme | P2 | |
| 7 | Sosyal giriş (Google) | P3 | Scope dışı |

## Ürün & Kategori

| # | Özellik | Öncelik | Notlar |
|---|---------|---------|--------|
| 8 | Ürün listeleme | P1 | Sayfalama ile |
| 9 | Ürün arama | P1 | İsme göre |
| 10 | Ürün filtreleme | P1 | Kategori, fiyat aralığı |
| 11 | Ürün detay | P1 | |
| 12 | Kategori listeleme | P1 | |
| 13 | Admin: Ürün CRUD | P1 | |
| 14 | Admin: Kategori CRUD | P1 | |
| 15 | Ürün görseli upload | P2 | Azure Blob veya local |
| 16 | Ürün yorumları | P3 | |

## Sepet

| # | Özellik | Öncelik | Notlar |
|---|---------|---------|--------|
| 17 | Sepete ürün ekleme | P1 | |
| 18 | Sepetten ürün çıkarma | P1 | |
| 19 | Adet güncelleme | P1 | |
| 20 | Sepet toplam hesaplama | P1 | |
| 21 | Stok kontrolü | P1 | Sepete eklerken kontrol |

## Sipariş

| # | Özellik | Öncelik | Notlar |
|---|---------|---------|--------|
| 22 | Sipariş oluşturma | P1 | Sepetten sipariş |
| 23 | Sipariş detay | P1 | |
| 24 | Sipariş geçmişi | P1 | |
| 25 | Admin: Sipariş listesi | P1 | |
| 26 | Admin: Sipariş durumu güncelle | P1 | Pending/Processing/Shipped/Delivered |
| 27 | Ödeme simülasyonu | P1 | Gerçek ödeme yok, mock |
| 28 | Sipariş iptali | P2 | |

## Admin Paneli

| # | Özellik | Öncelik | Notlar |
|---|---------|---------|--------|
| 29 | Dashboard (istatistik) | P2 | Toplam sipariş, gelir vb. |
| 30 | Kullanıcı listesi | P2 | |
| 31 | Kullanıcı ban/unban | P3 | |

---

## Sipariş Durum Akışı

```
Pending → Processing → Shipped → Delivered
    ↓
 Cancelled
```

## Rol Sistemi

```
Customer  → Kendi siparişlerini görür, ürün satın alır
Admin     → Her şeye erişir, ürün/kategori/sipariş yönetir
```
