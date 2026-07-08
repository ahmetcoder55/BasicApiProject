# BasicApiProject

SQLite ve Entity Framework Core kullanılarak tek katman üzerinde geliştirilmiş, DTO mimarisine sahip minimalist bir **ASP.NET Core Web API** projesi.

Proje, gereksiz mimari karmaşadan uzak durarak hızlıca bir `Product` (Ürün) yönetim servisi ayağa kaldırmak amacıyla tek katman (single-layer) olarak tasarlanmıştır.

##  Özellikler

- **Tek Katmanlı Mimari:** Tüm modeller, DTO'lar, veri bağlamı (Context) ve controller'lar tek bir proje içinde toplanmıştır.
- **EF Core & SQLite:** Veritabanı olarak hafif ve taşınabilir SQLite tercih edilmiştir.
- **DTO (Data Transfer Object) Kullanımı:** Veritabanı nesneleri (`Models`) ile dış dünyaya açılan nesneler (`DTOs`) ayrıştırılmıştır.
- **Swagger UI:** API endpoint'lerini tarayıcı üzerinden kolayca test etmek için entegre edilmiştir.

## Kullanılan Teknolojiler

- .NET 10
- Entity Framework Core 10 (Sqlite, Design)
- SQLite
- Swashbuckle (Swagger UI)

## 📁 Proje Yapısı

```text
BasicApiProject/
│
├── Controllers/     # API Endpoint'lerinin ve DTO dönüşümlerinin yapıldığı yer
├── Data/            # EF Core DbContext ve veritabanı yapılandırması
├── Dtos/            # İstemci ile veri alışverişinde kullanılan Record DTO'lar
├── Models/          # Veritabanı tablo şeması (Product)
└── Program.cs       # Uygulama bağımlılıkları ve HTTP pipeline ayarları