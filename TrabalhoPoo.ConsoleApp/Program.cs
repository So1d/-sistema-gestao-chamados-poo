using System;
using System.Collections.Generic;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;
using TrabalhoPoo.Domain.Exceptions;
using TrabalhoPoo.Domain.Interfaces;
using TrabalhoPoo.Domain.Strategies;
using TrabalhoPoo.Application.Strategies;
using TrabalhoPoo.Infrastructure.Strategies;

namespace TrabalhoPoo.ConsoleApp;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("===============================================================================");
        Console.WriteLine("     SISTEMA DE GESTÃO DE CHAMADOS, ATENDIMENTO TÉCNICO E MANUTENÇÃO           ");
        Console.WriteLine("                      TRABALHO DE POO - CLER E LUIS FELIPE                     ");
        Console.WriteLine("===============================================================================");
        Console.ResetColor();

        // Inicialização de Dados Compartilhados
        var setorAdmin = new Setor("Administrativo Financeiro", "ADM", ehCritico: false);
        var setorServidores = new Setor("Central de Servidores e T.I.", "TI-SERVER", ehCritico: true);
        var setorAulas = new Setor("Laboratório de Informática 03", "LAB-03", ehCritico: false);

        var computadorPadrao = new Computador("REQ-101", "Desktop Dell OptiPlex", setorAdmin, DateTime.Now.AddMonths(-18), 12, "Intel Core i5", 8, "Windows 11 PRO");
        var servidorWeb = new Computador("REQ-202", "Servidor Web Principal", setorServidores, DateTime.Now.AddMonths(-6), 24, "AMD EPYC 32-Core", 128, "Ubuntu Server 24.04 LTS", ehServidor: true);
        var projetorEpson = new Projetor("REQ-303", "Projetor Epson PowerLite", setorAulas, DateTime.Now.AddMonths(-3), 12, 1000, 150); // lampada 150h uso, limite 1000h
        var impressoraSetor = new Impressora("REQ-404", "Impressora HP LaserJet Enterprise", setorServidores, DateTime.Now.AddMonths(-25), 24, "Laser", 52000); // >50k impressões em setor crítico

        var servicoNuvem = new ServicoTerceirizado("CONT-999", "AWS Support Enterprise", "Hospedagem e Cloud Pública", DateTime.Now.AddMonths(-5), DateTime.Now.AddMonths(7), 4);

        var tecnico1 = new Tecnico("TEC-01", "João da Silva", ativo: true);
        var tecnico2 = new Tecnico("TEC-02", "Maria Oliveira", ativo: true);
        var tecnicoInativo = new Tecnico("TEC-03", "Pedro Souza", ativo: false);

        var equipeSuporte = new EquipeTecnica("Equipe de Suporte Nível 1", "Hardware e Periféricos");
        equipeSuporte.AdicionarMembro(tecnico1);
        equipeSuporte.AdicionarMembro(tecnico2);

        var equipeRedes = new EquipeTecnica("Equipe de Infraestrutura e Redes", "Redes e Servidores");
        equipeRedes.AdicionarMembro(tecnico2);

        // Inicialização de Estratégias
        var prioridadeBase = new CalculoPrioridadeBase();
        var prioridadeSetorCritico = new CalculoPrioridadeSetorCritico();
        var prioridadeGarantia = new CalculoPrioridadeGarantia();

        var triagemAuto = new TriagemAutomaticaCompleta();
        var triagemManual = new TriagemManualObrigatoria();

        var reaberturaPermissiva = new PoliticaReaberturaPermissiva();
        var reaberturaRestrita = new PoliticaReaberturaRestritaPrazo(7);

        var reportSimplificado = new RelatorioTecnicoSimplificado();
        var reportDetalhado = new RelatorioTecnicoDetalhado();

        var auditLog = new RegistroHistoricoMemoria();
        var consoleLog = new RegistroHistoricoConsole();

        // Configuração de dicionário para seleção de equipes por categoria
        var mapaEquipes = new Dictionary<CategoriaChamado, EquipeTecnica>
        {
            { CategoriaChamado.Hardware, equipeSuporte },
            { CategoriaChamado.Redes, equipeRedes },
            { CategoriaChamado.Infraestrutura, equipeRedes }
        };
        var selecaoEquipeCat = new SelecaoEquipePorCategoria(mapaEquipes);
        var selecaoEquipeSetor = new SelecaoEquipePorSetor(equipeRedes, equipeSuporte);


        // =========================================================================
        // CENÁRIO 1: Fluxo Feliz de Chamado Simples
        // =========================================================================
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n>>> CENÁRIO 1: Chamado simples aberto, triado, encaminhado, diagnosticado, resolvido e encerrado corretamente.");
        Console.ResetColor();

        try
        {
            var dataAbertura = DateTime.Now;
            // Abertura
            var chamado1 = new Chamado(
                protocolo: "CH-2026-001",
                solicitante: "Luis Felipe",
                setorOrigem: setorAdmin,
                equipamentoRelacionado: computadorPadrao,
                descricaoProblema: "Computador muito lento e travando na inicialização.",
                dataAbertura: dataAbertura,
                categoria: CategoriaChamado.Hardware,
                prioridadeInicial: NivelPrioridade.Media
            );
            Console.WriteLine($"[1/6] Chamado {chamado1.Protocolo} criado com situação: {chamado1.SituacaoAtual}");

            // Triagem Automática
            chamado1.Triar(dataAbertura.AddMinutes(5), triagemAuto, "Robô de Triagem");
            Console.WriteLine($"[2/6] Chamado triado para: {chamado1.SituacaoAtual}");

            // Encaminhar
            var equipeAlocada = selecaoEquipeCat.SelecionarEquipeResponsavel(chamado1);
            chamado1.Encaminhar(dataAbertura.AddMinutes(10), equipeAlocada, "Supervisor TI");
            Console.WriteLine($"[3/6] Chamado encaminhado para a equipe: {chamado1.EquipeResponsavel.Nome}");

            // Vincular Técnico
            chamado1.VincularTecnico(dataAbertura.AddMinutes(15), tecnico1, "Supervisor TI");
            Console.WriteLine($"[4/6] Técnico {chamado1.TecnicoResponsavel.Nome} vinculado.");

            // Iniciar Diagnóstico
            chamado1.IniciarDiagnostico(dataAbertura.AddMinutes(20), tecnico1.Nome);
            chamado1.RegistrarDiagnostico("Memória RAM insuficiente para as tarefas administrativas atuais.");
            Console.WriteLine($"[5/6] Diagnóstico registrado: \"{chamado1.Diagnostico}\"");

            // Iniciar Manutenção
            chamado1.IniciarManutencao(dataAbertura.AddMinutes(30), tecnico1.Nome);
            
            // Resolver
            chamado1.Resolver(dataAbertura.AddHours(2), "Adicionado pente extra de 8GB RAM. Testes de estresse executados com sucesso.", tecnico1.Nome);
            Console.WriteLine($"[6/6] Chamado resolvido! Solução: \"{chamado1.Solucao}\"");

            // Encerrar
            chamado1.Encerrar(dataAbertura.AddHours(3), "Luis Felipe (Solicitante)");
            Console.WriteLine($"[FIM] Situação final do chamado: {chamado1.SituacaoAtual}");

            // Imprime relatório final detalhado (Polimorfismo de Relatório)
            Console.WriteLine(reportDetalhado.GerarRelatorio(chamado1));
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Erro no Cenário 1: {ex.Message}");
            Console.ResetColor();
        }


        // =========================================================================
        // CENÁRIO 2: Chamado Recusado por Falta de Informações & Validações de Regra de Negócio
        // =========================================================================
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n>>> CENÁRIO 2: Validações de regras obrigatórias e chamado recusado por falta de informações.");
        Console.ResetColor();

        // Tentativa de R1: registrar chamado sem solicitante, setor, equipamento ou descrição
        Console.WriteLine("-> Testando R1: Registrar sem solicitante...");
        try
        {
            var chamadoInvalido = new Chamado("CH-ERR", "", setorAdmin, computadorPadrao, "Problema", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Baixa);
        }
        catch (RegraNegocioException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [VALIDAÇÃO OK] Impedido: {ex.Message}");
            Console.ResetColor();
        }

        // Tentativa de R2: registrar chamado para equipamento inativo
        Console.WriteLine("-> Testando R2: Registrar para equipamento inativo...");
        try
        {
            computadorPadrao.Ativo = false;
            var chamadoInvalido = new Chamado("CH-ERR", "Cler", setorAdmin, computadorPadrao, "Problema", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Baixa);
        }
        catch (RegraNegocioException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [VALIDAÇÃO OK] Impedido: {ex.Message}");
            Console.ResetColor();
        }
        finally
        {
            computadorPadrao.Ativo = true; // restaura estado
        }

        // Criar chamado válido para recusa
        try
        {
            var chamado2 = new Chamado(
                protocolo: "CH-2026-002",
                solicitante: "Cler",
                setorOrigem: setorAulas,
                equipamentoRelacionado: projetorEpson,
                descricaoProblema: "Projetor não liga.",
                dataAbertura: DateTime.Now,
                categoria: CategoriaChamado.Hardware,
                prioridadeInicial: NivelPrioridade.Baixa
            );

            Console.WriteLine($"Chamado {chamado2.Protocolo} criado. Situação: {chamado2.SituacaoAtual}");

            // Triagem manual (R4: aprovar sem triagem se ela for obrigatória)
            Console.WriteLine("-> Testando R4: Aprovar sem triar...");
            try
            {
                chamado2.Aprovar(DateTime.Now, "Supervisor", triagemPreviaRealizada: false);
            }
            catch (RegraNegocioException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [VALIDAÇÃO OK] Impedido: {ex.Message}");
                Console.ResetColor();
            }

            // Triar para triagem manual
            chamado2.Triar(DateTime.Now.AddMinutes(5), triagemManual, "Supervisor");
            Console.WriteLine($"Chamado colocado em triagem: {chamado2.SituacaoAtual}");

            // Recusar sem justificativa (R5)
            Console.WriteLine("-> Testando R5: Recusar sem justificativa...");
            try
            {
                chamado2.Recusar(DateTime.Now.AddMinutes(10), "", "Supervisor TI");
            }
            catch (RegraNegocioException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [VALIDAÇÃO OK] Impedido: {ex.Message}");
                Console.ResetColor();
            }

            // Recusar com justificativa
            chamado2.Recusar(DateTime.Now.AddMinutes(10), "Equipamento não se encontra fisicamente na sala informada.", "Supervisor TI");
            Console.WriteLine($"Chamado recusado com sucesso. Situação: {chamado2.SituacaoAtual}");

            // Testando R11: encerrar chamado que não está resolvido
            Console.WriteLine("-> Testando R11: Encerrar chamado recusado/não resolvido...");
            try
            {
                chamado2.Encerrar(DateTime.Now.AddMinutes(15), "Supervisor TI");
            }
            catch (RegraNegocioException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [VALIDAÇÃO OK] Impedido: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine(reportSimplificado.GerarRelatorio(chamado2));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado no Cenário 2: {ex.Message}");
        }


        // =========================================================================
        // CENÁRIO 3: Chamado Crítico & Regras Adicionais (R20)
        // =========================================================================
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n>>> CENÁRIO 3: Chamado crítico com prioridade maior por afetar atividade essencial.");
        Console.ResetColor();

        try
        {
            // Criar chamado para o Servidor Web (ehServidor = true, setorServidores ehCritico = true)
            var chamado3 = new Chamado(
                protocolo: "CH-2026-003",
                solicitante: "Sysadmin",
                setorOrigem: setorServidores,
                equipamentoRelacionado: servidorWeb,
                descricaoProblema: "Servidor Web fora do ar - erro 502 bad gateway.",
                dataAbertura: DateTime.Now,
                categoria: CategoriaChamado.Redes,
                prioridadeInicial: NivelPrioridade.Alta
            );

            Console.WriteLine($"Chamado {chamado3.Protocolo} criado. Prioridade inicial: {chamado3.PrioridadeInicial}");

            // Aplica estratégia de prioridade para Setor Crítico
            chamado3.AplicarEstrategiaPrioridade(prioridadeSetorCritico);
            Console.WriteLine($"Prioridade após aplicar estratégia Setor Crítico: {chamado3.PrioridadeAtual}");

            // Testando R20 (Regra Adicional 4): Tentar forçar prioridade crítica para chamado administrativo comum
            Console.WriteLine("-> Testando R20: Aplicar prioridade Crítica em setor e equipamento não-críticos...");
            var chamadoAdmin = new Chamado(
                protocolo: "CH-2026-ADM",
                solicitante: "Secretária",
                setorOrigem: setorAdmin,
                equipamentoRelacionado: computadorPadrao,
                descricaoProblema: "Configuração de impressora local.",
                dataAbertura: DateTime.Now,
                categoria: CategoriaChamado.Software,
                prioridadeInicial: NivelPrioridade.Baixa
            );

            try
            {
                // Estratégia de setor crítico retornaria prioridade normal, mas se tentarmos forçar a Crítica:
                chamadoAdmin.AplicarEstrategiaPrioridade(new TestCalculoPrioridadeForcarCritica());
            }
            catch (RegraNegocioException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [VALIDAÇÃO OK] R20 Impediu: {ex.Message}");
                Console.ResetColor();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no Cenário 3: {ex.Message}");
        }


        // =========================================================================
        // CENÁRIO 4: Chamado que entra em espera por necessidade de peça (e R8, R17)
        // =========================================================================
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n>>> CENÁRIO 4: Chamado em espera por necessidade de peça.");
        Console.ResetColor();

        try
        {
            var dataAbertura = DateTime.Now;
            var chamado4 = new Chamado(
                protocolo: "CH-2026-004",
                solicitante: "Professor",
                setorOrigem: setorAulas,
                equipamentoRelacionado: projetorEpson,
                descricaoProblema: "Lâmpada do projetor piscando vermelho e apagando.",
                dataAbertura: dataAbertura,
                categoria: CategoriaChamado.Hardware,
                prioridadeInicial: NivelPrioridade.Media
            );

            // Fluxo até o diagnóstico
            chamado4.Triar(dataAbertura.AddMinutes(5), triagemAuto, "Robô");
            chamado4.Encaminhar(dataAbertura.AddMinutes(10), equipeSuporte, "Supervisor");
            chamado4.VincularTecnico(dataAbertura.AddMinutes(15), tecnico2, "Supervisor");
            chamado4.IniciarDiagnostico(dataAbertura.AddMinutes(20), tecnico2.Nome);

            // Testando R8: Iniciar manutenção sem diagnóstico
            Console.WriteLine("-> Testando R8: Iniciar manutenção sem laudo de diagnóstico...");
            try
            {
                chamado4.IniciarManutencao(dataAbertura.AddMinutes(25), tecnico2.Nome);
            }
            catch (RegraNegocioException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [VALIDAÇÃO OK] Impedido: {ex.Message}");
                Console.ResetColor();
            }

            // Registra o laudo
            chamado4.RegistrarDiagnostico("Lâmpada do projetor queimou por tempo de uso.");

            // Testando R17 (Regra Adicional 1): ProjetorEpson está em garantia ativa (adquirido há 3 meses, garantia de 12 meses).
            // Tentar iniciar manutenção física local sem autorização do fabricante.
            Console.WriteLine("-> Testando R17: Iniciar manutenção de equipamento em garantia sem autorização especial...");
            try
            {
                chamado4.IniciarManutencao(dataAbertura.AddMinutes(25), tecnico2.Nome);
            }
            catch (RegraNegocioException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [VALIDAÇÃO OK] R17 Impediu: {ex.Message}");
                Console.ResetColor();
            }

            // Concede a autorização do fabricante
            Console.WriteLine("Concedendo autorização especial do fabricante...");
            chamado4.RegistrarAutorizacaoFabricante();

            // Testando R9: Aguardar peça sem informar o nome da peça
            Console.WriteLine("-> Testando R9: Marcar aguardando peça sem especificar a peça...");
            try
            {
                chamado4.MarcarAguardandoPeca(dataAbertura.AddMinutes(30), "", tecnico2.Nome);
            }
            catch (RegraNegocioException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [VALIDAÇÃO OK] Impedido: {ex.Message}");
                Console.ResetColor();
            }

            // Solicita a peça corretamente
            chamado4.MarcarAguardandoPeca(dataAbertura.AddMinutes(30), "Lâmpada OSRAM Epson Powerlite S41", tecnico2.Nome);
            Console.WriteLine($"Chamado em espera: {chamado4.SituacaoAtual}. Peça: {chamado4.PecaNecessaria}");

            // Peça chegou, inicia manutenção e resolve
            chamado4.IniciarManutencao(dataAbertura.AddDays(3), tecnico2.Nome);
            chamado4.Resolver(dataAbertura.AddDays(3).AddHours(1), "Substituída lâmpada avariada pela nova recebida. Ajustado o foco do projetor.", tecnico2.Nome);
            chamado4.Encerrar(dataAbertura.AddDays(3).AddHours(2), "Professor");

            Console.WriteLine(reportSimplificado.GerarRelatorio(chamado4));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no Cenário 4: {ex.Message}");
        }


        // =========================================================================
        // CENÁRIO 5: Reabertura de Chamado Resolvido/Encerrado (R13, R19)
        // =========================================================================
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n>>> CENÁRIO 5: Chamado resolvido/encerrado que é reaberto com justificativa válida.");
        Console.ResetColor();

        try
        {
            var dataAbertura = DateTime.Now;
            var chamado5 = new Chamado(
                protocolo: "CH-2026-005",
                solicitante: "Cler",
                setorOrigem: setorAulas,
                equipamentoRelacionado: computadorPadrao,
                descricaoProblema: "Monitor piscando intermitente.",
                dataAbertura: dataAbertura,
                categoria: CategoriaChamado.Hardware,
                prioridadeInicial: NivelPrioridade.Media
            );

            // Resolve rápido
            chamado5.Triar(dataAbertura.AddMinutes(5), triagemAuto, "Robô");
            chamado5.Encaminhar(dataAbertura.AddMinutes(10), equipeSuporte, "Supervisor");
            chamado5.VincularTecnico(dataAbertura.AddMinutes(15), tecnico1, "Supervisor");
            chamado5.IniciarDiagnostico(dataAbertura.AddMinutes(20), tecnico1.Nome);
            chamado5.RegistrarDiagnostico("Cabo HDMI folgado.");
            chamado5.IniciarManutencao(dataAbertura.AddMinutes(25), tecnico1.Nome);
            chamado5.Resolver(dataAbertura.AddMinutes(40), "Cabo HDMI reconectado firmemente.", tecnico1.Nome);
            chamado5.Encerrar(dataAbertura.AddMinutes(50), "Cler");

            Console.WriteLine($"Chamado {chamado5.Protocolo} encerrado. Situação: {chamado5.SituacaoAtual}");

            // Testando R13: Reabrir chamado sem justificativa
            Console.WriteLine("-> Testando R13: Reabrir chamado sem justificativa...");
            try
            {
                chamado5.Reabrir(dataAbertura.AddHours(2), "", reaberturaPermissiva, "Cler");
            }
            catch (RegraNegocioException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [VALIDAÇÃO OK] Impedido: {ex.Message}");
                Console.ResetColor();
            }

            // Reabre com justificativa válida usando política permissiva
            chamado5.Reabrir(dataAbertura.AddHours(2), "O monitor voltou a piscar logo após o técnico sair da sala.", reaberturaPermissiva, "Cler");
            Console.WriteLine($"Chamado reaberto com sucesso! Situação: {chamado5.SituacaoAtual}");

            // Resolve de novo
            chamado5.IniciarDiagnostico(dataAbertura.AddHours(3), tecnico1.Nome);
            chamado5.RegistrarDiagnostico("Porta HDMI da GPU está com mau contato.");
            chamado5.IniciarManutencao(dataAbertura.AddHours(3).AddMinutes(10), tecnico1.Nome);
            chamado5.Resolver(dataAbertura.AddHours(4), "Substituído cabo HDMI por um cabo DisplayPort na porta funcional.", tecnico1.Nome);
            chamado5.Encerrar(dataAbertura.AddHours(4).AddMinutes(10), "Cler");
            Console.WriteLine($"Chamado encerrado novamente. Situação: {chamado5.SituacaoAtual}");

            // Testando R19 (Regra Adicional 3): Tentar reabrir chamado após prazo de 7 dias com política restrita
            Console.WriteLine("-> Testando R19: Reabrir chamado após prazo de 7 dias expirado...");
            try
            {
                // Simula reabertura após 8 dias da data de resolução
                var dataTentativaReabertura = chamado5.DataResolucao.Value.AddDays(8);
                chamado5.Reabrir(dataTentativaReabertura, "Problema reincidente após uma semana.", reaberturaRestrita, "Cler");
            }
            catch (RegraNegocioException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [VALIDAÇÃO OK] R19 Impediu: {ex.Message}");
                Console.ResetColor();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no Cenário 5: {ex.Message}");
        }


        // =========================================================================
        // CENÁRIO 6: Mudança Dinâmica de Estratégias & Demonstração de Polimorfismo
        // =========================================================================
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n>>> CENÁRIO 6: Demonstração de Polimorfismo de Objetos de Diferentes Naturezas & Troca Dinâmica de Estratégias.");
        Console.ResetColor();

        // 1. Momento de Polimorfismo: Tratando objetos de naturezas diferentes pela mesma interface IAvaliavelGarantia
        Console.WriteLine("--- Momento de Polimorfismo 1: Tratar diferentes objetos por um mesmo tipo abstrato/contratual ---");
        var itensSobGarantia = new List<IAvaliavelGarantia>
        {
            computadorPadrao, // Equipamento (Computador)
            servidorWeb,      // Equipamento (Computador)
            projetorEpson,    // Equipamento (Projetor)
            impressoraSetor,  // Equipamento (Impressora)
            servicoNuvem      // Serviço Terceirizado (Não herda de Equipamento)
        };

        // 2. Momento de Polimorfismo: Executando comportamentos variados (verificar garantia) sem conhecer o tipo concreto
        Console.WriteLine("\n--- Momento de Polimorfismo 2: Executar lista de comportamentos variados (avaliar garantia) sem conhecer a classe concreta ---");
        var dataReferenciaGarantia = DateTime.Now;

        // Estratégia 1 de Garantia: Pelo Fabricante (Padrão)
        var estrategiaFabricante = new AvaliacaoGarantiaPeloFabricante();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n>> AVALIANDO COM ESTRATÉGIA: GARANTIA DO FABRICANTE <<");
        Console.ResetColor();
        foreach (var item in itensSobGarantia)
        {
            bool ativa = estrategiaFabricante.ValidarGarantiaAtiva(item, dataReferenciaGarantia);
            Console.WriteLine($"Item [ID: {item.ObterIdentificador()}] | Ativo: {(ativa ? "SIM" : "NÃO")} | {item.ObterDetalhesGarantia()}");
        }

        // Estratégia 2 de Garantia: Garantia Estendida Contratada (+12 meses)
        var estrategiaEstendida = new AvaliacaoGarantiaEstendidaContratada(12);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n>> AVALIANDO COM ESTRATÉGIA: GARANTIA ESTENDIDA (+12 MESES) <<");
        Console.ResetColor();
        foreach (var item in itensSobGarantia)
        {
            bool ativa = estrategiaEstendida.ValidarGarantiaAtiva(item, dataReferenciaGarantia);
            Console.WriteLine($"Item [ID: {item.ObterIdentificador()}] | Ativo: {(ativa ? "SIM" : "NÃO")} | {item.ObterDetalhesGarantia()} (Estendida)");
        }

        Console.WriteLine("\n>> Demonstração de Troca Dinâmica de Estratégia de Prioridade no mesmo chamado <<");
        var chamado6 = new Chamado(
            protocolo: "CH-2026-006",
            solicitante: "Luis Felipe",
            setorOrigem: setorServidores, // setor crítico
            equipamentoRelacionado: impressoraSetor,
            descricaoProblema: "Impressora congestionando papel direto.",
            dataAbertura: DateTime.Now,
            categoria: CategoriaChamado.Hardware,
            prioridadeInicial: NivelPrioridade.Baixa
        );

        Console.WriteLine($"Chamado {chamado6.Protocolo} criado com prioridade inicial: {chamado6.PrioridadeAtual}");

        // Troca para prioridade base
        chamado6.AplicarEstrategiaPrioridade(prioridadeBase);
        Console.WriteLine($"[Estratégia Base] Prioridade atual: {chamado6.PrioridadeAtual}");

        // Troca dinamicamente para prioridade garantia
        chamado6.AplicarEstrategiaPrioridade(prioridadeGarantia);
        Console.WriteLine($"[Estratégia Garantia] Prioridade atual: {chamado6.PrioridadeAtual} (Elevado pois possui garantia ativa)");

        // Troca dinamicamente para prioridade setor crítico
        chamado6.AplicarEstrategiaPrioridade(prioridadeSetorCritico);
        Console.WriteLine($"[Estratégia Setor Crítico] Prioridade atual: {chamado6.PrioridadeAtual} (Elevado a Crítica pois o setor TI-SERVER é crítico)");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n===============================================================================");
        Console.WriteLine("                     TODOS OS CENÁRIOS CONCLUÍDOS COM SUCESSO                  ");
        Console.WriteLine("===============================================================================");
        Console.ResetColor();
    }
}

// Classe de teste auxiliar para simular tentativa de forçar prioridade crítica
public class TestCalculoPrioridadeForcarCritica : ICalculoPrioridadeStrategy
{
    public NivelPrioridade CalcularPrioridade(Chamado chamado)
    {
        return NivelPrioridade.Critica;
    }
}
