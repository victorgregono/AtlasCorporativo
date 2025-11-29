using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using AtlasCorporativo.Models;

namespace AtlasCorporativo.Services;

/// <summary>
/// Serviço para gerar embeddings usando sentence-transformers via API local
/// </summary>
public class LocalEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly EmbeddingSettings _settings;

    public LocalEmbeddingService(HttpClient httpClient, IOptions<EmbeddingSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        try
        {
            // Hugging Face TEI expects { "inputs": "text" } or { "inputs": ["text"] }
            var request = new { inputs = text };
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/embed", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            
            // TEI returns an array of embeddings [[embedding]]
            var result = JsonSerializer.Deserialize<float[][]>(responseJson);

            return result?[0] ?? throw new Exception("Failed to generate embedding");
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Erro ao conectar com o serviço de embeddings: {ex.Message}", ex);
        }
    }

    public async Task<List<float[]>> GenerateEmbeddingsAsync(IEnumerable<string> texts)
    {
        var embeddings = new List<float[]>();
        foreach (var text in texts)
        {
            var embedding = await GenerateEmbeddingAsync(text);
            embeddings.Add(embedding);
        }
        return embeddings;
    }
}
