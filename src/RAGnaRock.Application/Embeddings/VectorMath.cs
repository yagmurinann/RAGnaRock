using System.Globalization;

namespace RAGnaRock.Application.Embeddings;

public static class VectorMath
{
    public static string Serialize(float[] vector)
    {
        return string.Join(';', vector.Select(value => value.ToString("G7", CultureInfo.InvariantCulture)));
    }

    public static float[] Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var parts = text.Split(';');
        var vector = new float[parts.Length];
        for (var i = 0; i < parts.Length; i++)
        {
            if (!float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out vector[i]))
            {
                return [];
            }
        }

        return vector;
    }

    // Kosinüs benzerliği: iki vektör aynı yönü gösteriyorsa 1'e, ilgisizse 0'a yakın.
    public static double CosineSimilarity(float[] a, float[] b)
    {
        if (a.Length == 0 || a.Length != b.Length)
        {
            return 0;
        }

        double dot = 0, normA = 0, normB = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        if (normA == 0 || normB == 0)
        {
            return 0;
        }

        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }

    // Gemini'ye ulaşılamadığında kullanılan yerel yedek (6. haftadaki kelime sayma yöntemi).
    public static float[] LocalEmbed(string text)
    {
        return Parse(DescriptionEmbedder.Create(text));
    }
}
