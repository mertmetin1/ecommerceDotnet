# TECH_STACK.md — Teknoloji Seçimleri

## Backend

| Teknoloji | Versiyon | Neden? |
|-----------|----------|--------|
| .NET | 9 | En güncel, LTS yakında |
| ASP.NET Core Web API | 9 | .NET'in standart REST API framework'ü |
| Entity Framework Core | 9 | .NET ORM standardı, SQLAlchemy muadili |
| PostgreSQL | 16 | Open source, güçlü, production kanıtlı |
| MediatR | 12 | CQRS pattern implementasyonu |
| FluentValidation | 11 | Request validation, Pydantic muadili |
| AutoMapper | 13 | Entity <-> DTO mapping otomasyonu |
| BCrypt.Net | 4 | Şifre hash'leme |
| Swashbuckle (Swagger) | 6 | API dokümantasyonu |
| Serilog | 3 | Structured logging |

## Frontend

| Teknoloji | Versiyon | Neden? |
|-----------|----------|--------|
| React | 18 | En yaygın, iş ilanlarında standart |
| TypeScript | 5 | Type safety, hata azaltır |
| Vite | 5 | Hızlı build tool, CRA'dan üstün |
| React Router | 6 | Client-side routing |
| React Query (TanStack) | 5 | Server state yönetimi, cache |
| Zustand | 4 | Global state (Redux'tan basit) |
| Axios | 1.x | HTTP client |
| Tailwind CSS | 3 | Utility-first CSS, hızlı UI |
| React Hook Form | 7 | Form yönetimi |

## DevOps & Altyapı

| Teknoloji | Neden? |
|-----------|--------|
| Docker | Container, ortam bağımsızlığı |
| Docker Compose | Local geliştirme ortamı |
| GitHub Actions | CI/CD pipeline, ücretsiz |
| Azure App Service | Backend deploy |
| Azure Static Web Apps | Frontend deploy |
| Azure Database for PostgreSQL | Managed DB |

## Geliştirme Araçları

| Araç | Amaç |
|------|-------|
| VS Code | IDE |
| Postman / Swagger UI | API test |
| pgAdmin | PostgreSQL yönetimi |
| Git | Versiyon kontrolü |
| ESLint + Prettier | Frontend kod kalitesi |

---

## Neden Bu Stack? (Alternatiflere Göre)

### PostgreSQL vs SQL Server
- PostgreSQL: Ücretsiz, open source, portföyde iyi
- SQL Server: Türkiye kurumsal standartı ama ücretli
- **Karar:** PostgreSQL — öğrenme amaçlı en iyi seçim

### React vs Angular vs Blazor
- Angular: Türkiye kurumsal'da yaygın ama öğrenmesi uzun
- Blazor: C# ile yazılır ama niş, iş ilanında az
- React: En yaygın, iş ilanlarında en çok aranan
- **Karar:** React

### Redux vs Zustand
- Redux: Çok verbose, küçük projede overkill
- Zustand: Basit API, yeterli güç
- **Karar:** Zustand

### React Query neden?
- API çağrıları için loading/error state otomatik
- Cache yönetimi otomatik
- Tekrar fetch, stale data yönetimi
- useEffect + useState karmaşasından kurtarır
