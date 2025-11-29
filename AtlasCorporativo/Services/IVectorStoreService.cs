using AtlasCorporativo.Models;

namespace AtlasCorporativo.Services;

/// <summary>
/// Interface para operações com o banco vetorial
/// </summary>
public interface IVectorStoreService
{
    Task InitializeCollectionAsync();
    Task IndexDocumentAsync(CorporateDocument document);
    Task IndexDocumentsAsync(IEnumerable<CorporateDocument> documents);
    Task<List<SearchResult>> SearchAsync(string query, int limit = 5);
    Task<bool> CollectionExistsAsync();
    Task DeleteCollectionAsync();
}
