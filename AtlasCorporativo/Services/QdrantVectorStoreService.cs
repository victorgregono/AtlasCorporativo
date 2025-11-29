using Microsoft.Extensions.Options;
using AtlasCorporativo.Models;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using System.Security.Cryptography;
using System.Text;

namespace AtlasCorporativo.Services;

/// <summary>
/// Implementação do serviço de Vector Store usando Qdrant
/// </summary>
public class QdrantVectorStoreService : IVectorStoreService
{
    private readonly QdrantClient _client;
    private readonly IEmbeddingService _embeddingService;
    private readonly QdrantSettings _settings;

    public QdrantVectorStoreService(
        IEmbeddingService embeddingService,
        IOptions<QdrantSettings> settings)
    {
        _embeddingService = embeddingService;
        _settings = settings.Value;
        _client = new QdrantClient(_settings.Host, _settings.Port);
    }

    public async Task<bool> CollectionExistsAsync()
    {
        try
        {
            await _client.GetCollectionInfoAsync(_settings.CollectionName);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task InitializeCollectionAsync()
    {
        var exists = await CollectionExistsAsync();
        
        if (!exists)
        {
            await _client.CreateCollectionAsync(
                collectionName: _settings.CollectionName,
                vectorsConfig: new VectorParams
                {
                    Size = _settings.VectorSize,
                    Distance = Distance.Cosine
                });
            
            Console.WriteLine($"? Collection '{_settings.CollectionName}' criada com sucesso!");
        }
        else
        {
            Console.WriteLine($"??  Collection '{_settings.CollectionName}' já existe.");
        }
    }

    public async Task DeleteCollectionAsync()
    {
        await _client.DeleteCollectionAsync(_settings.CollectionName);
        Console.WriteLine($"???  Collection '{_settings.CollectionName}' deletada.");
    }

    public async Task IndexDocumentAsync(CorporateDocument document)
    {
        var embedding = await _embeddingService.GenerateEmbeddingAsync(document.Content);
        
        var payload = new Dictionary<string, Value>
        {
            ["id"] = document.Id,
            ["title"] = document.Title,
            ["content"] = document.Content,
            ["category"] = document.Category,
            ["created_at"] = document.CreatedAt.ToString("O")
        };

        foreach (var meta in document.Metadata)
        {
            payload[$"meta_{meta.Key}"] = meta.Value;
        }

        // Converte o ID do documento em um UUID determinístico
        // Isso garante que o mesmo documento sempre terá o mesmo UUID
        var documentUuid = GenerateUuidFromString(document.Id);
        
        var point = new PointStruct
        {
            Id = new PointId { Uuid = documentUuid },
            Vectors = embedding,
            Payload = { payload }
        };

        await _client.UpsertAsync(_settings.CollectionName, new[] { point });
        Console.WriteLine($"?? Documento indexado: {document.Title}");
    }

    public async Task IndexDocumentsAsync(IEnumerable<CorporateDocument> documents)
    {
        foreach (var doc in documents)
        {
            await IndexDocumentAsync(doc);
        }
    }

    public async Task<List<SearchResult>> SearchAsync(string query, int limit = 5)
    {
        var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(query);

        var searchResult = await _client.SearchAsync(
            collectionName: _settings.CollectionName,
            vector: queryEmbedding,
            limit: (ulong)limit,
            scoreThreshold: 0.4f // Aumentado de 0.3 para 0.4 para pegar apenas documentos mais relevantes
        );

        var results = new List<SearchResult>();
        
        foreach (var scored in searchResult)
        {
            var payload = scored.Payload;
            
            var result = new SearchResult
            {
                DocumentId = payload["id"].StringValue,
                Title = payload["title"].StringValue,
                Content = payload["content"].StringValue,
                Category = payload["category"].StringValue,
                Score = scored.Score
            };

            results.Add(result);
        }

        return results;
    }

    /// <summary>
    /// Gera um UUID determinístico a partir de uma string usando MD5
    /// </summary>
    private static string GenerateUuidFromString(string input)
    {
        using var md5 = MD5.Create();
        var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
        
        // Converte o hash MD5 (16 bytes) em um UUID (formato 8-4-4-4-12)
        var guid = new Guid(hash);
        return guid.ToString();
    }
}
