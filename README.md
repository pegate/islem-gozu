# İşlem Gözü

Kartlı ödeme işlemlerinde fraud (dolandırıcılık) tespiti yapan .NET 10 uygulaması.
Kural motoru (deterministik) + AI değerlendirme katmanı (gri alan) olmak üzere iki aşamalı çalışır.

## Mimari

- **Domain** — entity'ler (Transaction, FraudCheckResult, FraudDecision)
- **Application** — sözleşmeler, fraud kuralları, rule engine, karar politikası
- **Infrastructure** — EF Core, repository, seeder, AI istemcisi
- **WebApi** — controller'lar (kütüphane)
- **Startup** — composition root, uygulama girişi

## Kurulum

### 1. SQL Server (Docker)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<sifre>" \
  -p 1433:1433 --name islemgozu-sql \
  -v islemgozu_sqldata:/var/opt/mssql \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Gizli ayarlar (user secrets)

Bağlantı metni ve AI anahtarı koda yazılmaz, user secrets'ta tutulur:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=IslemGozuDb;User Id=sa;Password=<sifre>;TrustServerCertificate=True;" --project src/IslemGozu.Startup

dotnet user-secrets set "Ai:ApiKey" "<github_pat_token>" --project src/IslemGozu.Startup
```

AI anahtarı için: GitHub → Settings → Developer settings → Fine-grained tokens → **Models: Read-only** izniyle token üret.

### 3. Veritabanı

```bash
dotnet ef database update --project src/IslemGozu.Infrastructure --startup-project src/IslemGozu.Startup
```

### 4. Çalıştır

```bash
dotnet run --project src/IslemGozu.Startup
```

## Demo arayüzü

Uygulama çalışırken `http://localhost:5101` adresinde basit bir izleme paneli açılır.
Riskli işlemleri karar seviyesine göre renklendirir, kural gerekçelerini ve AI
değerlendirmesini gösterir.

## Endpoint'ler

| Metot | Adres                | Açıklama                       |
| ----- | -------------------- | ------------------------------ |
| GET   | `/api/health`        | Sağlık kontrolü                |
| POST  | `/api/seed`          | Mock veri yükler (tablo boşsa) |
| GET   | `/api/fraud/analyze` | Fraud analizi çalıştırır       |

## Fraud kuralları

| ID       | Kural          | Mantık                                                                     |
| -------- | -------------- | -------------------------------------------------------------------------- |
| RULE-001 | Farklı ülke    | İki ülke arası minimum uçuş süresine göre orantılı skor (haversine mesafe) |
| RULE-002 | Anormal tutar  | Kart ortalamasının katına göre orantılı skor                               |
| RULE-003 | Peş peşe işlem | Kısa süredeki işlem sayısına göre orantılı skor                            |

Kurallar `IFraudRule` sözleşmesini uygular (Strategy pattern). Yeni kural eklemek için
yeni bir sınıf ve `Program.cs`'e tek satır DI kaydı yeterlidir — mevcut kod değişmez.

## Karar mekanizması

Kural skorları birleştirilir (en yüksek alınır), eşiklere göre karar verilir:

- `< 0.4` → **Approve**
- `0.4 – 0.7` → **Review** (AI değerlendirmesine gider)
- `>= 0.7` → **Reject**

## AI katmanı

Yalnızca **Review** çıkan işlemler AI'a sorulur. AI kararı **ezmez**, yanına görüş ekler
(`aiVerdict`). Function calling ile kartın geçmişini kendisi çekebilir.
AI servisine ulaşılamazsa işlem `Uncertain` döner, analiz akışı bozulmaz.
