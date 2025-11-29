namespace AtlasCorporativo.Models;

/// <summary>
/// Configurações do Qdrant vindas do appsettings.json
/// </summary>
public class QdrantSettings
{
    /// <summary>
    /// Endereço do servidor Qdrant (IP ou hostname).
    /// Exemplo: "localhost" para desenvolvimento local ou "qdrant.example.com" para produção.
    /// </summary>
    public string Host { get; set; } = "localhost";

    /// <summary>
    /// Porta gRPC do Qdrant para comunicação de alto desempenho.
    /// Porta padrão gRPC: 6334 (HTTP/REST usa porta 6333).
    /// </summary>
    public int Port { get; set; } = 6334;

    /// <summary>
    /// Nome da collection/coleção no Qdrant onde os vetores serão armazenados.
    /// Funciona como o nome da "tabela" no banco de dados vetorial.
    /// </summary>
    public string CollectionName { get; set; } = "corporate_knowledge";

    /// <summary>
    /// Dimensionalidade dos vetores de embeddings (quantidade de números em cada vetor).
    /// Este valor DEVE corresponder à dimensão do modelo de embeddings usado.
    /// Exemplo: all-MiniLM-L6-v2 gera vetores de 384 dimensões.
    /// </summary>
    public uint VectorSize { get; set; } = 384;
}

/// <summary>
/// Configurações do Llama vindas do appsettings.json
/// </summary>
public class LlamaSettings
{
    /// <summary>
    /// URL base do servidor Ollama que hospeda os modelos LLM.
    /// Ollama usa a porta 11434 por padrão, mas o docker-compose mapeia para 8080.
    /// Exemplo: "http://localhost:8080" ou "http://ollama-server:11434"
    /// </summary>
    public string BaseUrl { get; set; } = "http://localhost:8080";

    /// <summary>
    /// Nome e versão do modelo Llama a ser utilizado pelo Ollama.
    /// Formato: "modelo:versão" (ex: "llama3.2:1b", "llama3.1:8b", "llama3.1:70b").
    /// Modelos menores (1b, 3b) são mais rápidos mas menos precisos.
    /// Modelos maiores (8b, 70b) geram respostas de melhor qualidade.
    /// </summary>
    public string Model { get; set; } = "llama3.2:1b";

    /// <summary>
    /// Número máximo de tokens que o modelo pode gerar em uma resposta.
    /// Valores menores (256-512) = respostas mais curtas e focadas.
    /// Valores maiores (1024-2048) = respostas mais detalhadas e longas.
    /// 1 token ? 0.75 palavras em inglês, ? 0.5 palavras em português.
    /// </summary>
    public int MaxTokens { get; set; } = 512;

    /// <summary>
    /// Controla a aleatoriedade/criatividade das respostas do modelo (0.0 a 2.0).
    /// - 0.0 a 0.3: Respostas determinísticas e focadas (ideal para RAG/documentação)
    /// - 0.4 a 0.7: Equilíbrio entre criatividade e precisão
    /// - 0.8 a 1.5: Respostas mais criativas e variadas
    /// - 1.6 a 2.0: Muito aleatório, pode gerar respostas incoerentes
    /// </summary>
    public float Temperature { get; set; } = 0.7f;
}

/// <summary>
/// Configurações do serviço de embeddings
/// </summary>
public class EmbeddingSettings
{
    /// <summary>
    /// URL base do serviço Hugging Face Text Embeddings Inference (TEI).
    /// Este serviço converte texto em vetores numéricos (embeddings) para busca semântica.
    /// Exemplo: "http://localhost:8081" para desenvolvimento local.
    /// </summary>
    public string BaseUrl { get; set; } = "http://localhost:8081";

    /// <summary>
    /// Nome do modelo de embeddings hospedado no serviço TEI.
    /// Este valor é informativo - o modelo real é definido no container Docker.
    /// Exemplo: "all-MiniLM-L6-v2" gera vetores de 384 dimensões, balanceado entre velocidade e qualidade.
    /// Outros modelos: "all-mpnet-base-v2" (768 dim), "multilingual-e5-large" (1024 dim, multilíngue).
    /// </summary>
    public string Model { get; set; } = "all-MiniLM-L6-v2";
}
