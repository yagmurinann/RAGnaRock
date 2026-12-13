# RAGnaRock

MVC: http://localhost:5080

Swagger: http://localhost:5081/swagger

```bash
dotnet run --project src/RAGnaRock.Web --launch-profile http
dotnet run --project src/RAGnaRock.Api --launch-profile http
```

## Admin paneli

http://localhost:5080/Admin

- Giriş: `admin@ragnarock.com` / `Admin123!`
- Kategori ve ürün ekleme, düzenleme, silme, arama ve kategoriye göre filtreleme
- Veritabanı boşsa ilk açılışta örnek kategori ve ürünler eklenir

ProductsAPI: `GET /api/products?search=&categoryId=` ve `GET /api/products/{id}`

## Akıllı arama (RAG)

http://localhost:5080/Search

1. Ürün eklenince/güncellenince adı, kategorisi ve açıklaması Gemini `gemini-embedding-2` ile 768 boyutlu vektöre çevrilip `ProductEmbeddings` tablosuna yazılır.
2. Kullanıcının sorgusu da vektöre çevrilir, kosinüs benzerliği ile en yakın 5 ürün bulunur.
3. Bulunan ürünler `gemini-3.8-flash` modeline verilir, model hangi ürünün neden uygun olduğunu açıklar.

Gemini anahtarı yoksa veya Gemini'ye ulaşılamazsa uygulama yerel kelime vektörüne (32 boyut) düşer ve şablon bir açıklama gösterir.

RAGSearchAPI: `GET /api/ragsearch?q=...&top=5`

### Gemini API anahtarı

Anahtar GitHub'a gitmesin diye `appsettings.json`'a değil User Secrets'a yazılır. Web ve Api projeleri aynı User Secrets'ı paylaşır.

Visual Studio: `RAGnaRock.Web` projesine sağ tık → **Manage User Secrets** → açılan `secrets.json`:

```json
{
  "Gemini": {
    "ApiKey": "BURAYA_ANAHTAR"
  }
}
```

Komut satırı:

```bash
dotnet user-secrets set "Gemini:ApiKey" "BURAYA_ANAHTAR" --project src/RAGnaRock.Web
```

Anahtar eklendikten sonra uygulama ilk açılışta ürün vektörlerini Gemini ile yeniden üretir.
