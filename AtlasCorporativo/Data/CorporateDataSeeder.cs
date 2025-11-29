using AtlasCorporativo.Models;

namespace AtlasCorporativo.Data;

/// <summary>
/// Dados corporativos de exemplo para popular o banco vetorial
/// </summary>
public static class CorporateDataSeeder
{
    public static List<CorporateDocument> GetSampleDocuments()
    {
        return new List<CorporateDocument>
        {
            new CorporateDocument
            {
                Id = "POL-001",
                Title = "Política de Férias",
                Category = "Recursos Humanos",
                Content = @"A política de férias da empresa estabelece que todo colaborador tem direito a 30 dias de férias após 12 meses de trabalho. 
                As férias podem ser divididas em até 3 períodos, sendo que um deles deve ter no mínimo 14 dias corridos. 
                O colaborador deve solicitar as férias com pelo menos 30 dias de antecedência através do sistema de RH.
                As férias podem ser convertidas parcialmente em abono pecuniário (venda de até 10 dias).",
                Metadata = new Dictionary<string, string>
                {
                    ["department"] = "RH",
                    ["last_updated"] = "2024-01-15"
                }
            },

            new CorporateDocument
            {
                Id = "POL-002",
                Title = "Política de Home Office",
                Category = "Recursos Humanos",
                Content = @"A empresa permite trabalho remoto (home office) para colaboradores elegíveis. 
                Colaboradores podem trabalhar até 3 dias por semana remotamente, mediante aprovação do gestor direto.
                Para solicitar home office, o colaborador deve fazer a requisição no sistema com 48 horas de antecedência.
                É obrigatória a presença no escritório às terças e quintas-feiras para reuniões de alinhamento.
                A empresa fornece vale internet de R$ 100,00 mensais para colaboradores em regime híbrido.",
                Metadata = new Dictionary<string, string>
                {
                    ["department"] = "RH",
                    ["last_updated"] = "2024-02-20"
                }
            },

            new CorporateDocument
            {
                Id = "TEC-001",
                Title = "Arquitetura de Microsserviços",
                Category = "Tecnologia",
                Content = @"Nossa arquitetura corporativa é baseada em microsserviços utilizando .NET 8 e Docker.
                Cada microsserviço deve ser independente, ter seu próprio banco de dados e comunicar-se via APIs REST ou mensageria RabbitMQ.
                Todos os serviços devem implementar health checks, logging estruturado (Serilog) e observabilidade (OpenTelemetry).
                O padrão de autenticação é OAuth 2.0 com JWT tokens.
                CI/CD é realizado via Azure DevOps com pipelines automatizados.",
                Metadata = new Dictionary<string, string>
                {
                    ["department"] = "TI",
                    ["last_updated"] = "2024-03-01"
                }
            },

            new CorporateDocument
            {
                Id = "TEC-002",
                Title = "Padrões de Desenvolvimento",
                Category = "Tecnologia",
                Content = @"Todos os projetos devem seguir os padrões estabelecidos:
                - Clean Architecture com separação clara de camadas
                - DDD (Domain-Driven Design) para regras de negócio complexas
                - Repository Pattern para acesso a dados
                - CQRS para operações de leitura e escrita segregadas
                - Testes unitários obrigatórios com cobertura mínima de 80%
                - Code Review obrigatório antes de merge na branch main
                - Documentação de APIs usando OpenAPI/Swagger",
                Metadata = new Dictionary<string, string>
                {
                    ["department"] = "TI",
                    ["last_updated"] = "2024-02-15"
                }
            },

            new CorporateDocument
            {
                Id = "FIN-001",
                Title = "Política de Reembolso de Despesas",
                Category = "Financeiro",
                Content = @"A empresa reembolsa despesas corporativas mediante apresentação de nota fiscal.
                Despesas elegíveis incluem: transporte, alimentação em viagens, hospedagem e materiais de trabalho.
                O limite diário para alimentação em viagens é de R$ 150,00.
                Todas as despesas devem ser lançadas no sistema financeiro em até 15 dias após a ocorrência.
                Reembolsos são processados até o 5º dia útil após aprovação do gestor.
                Despesas acima de R$ 1.000,00 requerem aprovação da diretoria.",
                Metadata = new Dictionary<string, string>
                {
                    ["department"] = "Financeiro",
                    ["last_updated"] = "2024-01-10"
                }
            },

            new CorporateDocument
            {
                Id = "SEG-001",
                Title = "Política de Segurança da Informação",
                Category = "Segurança",
                Content = @"A segurança da informação é prioridade máxima. Todos os colaboradores devem:
                - Utilizar senhas fortes com no mínimo 12 caracteres, incluindo letras, números e símbolos
                - Ativar autenticação multifator (MFA) em todos os sistemas corporativos
                - Não compartilhar credenciais sob nenhuma circunstância
                - Reportar imediatamente qualquer incidente de segurança ao time de Cyber Security
                - Realizar treinamento de segurança anualmente
                - Não utilizar dispositivos USB não autorizados
                - Manter sistemas e softwares sempre atualizados",
                Metadata = new Dictionary<string, string>
                {
                    ["department"] = "Segurança",
                    ["last_updated"] = "2024-03-10"
                }
            },

            new CorporateDocument
            {
                Id = "BEN-001",
                Title = "Pacote de Benefícios",
                Category = "Recursos Humanos",
                Content = @"A empresa oferece um pacote completo de benefícios:
                - Plano de saúde (70% custeado pela empresa)
                - Plano odontológico
                - Vale refeição de R$ 35,00/dia
                - Vale transporte ou estacionamento
                - Seguro de vida
                - Gympass/Wellhub para academias
                - Convênio com farmácias (15% de desconto)
                - PLR (Participação nos Lucros e Resultados) anual baseado em metas
                - Day off no aniversário
                - Licença paternidade estendida (20 dias)",
                Metadata = new Dictionary<string, string>
                {
                    ["department"] = "RH",
                    ["last_updated"] = "2024-01-05"
                }
            },

            new CorporateDocument
            {
                Id = "TRE-001",
                Title = "Programa de Treinamento e Desenvolvimento",
                Category = "Recursos Humanos",
                Content = @"A empresa investe no desenvolvimento contínuo dos colaboradores:
                - Orçamento anual de R$ 5.000,00 por colaborador para cursos e certificações
                - Parcerias com plataformas de ensino (Alura, Pluralsight, Udemy Business)
                - Programa de mentoria interno
                - Tech Talks mensais com especialistas
                - Incentivo para participação em conferências e eventos da área
                - Reembolso de 100% para certificações reconhecidas internacionalmente (AWS, Azure, etc.)
                - Horas de estudo durante expediente (4h/semana)",
                Metadata = new Dictionary<string, string>
                {
                    ["department"] = "RH",
                    ["last_updated"] = "2024-02-01"
                }
            }
        };
    }
}
