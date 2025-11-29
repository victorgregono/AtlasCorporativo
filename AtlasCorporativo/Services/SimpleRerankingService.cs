using AtlasCorporativo.Models;

namespace AtlasCorporativo.Services;

/// <summary>
/// Implementação simples de re-ranking baseado em correspondência de termos.
/// Em produção, considere usar modelos especializados como cross-encoders.
/// </summary>
public class SimpleRerankingService : IRerankingService
{
    public Task<List<SearchResult>> RerankAsync(string query, List<SearchResult> documents)
    {
        if (documents == null || documents.Count == 0)
            return Task.FromResult(documents ?? new List<SearchResult>());

        // Normalizar query para comparação
        var queryTerms = query.ToLower()
            .Split(new[] { ' ', ',', '.', '?', '!' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(term => term.Length > 2) // Ignorar palavras muito curtas
            .ToHashSet();

        // Calcular score de re-ranking baseado em:
        // 1. Score original da busca vetorial (peso 0.6)
        // 2. Correspondência exata de termos (peso 0.4)
        var rerankedDocs = documents.Select(doc =>
        {
            var contentLower = doc.Content.ToLower();
            var titleLower = doc.Title.ToLower();

            // Contar correspondências de termos
            var termMatches = queryTerms.Count(term =>
                contentLower.Contains(term) || titleLower.Contains(term));

            // Calcular boost baseado em correspondências
            var termBoost = termMatches / (float)Math.Max(queryTerms.Count, 1);

            // Score combinado: 60% vetorial + 40% correspondência de termos
            var rerankScore = (doc.Score * 0.6f) + (termBoost * 0.4f);

            return new SearchResult
            {
                DocumentId = doc.DocumentId,
                Title = doc.Title,
                Content = doc.Content,
                Category = doc.Category,
                Score = rerankScore
            };
        })
        .OrderByDescending(doc => doc.Score)
        .ToList();

        return Task.FromResult(rerankedDocs);
    }
}
