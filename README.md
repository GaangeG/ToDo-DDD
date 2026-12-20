# ToDoPrj

**Clean Architecture** ve **CQRS (MediatR)** mimarisi kullanılarak geliştirilmiş ASP.NET Core **Web API** ve **MVC** tabanlı görev takip (To-Do) uygulaması.

## Mimari Yapı

Çözüm 6 katmandan oluşur:

- **ToDoPrj.Domain**: `ToDo` entity'si ve `IToDoRepository` arayüzü.
- **ToDoPrj.Application**: CQRS Command/Query tanımları, MediatR handler'ları ve DTO'lar.
- **ToDoPrj.Infrastructure**: Entity Framework Core (`ToDoDbContext`), migration'lar ve SQL Server repository implementasyonu.
- **ToDoPrj.WebApi**: RESTful API controller (`ToDoController`) ve Swagger dokümantasyonu.
- **ToDoPrj.WebMvc**: API üzerinden çalışan Bootstrap tabanlı web arayüzü.
- **ToDoPrj.Test**: xUnit ile yazılmış handler birim testleri ve Web API uçtan uca entegrasyon testleri.

## Özellikler

- Görev ekleme, listeleme, güncelleme ve silme (CRUD)
- Görevleri **Tamamlandı** / **Beklemede** olarak işaretleme ve duruma göre filtreleme
- Başlık, bitiş tarihi ve oluşturulma tarihine göre artan/azalan sıralama
- Swagger / OpenAPI desteği
- Uygulama başlangıcında otomatik EF Core veritabanı migration uygulaması

## Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server Express (`.\SQLEXPRESS`) veya yerel bir SQL Server örneği

## Kurulum ve Çalıştırma

### 1. Projeyi klonlayın
```bash
git clone https://github.com/GaangeG/ToDo-DDD.git
cd ToDo-DDD
```

### 2. Veritabanı bağlantısını kontrol edin
Varsayılan bağlantı dizesi `ToDoPrj.WebApi/appsettings.json` içindedir:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=ToDoPrjDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
Farklı bir SQL Server örneği kullanıyorsanız `Server` değerini güncelleyebilirsiniz. API ilk açıldığında `ToDoPrjDb` veritabanını ve tablolarını otomatik oluşturur.

### 3. Web API ve Web MVC projelerini çalıştırın

İki ayrı terminalde sırasıyla:

```bash
# Terminal 1 — Web API (https://localhost:7290)
dotnet run --project ToDoPrj.WebApi --launch-profile https
```

```bash
# Terminal 2 — Web MVC (https://localhost:7165)
dotnet run --project ToDoPrj.WebMvc --launch-profile https
```

- **Web Arayüzü:** `https://localhost:7165`
- **Swagger UI:** `https://localhost:7290/swagger`

> Visual Studio kullanıyorsanız **Multiple Startup Projects** ayarından `ToDoPrj.WebApi` ve `ToDoPrj.WebMvc` projelerini birlikte başlatabilirsiniz.

## Testleri Çalıştırma

```bash
dotnet test ToDoPrj.sln
```

## API Uç Noktaları

| Metod | Yol | Açıklama |
| :--- | :--- | :--- |
| `GET` | `/api/todo?sortBy=created&descending=false` | Tüm görevleri listeler (`title`, `created`, `deadline`) |
| `GET` | `/api/todo/{id}` | Tek bir görevi getirir |
| `POST` | `/api/todo` | Yeni görev oluşturur |
| `PUT` | `/api/todo/{id}` | Görevi günceller |
| `PATCH` | `/api/todo/{id}/complete` | Görevi tamamlandı olarak işaretler |
| `PATCH` | `/api/todo/{id}/uncomplete` | Görevi beklemede olarak işaretler |
| `DELETE` | `/api/todo/{id}` | Görevi siler |
