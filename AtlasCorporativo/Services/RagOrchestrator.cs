using AtlasCorporativo.Models;

namespace AtlasCorporativo.Services;

/// <summary>
/// Orquestrador principal do pipeline RAG
/// </summary>
public class RagOrchestrator
{
    private readonly IVectorStoreService _vectorStore;
    private readonly ILlmService _llmService;
    private readonly QueryLogService _queryLogService;
    private readonly IRerankingService _rerankingService;
    private readonly ConversationHistoryService _conversationHistory;

    public RagOrchestrator(
        IVectorStoreService vectorStore, 
        ILlmService llmService, 
        QueryLogService queryLogService,
        IRerankingService rerankingService,
        ConversationHistoryService conversationHistory)
    {
        _vectorStore = vectorStore;
        _llmService = llmService;
        _queryLogService = queryLogService;
        _rerankingService = rerankingService;
        _conversationHistory = conversationHistory;
    }

    /// <summary>
    /// Pipeline completo de RAG: busca vetorial + geração de resposta
    /// </summary>
    public async Task<RagResponse> AskQuestionAsync(string question, int contextLimit = 3)
    {
        Console.WriteLine($"\n?? Buscando contexto relevante para: \"{question}\"");
        
        // 1. Busca vetorial no Qdrant
        var searchResults = await _vectorStore.SearchAsync(question, contextLimit);

        if (searchResults.Count == 0)
        {
            var emptyResponse = new RagResponse
            {
                Question = question,
                Answer = "Não encontrei documentos relevantes para responder sua pergunta.",
                RetrievedDocuments = new List<SearchResult>(),
                ProcessingTime = TimeSpan.Zero
            };

            await _queryLogService.LogIfLowConfidenceAsync(emptyResponse);
            return emptyResponse;
        }

        Console.WriteLine($"? Encontrados {searchResults.Count} documentos");
        
        // 2. Re-ranking para melhorar precisão
        Console.WriteLine("?? Aplicando re-ranking...");
        var rerankedResults = await _rerankingService.RerankAsync(question, searchResults);
        
        // 3. Exibe os documentos encontrados
        DisplaySearchResults(rerankedResults);

        var startTime = DateTime.UtcNow;
        
        // 4. Gera resposta com LLM
        var answer = await _llmService.GenerateAnswerAsync(question, rerankedResults);
        
        var processingTime = DateTime.UtcNow - startTime;

        var response = new RagResponse
        {
            Question = question,
            Answer = answer,
            RetrievedDocuments = rerankedResults,
            ProcessingTime = processingTime
        };

        // 5. Adicionar ao histórico
        _conversationHistory.AddTurn(question, answer);

        // 6. Verifica e registra se for baixa confiança
        await _queryLogService.LogIfLowConfidenceAsync(response);

        return response;
    }

    /// <summary>
    /// Pipeline RAG com streaming (resposta em tempo real)
    /// </summary>
    public async IAsyncEnumerable<string> AskQuestionStreamAsync(string question, int contextLimit = 3)
    {
        Console.WriteLine($"\n?? Buscando contexto relevante para: \"{question}\"");
        
        // 1. Busca vetorial
        var searchResults = await _vectorStore.SearchAsync(question, contextLimit);

        if (searchResults.Count == 0)
        {
            yield return "Não encontrei documentos relevantes para responder sua pergunta.";
            yield break;
        }

        Console.WriteLine($"? Encontrados {searchResults.Count} documentos");
        
        // 2. Re-ranking
        Console.WriteLine("?? Aplicando re-ranking...");
        var rerankedResults = await _rerankingService.RerankAsync(question, searchResults);
        
        DisplaySearchResults(rerankedResults);

        Console.WriteLine("\n?? Gerando resposta em tempo real...\n");
        Console.WriteLine(new string('?', 70));
        Console.WriteLine("?? RESPOSTA DO ORÁCULO:");
        Console.WriteLine(new string('?', 70));

        // 3. Gerar resposta com streaming
        var fullAnswer = new System.Text.StringBuilder();
        await foreach (var chunk in _llmService.GenerateAnswerStreamAsync(question, rerankedResults))
        {
            Console.Write(chunk);
            fullAnswer.Append(chunk);
            yield return chunk;
        }

        Console.WriteLine();
        Console.WriteLine(new string('?', 70));

        // 4. Adicionar ao histórico
        _conversationHistory.AddTurn(question, fullAnswer.ToString());
    }

    /// <summary>
    /// Obtém o histórico de conversação
    /// </summary>
    public ConversationHistoryService GetConversationHistory() => _conversationHistory;

    private void DisplaySearchResults(List<SearchResult> results)
    {
        Console.WriteLine("\n?? Documentos recuperados (após re-ranking):");
        Console.WriteLine(new string('-', 80));
        
        for (int i = 0; i < results.Count; i++)
        {
            var result = results[i];
            Console.WriteLine($"\n[{i + 1}] {result.Title} (Score: {result.Score:F3})");
            Console.WriteLine($"    Categoria: {result.Category}");
            Console.WriteLine($"    Preview: {TruncateText(result.Content, 100)}");
        }
        
        Console.WriteLine(new string('-', 80));
    }

    private string TruncateText(string text, int maxLength)
    {
        if (text.Length <= maxLength) return text;
        return text.Substring(0, maxLength) + "...";
    }
}

/// <summary>
/// Resposta completa do pipeline RAG
/// </summary>
public class RagResponse
{
    public required string Question { get; set; }
    public required string Answer { get; set; }
    public required List<SearchResult> RetrievedDocuments { get; set; }
    public TimeSpan ProcessingTime { get; set; }
}
