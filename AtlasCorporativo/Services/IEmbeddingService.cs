namespace AtlasCorporativo.Services;

/// <summary>
/// Interface para serviços de geração de embeddings
/// </summary>
public interface IEmbeddingService
{
    Task<float[]> GenerateEmbeddingAsync(string text);
    Task<List<float[]>> GenerateEmbeddingsAsync(IEnumerable<string> texts);
}
