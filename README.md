# ECommerce — Full Stack .NET Projesi

Backend-first fullstack e-ticaret uygulaması.
Portföy projesi. Best practice odaklı, production-ready mimari.

## Klasör Yapısı

```
ecommerce/
├── backend/          → ASP.NET Core Web API (.NET 9)
├── frontend/         → React + TypeScript
├── docs/             → Tüm teknik dokümanlar
│   ├── PROJECT.md       → Proje genel bilgisi ve özellikler
│   ├── ARCHITECTURE.md  → Mimari kararlar ve katmanlar
│   ├── TECH_STACK.md    → Teknoloji seçimleri ve gerekçeleri
│   ├── FEATURES.md      → Özellik listesi ve öncelikler
│   ├── API_SPEC.md      → API endpoint spesifikasyonları
│   ├── DEVELOPMENT.md   → Geliştirme süreci ve kurallar
│   ├── DEVOPS.md        → CI/CD, Docker, deployment notları
│   └── RISKS.md         → Riskler, püf noktalar, dikkat edilecekler
├── docker-compose.yml   → (geliştirme ortamı)
└── README.md
```

## Hızlı Başlangıç (hazır olduğunda)

```bash
# Backend
cd backend
dotnet run

# Frontend
cd frontend
npm run dev

# Tüm ortam (Docker)
docker-compose up
```

## Dokümanlar

Geliştirmeye başlamadan önce şu sırayla oku:
1. `docs/PROJECT.md`
2. `docs/ARCHITECTURE.md`
3. `docs/TECH_STACK.md`
4. `docs/FEATURES.md`
5. `docs/DEVELOPMENT.md`
