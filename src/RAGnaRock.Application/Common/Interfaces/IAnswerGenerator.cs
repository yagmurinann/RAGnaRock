using RAGnaRock.Application.Search;

namespace RAGnaRock.Application.Common.Interfaces;

// Bulunan ürünlere dayanarak dil modeliyle (LLM) açıklama üretir.
// Dil modeline ulaşılamazsa null döner, arama yine de çalışır.
public interface IAnswerGenerator
{
    Task<string?> ExplainAsync(string query, IReadOnlyList<SearchHitDto> hits, CancellationToken cancellationToken);
}
