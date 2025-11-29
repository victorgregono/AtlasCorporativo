using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using AtlasCorporativo.Models;

namespace AtlasCorporativo.Services;

/// <summary>
/// Serviço para interagir com Llama via Ollama API local
/// </summary>
public class LocalLlamaService : ILlmService
{
    private readonly HttpClient _httpClient;
    private readonly LlamaSettings _settings;

    public LocalLlamaService(HttpClient httpClient, IOptions<LlamaSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromMinutes(5);
    }

    public async Task<string> GenerateAnswerAsync(string question, List<SearchResult> context)
    {
        var contextText = BuildContextFromResults(context);
        var prompt = BuildRagPrompt(question, contextText);
        
        return await GenerateCompletionAsync(prompt);
    }

    public async Task<string> GenerateCompletionAsync(string prompt)
    {
        try
        {
            var request = new
            {
                model = _settings.Model,
                prompt,
                stream = false,
                options = new
                {
                    temperature = _settings.Temperature,
                    num_predict = _settings.MaxTokens
                }
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            Console.WriteLine("\n?? Gerando resposta com Llama...");
            var response = await _httpClient.PostAsync("/api/generate", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<OllamaResponse>(responseJson, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });

            return result?.Response ?? "Não foi possível gerar uma resposta.";
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Erro ao conectar com Llama: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao gerar resposta: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gera resposta em streaming (palavra por palavra)
    /// </summary>
    public async IAsyncEnumerable<string> GenerateAnswerStreamAsync(string question, List<SearchResult> context)
    {
        var contextText = BuildContextFromResults(context);
        var prompt = BuildRagPrompt(question, contextText);

        var request = new
        {
            model = _settings.Model,
            prompt,
            stream = true, // Habilitar streaming
            options = new
            {
                temperature = _settings.Temperature,
                num_predict = _settings.MaxTokens
            }
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/api/generate")
        {
            Content = content
        };

        using var response = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(line)) continue;

            OllamaStreamResponse? chunk;
            try
            {
                chunk = JsonSerializer.Deserialize<OllamaStreamResponse>(line, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
            }
            catch
            {
                continue;
            }

            if (chunk?.Response != null)
            {
                yield return chunk.Response;
            }

            if (chunk?.Done == true)
            {
                break;
            }
        }
    }

    private string BuildContextFromResults(List<SearchResult> results)
    {
        var sb = new StringBuilder();
        
        for (int i = 0; i < results.Count; i++)
        {
            var result = results[i];
            sb.AppendLine($"[Documento {i + 1}]");
            sb.AppendLine($"Título: {result.Title}");
            sb.AppendLine($"Categoria: {result.Category}");
            sb.AppendLine($"Conteúdo: {result.Content}");
            sb.AppendLine($"Relevância: {result.Score:F2}");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private string BuildRagPrompt(string question, string context)
    {
        return $@"Você é um assistente de RH especializado. Responda a pergunta usando APENAS as informações relevantes do contexto.

PERGUNTA: {question}

CONTEXTO DISPONÍVEL:
{context}

INSTRUÇÕES IMPORTANTES:
- Leia a pergunta com atenção
- Identifique qual documento do contexto responde especificamente a essa pergunta
- Responda de forma direta e objetiva focando apenas no que foi perguntado
- NÃO mencione informações não relacionadas à pergunta
- Se a informação não estiver no contexto, diga: ""Não encontrei essa informação nos documentos disponíveis""
- Cite o documento relevante no início da resposta

RESPOSTA (seja breve e direto ao ponto):";
    }

    private class OllamaResponse
    {
        public string Response { get; set; } = string.Empty;
        public bool Done { get; set; }
        public string? Error { get; set; }
        public int[]? Context { get; set; }
        public long? TotalDuration { get; set; }
        public long? LoadDuration { get; set; }
    }

    private class OllamaStreamResponse
    {
        public string Response { get; set; } = string.Empty;
        public bool Done { get; set; }
    }
}
