using AtlasCorporativo.Models;

namespace AtlasCorporativo.Services;

/// <summary>
/// Interface para serviço de re-ranking de documentos.
/// Re-ranking melhora a precisão reordenando resultados da busca vetorial.
/// </summary>
public interface IRerankingService
{
    /// <summary>
    /// Re-ordena documentos baseado na relevância para a query específica.
    /// </summary>
    /// <param name="query">Pergunta do usuário</param>
    /// <param name="documents">Documentos recuperados pela busca vetorial</param>
    /// <returns>Lista de documentos reordenados por relevância</returns>
    Task<List<SearchResult>> RerankAsync(string query, List<SearchResult> documents);
}
