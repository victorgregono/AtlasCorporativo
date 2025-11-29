namespace AtlasCorporativo.Models;

/// <summary>
/// Representa um documento corporativo a ser indexado
/// </summary>
public class CorporateDocument
{
    public required string Id { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public required string Category { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
