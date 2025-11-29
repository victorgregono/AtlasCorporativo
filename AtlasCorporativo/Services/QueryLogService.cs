using AtlasCorporativo.Models;

namespace AtlasCorporativo.Services;

/// <summary>
/// Serviço para registrar consultas de baixa confiança em CSV
/// </summary>
public class QueryLogService
{
    private readonly string _logFilePath;
    private readonly float _confidenceThreshold;
    private static readonly object _lockObject = new();

    public QueryLogService(string logDirectory = "logs", float confidenceThreshold = 0.5f)
    {
        _confidenceThreshold = confidenceThreshold;
        
        // Criar diretório de logs se não existir
        if (!Directory.Exists(logDirectory))
        {
            Directory.CreateDirectory(logDirectory);
        }

        _logFilePath = Path.Combine(logDirectory, $"low_confidence_queries_{DateTime.Now:yyyyMMdd}.csv");

        // Criar arquivo com cabeçalho se não existir
        if (!File.Exists(_logFilePath))
        {
            lock (_lockObject)
            {
                File.WriteAllText(_logFilePath, LowConfidenceQuery.GetCsvHeader() + Environment.NewLine);
            }
        }
    }

    /// <summary>
    /// Verifica se a consulta tem baixa confiança e registra se necessário
    /// </summary>
    public async Task LogIfLowConfidenceAsync(RagResponse response)
    {
        if (response.RetrievedDocuments.Count == 0)
        {
            await LogQueryAsync(response, "Nenhum documento encontrado");
            return;
        }

        var bestScore = response.RetrievedDocuments.Max(d => d.Score);

        if (bestScore < _confidenceThreshold)
        {
            await LogQueryAsync(response, $"Score abaixo do threshold ({_confidenceThreshold:F2})");
        }
    }

    /// <summary>
    /// Registra uma consulta no arquivo CSV
    /// </summary>
    private async Task LogQueryAsync(RagResponse response, string reason)
    {
        var logEntry = new LowConfidenceQuery
        {
            Question = response.Question,
            BestScore = response.RetrievedDocuments.Any() ? response.RetrievedDocuments.Max(d => d.Score) : 0f,
            DocumentsFound = response.RetrievedDocuments.Count,
            DocumentTitles = string.Join(" | ", response.RetrievedDocuments.Select(d => d.Title)),
            GeneratedAnswer = response.Answer.Length > 200 ? response.Answer.Substring(0, 200) + "..." : response.Answer,
            Reason = reason
        };

        try
        {
            lock (_lockObject)
            {
                File.AppendAllText(_logFilePath, logEntry.ToCsvLine() + Environment.NewLine);
            }

            Console.WriteLine($"\n??  Consulta de baixa confiança registrada: {reason}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n? Erro ao salvar log: {ex.Message}");
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// Obtém estatísticas dos logs
    /// </summary>
    public (int totalQueries, float avgScore, string filePath) GetStatistics()
    {
        if (!File.Exists(_logFilePath))
        {
            return (0, 0f, _logFilePath);
        }

        var lines = File.ReadAllLines(_logFilePath);
        var dataLines = lines.Skip(1).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

        if (dataLines.Length == 0)
        {
            return (0, 0f, _logFilePath);
        }

        // Parse scores (coluna 3)
        var scores = new List<float>();
        foreach (var line in dataLines)
        {
            var parts = line.Split(',');
            if (parts.Length >= 3 && float.TryParse(parts[2], out var score))
            {
                scores.Add(score);
            }
        }

        var avgScore = scores.Any() ? scores.Average() : 0f;

        return (dataLines.Length, avgScore, _logFilePath);
    }
}
