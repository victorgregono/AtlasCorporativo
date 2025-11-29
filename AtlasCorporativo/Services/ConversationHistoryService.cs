namespace AtlasCorporativo.Services;

/// <summary>
/// Gerencia o histórico de conversação para contexto multi-turno
/// </summary>
public class ConversationHistoryService
{
    private readonly List<ConversationTurn> _history = new();
    private readonly int _maxHistorySize;

    public ConversationHistoryService(int maxHistorySize = 5)
    {
        _maxHistorySize = maxHistorySize;
    }

    /// <summary>
    /// Adiciona uma interação ao histórico
    /// </summary>
    public void AddTurn(string question, string answer)
    {
        _history.Add(new ConversationTurn
        {
            Question = question,
            Answer = answer,
            Timestamp = DateTime.UtcNow
        });

        // Manter apenas as últimas N interações
        if (_history.Count > _maxHistorySize)
        {
            _history.RemoveAt(0);
        }
    }

    /// <summary>
    /// Obtém o histórico formatado para inclusão no prompt
    /// </summary>
    public string GetFormattedHistory()
    {
        if (_history.Count == 0)
            return string.Empty;

        var formatted = new System.Text.StringBuilder();
        formatted.AppendLine("HISTÓRICO DA CONVERSA:");
        formatted.AppendLine();

        for (int i = 0; i < _history.Count; i++)
        {
            var turn = _history[i];
            formatted.AppendLine($"[Pergunta {i + 1}]: {turn.Question}");
            formatted.AppendLine($"[Resposta {i + 1}]: {turn.Answer}");
            formatted.AppendLine();
        }

        return formatted.ToString();
    }

    /// <summary>
    /// Obtém todas as interações do histórico
    /// </summary>
    public List<ConversationTurn> GetHistory() => new(_history);

    /// <summary>
    /// Limpa todo o histórico
    /// </summary>
    public void Clear()
    {
        _history.Clear();
        Console.WriteLine("???  Histórico de conversação limpo.");
    }

    /// <summary>
    /// Retorna o número de interações no histórico
    /// </summary>
    public int Count => _history.Count;
}

/// <summary>
/// Representa uma interação (pergunta + resposta) no histórico
/// </summary>
public class ConversationTurn
{
    public required string Question { get; set; }
    public required string Answer { get; set; }
    public DateTime Timestamp { get; set; }
}
