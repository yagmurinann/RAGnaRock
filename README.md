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
