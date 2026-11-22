using Microsoft.EntityFrameworkCore;
using RAGnaRock.Domain.Entities;
using RAGnaRock.Infrastructure;

namespace RAGnaRock.Web.Data;

// Admin paneli ve ileride RAG araması denenebilsin diye boş veritabanına örnek ürünler ekler.
public static class CatalogSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var shoes = new Category { Name = "Ayakkabı" };
        var clothing = new Category { Name = "Giyim" };
        var electronics = new Category { Name = "Elektronik" };
        var home = new Category { Name = "Ev & Yaşam" };

        shoes.Products.AddRange(
        [
            new Product
            {
                Name = "Su Geçirmez Kışlık Bot",
                Price = 2499.90m,
                Stock = 25,
                Description = "Siyah renkli, su geçirmez deri kışlık bot. İçi yünlü astarlı olduğu için soğukta sıcak tutar, kaymaz kauçuk tabanı karlı ve buzlu zeminde güvenli yürüyüş sağlar."
            },
            new Product
            {
                Name = "Hafif Koşu Ayakkabısı",
                Price = 1899.00m,
                Stock = 40,
                Description = "Nefes alan file yüzeyli, hafif ve esnek koşu ayakkabısı. Yastıklamalı taban uzun koşularda dizleri korur, yaz ayları ve spor salonu için uygundur."
            },
            new Product
            {
                Name = "Deri Klasik Ayakkabı",
                Price = 2199.50m,
                Stock = 4,
                Description = "Kahverengi hakiki deri, bağcıklı klasik erkek ayakkabısı. Ofis, düğün ve özel davetlerde takım elbiseyle şık bir görünüm sunar."
            }
        ]);

        clothing.Products.AddRange(
        [
            new Product
            {
                Name = "Kapüşonlu Şişme Mont",
                Price = 3299.00m,
                Stock = 15,
                Description = "Rüzgar ve suya dayanıklı dış yüzeye sahip, kaz tüyü dolgulu kapüşonlu şişme mont. Çok soğuk kış günlerinde hafif ama çok sıcak tutar."
            },
            new Product
            {
                Name = "Pamuklu Basic Tişört",
                Price = 349.90m,
                Stock = 120,
                Description = "Yüzde yüz pamuklu, beyaz renkli basic tişört. Yumuşak dokusu ve rahat kalıbıyla yaz aylarında günlük kullanım için idealdir."
            },
            new Product
            {
                Name = "Yün Atkı",
                Price = 499.00m,
                Stock = 0,
                Description = "Gri renkli, yumuşak merinos yünü atkı. Kaşındırmaz, kış aylarında boynu soğuktan korur ve monta kolayca kombinlenir."
            }
        ]);

        electronics.Products.AddRange(
        [
            new Product
            {
                Name = "Kablosuz Kulak Üstü Kulaklık",
                Price = 2799.00m,
                Stock = 30,
                Description = "Aktif gürültü engelleme özellikli, 30 saat pil ömrüne sahip Bluetooth kulak üstü kulaklık. Uçak, metro ve ofis gibi gürültülü ortamlarda müzik ve toplantı için uygundur."
            },
            new Product
            {
                Name = "Akıllı Saat",
                Price = 4599.00m,
                Stock = 3,
                Description = "Nabız, uyku ve adım takibi yapan, suya dayanıklı akıllı saat. Telefon bildirimlerini gösterir, yüzme ve koşu antrenmanlarını kaydeder."
            },
            new Product
            {
                Name = "Taşınabilir Şarj Cihazı 20000 mAh",
                Price = 899.90m,
                Stock = 60,
                Description = "Hızlı şarj destekli 20000 mAh powerbank. Telefonu birkaç kez tam şarj eder, kamp ve uzun yolculuklarda yanınızda taşıyabileceğiniz kompakt bir tasarıma sahiptir."
            }
        ]);

        home.Products.AddRange(
        [
            new Product
            {
                Name = "Filtre Kahve Makinesi",
                Price = 1599.00m,
                Stock = 12,
                Description = "Zaman ayarlı, 1,2 litre kapasiteli filtre kahve makinesi. Sıcak tutma plakası sayesinde kahveniz uzun süre sıcak kalır, kalabalık kahvaltılar için idealdir."
            },
            new Product
            {
                Name = "Peluş Battaniye",
                Price = 749.00m,
                Stock = 5,
                Description = "Çift kişilik, yumuşak peluş battaniye. Kış akşamlarında koltukta film izlerken sıcak tutar, makinede yıkanabilir."
            }
        ]);

        context.Categories.AddRange(shoes, clothing, electronics, home);
        await context.SaveChangesAsync();
    }
}
