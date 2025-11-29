using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AtlasCorporativo.Data;
using AtlasCorporativo.Models;
using AtlasCorporativo.Services;
using System.Text;

namespace AtlasCorporativo;

class Program
{
    static async Task Main(string[] args)
    {
        // Configurar encoding UTF-8 para suportar emojis no console
        Console.OutputEncoding = Encoding.UTF8;
        //Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║   🤖 POC - ORÁCULO CORPORATIVO COM RAG (Qdrant + Llama)     ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        var host = CreateHostBuilder(args).Build();

        using var scope = host.Services.CreateScope();
        var services = scope.ServiceProvider;

        try
        {
            await RunApplicationAsync(services);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Erro fatal: {ex.Message}");
            Console.WriteLine($"Stack: {ex.StackTrace}");
        }

        Console.WriteLine("\n\n👋 Encerrando aplicação...");
    }

    static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                // Configurações
                services.Configure<QdrantSettings>(context.Configuration.GetSection("Qdrant"));
                services.Configure<LlamaSettings>(context.Configuration.GetSection("Llama"));
                services.Configure<EmbeddingSettings>(context.Configuration.GetSection("EmbeddingService"));

                // HttpClients
                services.AddHttpClient<IEmbeddingService, LocalEmbeddingService>();
                services.AddHttpClient<ILlmService, LocalLlamaService>();

                // Services
                services.AddSingleton<IVectorStoreService, QdrantVectorStoreService>();
                services.AddSingleton<IRerankingService, SimpleRerankingService>();
                services.AddSingleton<ConversationHistoryService>();
                services.AddSingleton<QueryLogService>();
                services.AddSingleton<RagOrchestrator>();
            });

    static async Task RunApplicationAsync(IServiceProvider services)
    {
        var vectorStore = services.GetRequiredService<IVectorStoreService>();
        var ragOrchestrator = services.GetRequiredService<RagOrchestrator>();
        var queryLogService = services.GetRequiredService<QueryLogService>();

        Console.WriteLine("⚙️  Verificando conexão com os serviços...\n");

        // Menu principal
        while (true)
        {
            Console.WriteLine("\n" + new string('=', 70));
            Console.WriteLine("📋 MENU PRINCIPAL");
            Console.WriteLine(new string('=', 70));
            Console.WriteLine("1. Inicializar banco vetorial");
            Console.WriteLine("2. Carregar documentos corporativos (seed)");
            Console.WriteLine("3. Fazer pergunta (RAG)");
            Console.WriteLine("4. Fazer pergunta com streaming (tempo real)");
            Console.WriteLine("5. Ver histórico de conversação");
            Console.WriteLine("6. Limpar histórico de conversação");
            Console.WriteLine("7. Reinicializar banco (deletar e recriar)");
            Console.WriteLine("8. Ver estatísticas de consultas de baixa confiança");
            Console.WriteLine("9. Sair");
            Console.WriteLine(new string('=', 70));
            Console.Write("\n👉 Escolha uma opção: ");

            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    await InitializeVectorStore(vectorStore);
                    break;
                case "2":
                    await SeedDocuments(vectorStore);
                    break;
                case "3":
                    await AskQuestion(ragOrchestrator);
                    break;
                case "4":
                    await AskQuestionWithStreaming(ragOrchestrator);
                    break;
                case "5":
                    ShowConversationHistory(ragOrchestrator);
                    break;
                case "6":
                    ClearConversationHistory(ragOrchestrator);
                    break;
                case "7":
                    await ReinitializeVectorStore(vectorStore);
                    break;
                case "8":
                    ShowLowConfidenceStats(queryLogService);
                    break;
                case "9":
                    return;
                default:
                    Console.WriteLine("❌ Opção inválida!");
                    break;
            }
        }
    }

    static async Task InitializeVectorStore(IVectorStoreService vectorStore)
    {
        Console.WriteLine("\n🔧 Inicializando banco vetorial...");
        try
        {
            await vectorStore.InitializeCollectionAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro: {ex.Message}");
            Console.WriteLine("💡 Certifique-se de que o Qdrant está rodando: docker-compose up -d");
        }
    }

    static async Task SeedDocuments(IVectorStoreService vectorStore)
    {
        Console.WriteLine("\n📚 Carregando documentos corporativos...");
        
        try
        {
            var documents = CorporateDataSeeder.GetSampleDocuments();
            Console.WriteLine($"📄 Total de documentos: {documents.Count}\n");

            await vectorStore.IndexDocumentsAsync(documents);

            Console.WriteLine($"\n✅ {documents.Count} documentos indexados com sucesso!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro ao indexar documentos: {ex.Message}");
            Console.WriteLine("💡 Verifique se o serviço de embeddings está rodando.");
        }
    }

    static async Task AskQuestion(RagOrchestrator ragOrchestrator)
    {
        Console.WriteLine("\n" + new string('=', 70));
        Console.WriteLine("💬 MODO CONSULTA - Pergunte ao Oráculo Corporativo");
        Console.WriteLine(new string('=', 70));
        Console.WriteLine("Exemplos de perguntas:");
        Console.WriteLine("  - Qual a política de férias da empresa?");
        Console.WriteLine("  - Como funciona o home office?");
        Console.WriteLine("  - Quais são os benefícios oferecidos?");
        Console.WriteLine("  - Como solicitar reembolso de despesas?");
        Console.WriteLine("  - Quais padrões de desenvolvimento devo seguir?");
        Console.WriteLine(new string('=', 70));

        while (true)
        {
            Console.Write("\n❓ Sua pergunta (ou 'voltar' para menu): ");
            var question = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(question) || question.ToLower() == "voltar")
                break;

            try
            {
                var response = await ragOrchestrator.AskQuestionAsync(question);

                Console.WriteLine("\n" + new string('═', 70));
                Console.WriteLine("🤖 RESPOSTA DO ORÁCULO:");
                Console.WriteLine(new string('═', 70));
                Console.WriteLine(response.Answer);
                Console.WriteLine(new string('═', 70));
                Console.WriteLine($"⏱️  Tempo de processamento: {response.ProcessingTime.TotalSeconds:F2}s");
                Console.WriteLine($"📊 Documentos consultados: {response.RetrievedDocuments.Count}");
                
                // Exibir confiança
                if (response.RetrievedDocuments.Any())
                {
                    var bestScore = response.RetrievedDocuments.Max(d => d.Score);
                    var confidence = bestScore >= 0.5f ? "✅ Alta" : "⚠️  Baixa";
                    Console.WriteLine($"🎯 Confiança: {confidence} (Score: {bestScore:F3})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Erro ao processar pergunta: {ex.Message}");
                Console.WriteLine("💡 Verifique se todos os serviços (Qdrant, Llama, Embeddings) estão rodando.");
            }
        }
    }

    static async Task AskQuestionWithStreaming(RagOrchestrator ragOrchestrator)
    {
        Console.WriteLine("\n" + new string('=', 70));
        Console.WriteLine("💬 MODO CONSULTA COM STREAMING - Resposta em Tempo Real");
        Console.WriteLine(new string('=', 70));
        Console.WriteLine("Exemplos de perguntas:");
        Console.WriteLine("  - Qual a política de férias da empresa?");
        Console.WriteLine("  - Como funciona o home office?");
        Console.WriteLine("  - Quais são os benefícios oferecidos?");
        Console.WriteLine(new string('=', 70));

        while (true)
        {
            Console.Write("\n❓ Sua pergunta (ou 'voltar' para menu): ");
            var question = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(question) || question.ToLower() == "voltar")
                break;

            try
            {
                var startTime = DateTime.UtcNow;
                
                // Processar com streaming
                await foreach (var chunk in ragOrchestrator.AskQuestionStreamAsync(question))
                {
                    // Chunks já são exibidos pelo RagOrchestrator
                }

                var processingTime = DateTime.UtcNow - startTime;
                Console.WriteLine($"\n⏱️  Tempo de processamento: {processingTime.TotalSeconds:F2}s");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Erro ao processar pergunta: {ex.Message}");
                Console.WriteLine("💡 Verifique se todos os serviços estão rodando.");
            }
        }
    }

    static async Task ReinitializeVectorStore(IVectorStoreService vectorStore)
    {
        Console.WriteLine("\n⚠️  ATENÇÃO: Isso vai deletar todos os dados!");
        Console.Write("Confirma? (s/n): ");
        var confirm = Console.ReadLine();

        if (confirm?.ToLower() == "s")
        {
            try
            {
                await vectorStore.DeleteCollectionAsync();
                await vectorStore.InitializeCollectionAsync();
                Console.WriteLine("✅ Banco vetorial reinicializado!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro: {ex.Message}");
            }
        }
    }

    static void ShowConversationHistory(RagOrchestrator ragOrchestrator)
    {
        Console.WriteLine("\n" + new string('=', 70));
        Console.WriteLine("📜 HISTÓRICO DE CONVERSAÇÃO");
        Console.WriteLine(new string('=', 70));

        var history = ragOrchestrator.GetConversationHistory();
        var turns = history.GetHistory();

        if (turns.Count == 0)
        {
            Console.WriteLine("📭 Nenhuma conversa registrada ainda.");
        }
        else
        {
            Console.WriteLine($"📊 Total de interações: {turns.Count}\n");

            for (int i = 0; i < turns.Count; i++)
            {
                var turn = turns[i];
                Console.WriteLine($"[Interação {i + 1}] - {turn.Timestamp:HH:mm:ss}");
                Console.WriteLine($"❓ Pergunta: {turn.Question}");
                Console.WriteLine($"💬 Resposta: {TruncateForDisplay(turn.Answer, 150)}");
                Console.WriteLine(new string('-', 70));
            }
        }

        Console.WriteLine(new string('=', 70));
    }

    static void ClearConversationHistory(RagOrchestrator ragOrchestrator)
    {
        Console.Write("\n⚠️  Deseja limpar todo o histórico de conversação? (s/n): ");
        var confirm = Console.ReadLine();

        if (confirm?.ToLower() == "s")
        {
            ragOrchestrator.GetConversationHistory().Clear();
            Console.WriteLine("✅ Histórico limpo com sucesso!");
        }
    }

    static string TruncateForDisplay(string text, int maxLength)
    {
        if (text.Length <= maxLength) return text;
        return text.Substring(0, maxLength) + "...";
    }

    static void ShowLowConfidenceStats(QueryLogService queryLogService)
    {
        Console.WriteLine("\n" + new string('=', 70));
        Console.WriteLine("📊 ESTATÍSTICAS DE CONSULTAS DE BAIXA CONFIANÇA");
        Console.WriteLine(new string('=', 70));

        var (totalQueries, avgScore, filePath) = queryLogService.GetStatistics();

        if (totalQueries == 0)
        {
            Console.WriteLine("✅ Nenhuma consulta de baixa confiança registrada hoje!");
        }
        else
        {
            Console.WriteLine($"📝 Total de consultas registradas: {totalQueries}");
            Console.WriteLine($"📈 Score médio: {avgScore:F3}");
            Console.WriteLine($"📁 Arquivo: {filePath}");
            Console.WriteLine($"\n💡 Este arquivo pode ser usado pela equipe de dados para:");
            Console.WriteLine("   - Identificar gaps de conhecimento");
            Console.WriteLine("   - Criar novos documentos corporativos");
            Console.WriteLine("   - Melhorar o treinamento do modelo");
        }

        Console.WriteLine(new string('=', 70));
    }
}
