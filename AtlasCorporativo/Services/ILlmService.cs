using AtlasCorporativo.Models;

namespace AtlasCorporativo.Services;

/// <summary>
/// Interface para serviços de LLM
/// </summary>
public interface ILlmService
{
    Task<string> GenerateAnswerAsync(string question, List<SearchResult> context);
    Task<string> GenerateCompletionAsync(string prompt);
    
    /// <summary>
    /// Gera resposta em streaming (palavra por palavra)
    /// </summary>
    IAsyncEnumerable<string> GenerateAnswerStreamAsync(string question, List<SearchResult> context);
}
