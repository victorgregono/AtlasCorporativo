namespace AtlasCorporativo.Models;

/// <summary>
/// Representa uma consulta de baixa confiança para análise futura
/// </summary>
public class LowConfidenceQuery
{
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public required string Question { get; set; }
    public float BestScore { get; set; }
    public int DocumentsFound { get; set; }
    public string DocumentTitles { get; set; } = string.Empty;
    public string GeneratedAnswer { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;

    public string ToCsvLine()
    {
        // Escapar aspas para formato CSV
        var escapedQuestion = EscapeCsv(Question);
        var escapedTitles = EscapeCsv(DocumentTitles);
        var escapedAnswer = EscapeCsv(GeneratedAnswer);
        var escapedReason = EscapeCsv(Reason);

        return $"{Timestamp:yyyy-MM-dd HH:mm:ss},{escapedQuestion},{BestScore:F3},{DocumentsFound},{escapedTitles},{escapedAnswer},{escapedReason}";
    }

    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
            return "\"\"";

        // Se contém vírgula, aspas ou quebra de linha, envolve em aspas
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return $"\"{value}\"";
    }

    public static string GetCsvHeader()
    {
        return "Timestamp,Question,BestScore,DocumentsFound,DocumentTitles,GeneratedAnswer,Reason";
    }
}
