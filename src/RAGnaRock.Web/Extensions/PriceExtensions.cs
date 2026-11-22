using System.Globalization;

namespace RAGnaRock.Web.Extensions;

public static class PriceExtensions
{
    private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");

    public static string ToTl(this decimal price)
    {
        return price.ToString("N2", TurkishCulture) + " ₺";
    }
}
