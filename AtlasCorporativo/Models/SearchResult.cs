namespace AtlasCorporativo.Models;

/// <summary>
/// Resultado de uma busca vetorial no Qdrant
/// </summary>
public class SearchResult
{
    public required string DocumentId { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public required string Category { get; set; }
    public float Score { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}
