using System.Globalization;
using System.Text;

namespace RAGnaRock.Application.Embeddings;

public static class DescriptionEmbedder
{
    public const int Size = 32;

    public static string Create(string? text)
    {
        var words = Split(text);
        var values = new double[Size];

        foreach (var word in words)
        {
            values[Bucket(word)] += 1;
        }

        if (words.Count > 0)
        {
            for (var i = 0; i < values.Length; i++)
            {
                values[i] /= words.Count;
            }
        }

        return string.Join(';', values.Select(value => value.ToString("0.0000", CultureInfo.InvariantCulture)));
    }

    private static List<string> Split(string? text)
    {
        var words = new List<string>();
        if (string.IsNullOrWhiteSpace(text))
        {
            return words;
        }

        var builder = new StringBuilder();
        foreach (var character in text.ToLower(CultureInfo.GetCultureInfo("tr-TR")))
        {
            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
                continue;
            }

            AddWord(words, builder);
        }

        AddWord(words, builder);
        return words;
    }

    private static void AddWord(List<string> words, StringBuilder builder)
    {
        if (builder.Length == 0)
        {
            return;
        }

        words.Add(builder.ToString());
        builder.Clear();
    }

    private static int Bucket(string word)
    {
        unchecked
        {
            var hash = 17;
            foreach (var character in word)
            {
                hash = (hash * 31) + character;
            }

            return (hash & 0x7fffffff) % Size;
        }
    }
}
