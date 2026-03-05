# PROJECT.md — Proje Genel Bilgisi

## Proje Nedir?

Portföy amaçlı, production-ready mimariyle yazılmış fullstack e-ticaret uygulaması.
Amaç: .NET ekosistemini öğrenmek + iş başvurularında gösterilebilecek gerçekçi proje.

## Hedef

- ASP.NET Core Web API ile RESTful backend
- React + TypeScript ile modern frontend
- Clean Architecture ile sürdürülebilir kod yapısı
- JWT Auth, EF Core, PostgreSQL, Docker ile gerçek dünya deneyimi

---

## Özellikler (Genel Bakış)

### Kullanıcı Tarafı
- Kayıt / Giriş (JWT)
- Ürün listeleme, arama, filtreleme
- Ürün detay sayfası
- Sepete ekleme / çıkarma
- Sipariş oluşturma
- Sipariş geçmişi

### Admin Paneli
- Ürün CRUD (ekle, düzenle, sil)
- Kategori yönetimi
- Sipariş yönetimi (durum güncelleme)
- Kullanıcı listesi

---

## Kapsam Dışı (Bu Proje)

- Gerçek ödeme entegrasyonu (Stripe vb.) — mock/simüle edilecek
- E-posta bildirimi
- Mobil uygulama
- Çoklu dil desteği

---

## Proje Fazları

### Faz 1 — Backend API
- [ ] Proje iskeletini kur (Clean Architecture)
- [ ] Veritabanı tasarımı + EF Core migration
- [ ] Auth (Register/Login/JWT)
- [ ] Ürün & Kategori CRUD
- [ ] Sepet işlemleri
- [ ] Sipariş yönetimi
- [ ] Swagger dokümantasyonu

### Faz 2 — Frontend
- [ ] Proje iskeletini kur (React + Vite + TS)
- [ ] Auth sayfaları
- [ ] Ürün listeleme & detay
- [ ] Sepet
- [ ] Sipariş akışı
- [ ] Admin paneli

### Faz 3 — DevOps
- [ ] Docker + Docker Compose
- [ ] GitHub Actions CI/CD
- [ ] Azure deploy

---

## Zaman Tahmini

| Faz | Süre |
|-----|------|
| Backend | 2-3 hafta |
| Frontend | 2-3 hafta |
| DevOps | 3-5 gün |

---

## Başarı Kriterleri

- Kod çalışıyor, bug yok
- Clean Architecture katmanları doğru ayrılmış
- JWT auth güvenli implement edilmiş
- API Swagger'da dokümante edilmiş
- Docker ile tek komutla ayağa kalkıyor
- GitHub'da temiz commit geçmişi var
