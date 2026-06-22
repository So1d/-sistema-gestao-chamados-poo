using System;
using System.Collections.Generic;
using TrabalhoPoo.Domain.Enums;
using TrabalhoPoo.Domain.Exceptions;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Domain.Entities;

public class Chamado
{
    public string Protocolo { get; }
    public string Solicitante { get; }
    public Setor SetorOrigem { get; }
    public Equipamento EquipamentoRelacionado { get; }
    
    // Essencial details
    private string _descricaoProblema;
    public string DescricaoProblema 
    { 
        get => _descricaoProblema; 
        set 
        {
            ValidarAlteracaoDadosEssenciais();
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Descrição do problema não pode ser vazia.");
            _descricaoProblema = value;
        }
    }

    public DateTime DataAbertura { get; }
    public CategoriaChamado Categoria { get; }
    
    public NivelPrioridade PrioridadeInicial { get; }
    public NivelPrioridade PrioridadeAtual { get; private set; }
    public SituacaoChamado SituacaoAtual { get; private set; }

    private readonly List<Movimentacao> _movimentacoes = new();
    public IReadOnlyCollection<Movimentacao> Movimentacoes => _movimentacoes.AsReadOnly();

    public Tecnico? TecnicoResponsavel { get; private set; }
    public EquipeTecnica? EquipeResponsavel { get; private set; }
    
    public string? Diagnostico { get; private set; }
    public string? Solucao { get; private set; }
    public string? PecaNecessaria { get; private set; }
    public string? Justificativa { get; private set; }
    public DateTime? DataResolucao { get; private set; }

    // R17 - Autorização especial do fabricante para manutenção local
    public bool PossuiAutorizacaoFabricante { get; private set; }

    public Chamado(
        string protocolo, 
        string solicitante, 
        Setor setorOrigem, 
        Equipamento equipamentoRelacionado, 
        string descricaoProblema, 
        DateTime dataAbertura, 
        CategoriaChamado categoria, 
        NivelPrioridade prioridadeInicial)
    {
        // R1: registrar chamado sem solicitante, setor, equipamento ou descrição do problema;
        if (string.IsNullOrWhiteSpace(solicitante))
            throw new RegraNegocioException("Não é permitido registrar chamado sem solicitante.");
        if (setorOrigem == null)
            throw new RegraNegocioException("Não é permitido registrar chamado sem setor de origem.");
        if (equipamentoRelacionado == null)
            throw new RegraNegocioException("Não é permitido registrar chamado sem equipamento.");
        if (string.IsNullOrWhiteSpace(descricaoProblema))
            throw new RegraNegocioException("Não é permitido registrar chamado sem descrição do problema.");

        // R2: registrar chamado para equipamento inexistente ou inativo;
        if (!equipamentoRelacionado.Ativo)
            throw new RegraNegocioException($"Não é permitido registrar chamado para equipamento inativo: {equipamentoRelacionado.Nome}.");

        // R3: registrar chamado com categoria inexistente;
        if (!Enum.IsDefined(typeof(CategoriaChamado), categoria))
            throw new RegraNegocioException("Não é permitido registrar chamado com categoria inexistente.");

        Protocolo = protocolo;
        Solicitante = solicitante;
        SetorOrigem = setorOrigem;
        EquipamentoRelacionado = equipamentoRelacionado;
        _descricaoProblema = descricaoProblema;
        DataAbertura = dataAbertura;
        Categoria = categoria;
        PrioridadeInicial = prioridadeInicial;
        PrioridadeAtual = prioridadeInicial;
        
        SituacaoAtual = SituacaoChamado.Aberto;
        
        // Registra a abertura no histórico
        AdicionarMovimentacao(dataAbertura, SituacaoChamado.Aberto, SituacaoChamado.Aberto, "Chamado aberto no sistema.", solicitante);
        
        // Registra a reincidência se aplicável
        equipamentoRelacionado.RegistrarDefeitoReincidente();
    }

    // R14: alterar dados essenciais de chamado encerrado;
    private void ValidarAlteracaoDadosEssenciais()
    {
        if (SituacaoAtual == SituacaoChamado.Encerrado)
            throw new RegraNegocioException("Não é permitido alterar dados essenciais de um chamado encerrado.");
    }

    // R15: registrar movimentação com data anterior à abertura;
    // R16: registrar movimentação incompatível com a situação atual.
    private void AdicionarMovimentacao(DateTime data, SituacaoChamado de, SituacaoChamado para, string descricao, string responsavel)
    {
        if (data < DataAbertura)
            throw new RegraNegocioException("Não é permitido registrar movimentação com data anterior à abertura do chamado.");
        
        if (de != SituacaoAtual && _movimentacoes.Count > 0)
            throw new RegraNegocioException($"Movimentação incompatível: a situação atual é {SituacaoAtual}, mas a movimentação informa origem de {de}.");

        var mov = new Movimentacao(data, de, para, descricao, responsavel);
        _movimentacoes.Add(mov);
        SituacaoAtual = para;
    }

    public void AplicarEstrategiaPrioridade(ICalculoPrioridadeStrategy estrategia)
    {
        ValidarAlteracaoDadosEssenciais();
        if (estrategia == null) throw new ArgumentNullException(nameof(estrategia));
        
        var novaPrioridade = estrategia.CalcularPrioridade(this);
        
        // R20 (Regra Adicional 4): Um chamado não pode ser definido como crítico se o setor e o equipamento não forem críticos.
        if (novaPrioridade == NivelPrioridade.Critica && !SetorOrigem.EhCritico && !EquipamentoRelacionado.EhCriticoParaOperacao())
        {
            throw new RegraNegocioException("Não é permitido definir a prioridade como crítica para equipamentos e setores não-críticos.");
        }

        if (novaPrioridade != PrioridadeAtual)
        {
            var prioridadeAntiga = PrioridadeAtual;
            PrioridadeAtual = novaPrioridade;
            AdicionarMovimentacao(DateTime.Now, SituacaoAtual, SituacaoAtual, $"Prioridade alterada de {prioridadeAntiga} para {PrioridadeAtual}.", "Sistema");
        }
    }

    public void Triar(DateTime data, IEstrategiaTriagem estrategiaTriagem, string responsavel)
    {
        ValidarAlteracaoDadosEssenciais();
        if (estrategiaTriagem == null) throw new ArgumentNullException(nameof(estrategiaTriagem));

        if (SituacaoAtual != SituacaoChamado.Aberto)
            throw new RegraNegocioException("Somente chamados em situação 'Aberto' podem ser triados.");

        var proximaSituacao = estrategiaTriagem.DeterminarProximaSituacao(this);
        
        AdicionarMovimentacao(data, SituacaoChamado.Aberto, proximaSituacao, $"Chamado triado pela estratégia '{estrategiaTriagem.GetType().Name}'.", responsavel);
    }

    // R4: aprovar chamado sem triagem quando ela for obrigatória;
    public void Aprovar(DateTime data, string responsavel, bool triagemPreviaRealizada)
    {
        ValidarAlteracaoDadosEssenciais();
        
        if (!triagemPreviaRealizada && SituacaoAtual == SituacaoChamado.Aberto)
        {
            throw new RegraNegocioException("Não é permitido aprovar chamado sem triagem prévia quando ela for obrigatória.");
        }

        if (SituacaoAtual != SituacaoChamado.Aberto && SituacaoAtual != SituacaoChamado.EmTriagem)
            throw new RegraNegocioException("Chamado não está em estado elegível para aprovação (deve estar Aberto ou EmTriagem).");

        AdicionarMovimentacao(data, SituacaoAtual, SituacaoChamado.Aprovado, "Chamado aprovado para atendimento.", responsavel);
    }

    // R5: recusar chamado sem justificativa;
    public void Recusar(DateTime data, string justificativa, string responsavel)
    {
        ValidarAlteracaoDadosEssenciais();
        if (string.IsNullOrWhiteSpace(justificativa))
            throw new RegraNegocioException("Não é permitido recusar chamado sem justificativa.");

        if (SituacaoAtual != SituacaoChamado.Aberto && SituacaoAtual != SituacaoChamado.EmTriagem)
            throw new RegraNegocioException("Apenas chamados em 'Aberto' ou 'Em Triagem' podem ser recusados.");

        Justificativa = justificativa;
        AdicionarMovimentacao(data, SituacaoAtual, SituacaoChamado.Recusado, $"Chamado recusado. Justificativa: {justificativa}", responsavel);
    }

    // R6: encaminhar chamado sem equipe responsável;
    public void Encaminhar(DateTime data, EquipeTecnica equipe, string responsavel)
    {
        ValidarAlteracaoDadosEssenciais();
        if (equipe == null)
            throw new RegraNegocioException("Não é permitido encaminhar chamado sem equipe responsável.");

        if (SituacaoAtual != SituacaoChamado.Aprovado && SituacaoAtual != SituacaoChamado.EmTriagem && SituacaoAtual != SituacaoChamado.Aberto)
            throw new RegraNegocioException("Chamado precisa estar em Aberto, Triagem ou Aprovado para ser encaminhado.");

        EquipeResponsavel = equipe;
        AdicionarMovimentacao(data, SituacaoAtual, SituacaoChamado.Encaminhado, $"Chamado encaminhado para a equipe '{equipe.Nome}'.", responsavel);
    }

    // R7: iniciar diagnóstico sem técnico vinculado;
    public void VincularTecnico(DateTime data, Tecnico tecnico, string responsavel)
    {
        ValidarAlteracaoDadosEssenciais();
        if (tecnico == null)
            throw new RegraNegocioException("Técnico não pode ser nulo.");
        
        // R18 (Regra Adicional 2): Técnico deve estar ativo.
        if (!tecnico.Ativo)
            throw new RegraNegocioException($"Não é permitido vincular o técnico '{tecnico.Nome}' porque ele está inativo.");

        if (SituacaoAtual != SituacaoChamado.Encaminhado && SituacaoAtual != SituacaoChamado.AguardandoTecnico && SituacaoAtual != SituacaoChamado.Reaberto)
            throw new RegraNegocioException("Chamado deve estar Encaminhado, Aguardando Técnico ou Reaberto para ter técnico vinculado.");

        TecnicoResponsavel = tecnico;
        AdicionarMovimentacao(data, SituacaoAtual, SituacaoChamado.AguardandoTecnico, $"Técnico '{tecnico.Nome}' vinculado ao chamado.", responsavel);
    }

    public void IniciarDiagnostico(DateTime data, string responsavel)
    {
        ValidarAlteracaoDadosEssenciais();
        if (TecnicoResponsavel == null)
            throw new RegraNegocioException("Não é permitido iniciar diagnóstico sem técnico vinculado.");

        if (SituacaoAtual != SituacaoChamado.AguardandoTecnico && SituacaoAtual != SituacaoChamado.Reaberto)
            throw new RegraNegocioException("O chamado precisa estar em 'Aguardando Técnico' ou 'Reaberto' para iniciar o diagnóstico.");

        AdicionarMovimentacao(data, SituacaoAtual, SituacaoChamado.EmDiagnostico, "Diagnóstico técnico iniciado.", responsavel);
    }

    public void RegistrarDiagnostico(string diagnostico)
    {
        ValidarAlteracaoDadosEssenciais();
        if (string.IsNullOrWhiteSpace(diagnostico))
            throw new ArgumentException("Diagnóstico não pode ser vazio.");
        if (SituacaoAtual != SituacaoChamado.EmDiagnostico)
            throw new RegraNegocioException("O chamado precisa estar em 'Em Diagnóstico' para registrar o laudo.");

        Diagnostico = diagnostico;
    }

    // R9: marcar chamado como aguardando peça sem informar a peça necessária;
    public void MarcarAguardandoPeca(DateTime data, string peca, string responsavel)
    {
        ValidarAlteracaoDadosEssenciais();
        if (string.IsNullOrWhiteSpace(peca))
            throw new RegraNegocioException("Não é permitido marcar chamado como aguardando peça sem informar a peça necessária.");

        if (SituacaoAtual != SituacaoChamado.EmDiagnostico && SituacaoAtual != SituacaoChamado.EmManutencao)
            throw new RegraNegocioException("Chamado deve estar em Diagnóstico ou Manutenção para aguardar peças.");

        PecaNecessaria = peca;
        AdicionarMovimentacao(data, SituacaoAtual, SituacaoChamado.AguardandoPeca, $"Chamado colocado em espera. Peça solicitada: {peca}.", responsavel);
    }

    public void RegistrarAutorizacaoFabricante()
    {
        ValidarAlteracaoDadosEssenciais();
        PossuiAutorizacaoFabricante = true;
    }

    // R8: iniciar manutenção sem diagnóstico registrado;
    public void IniciarManutencao(DateTime data, string responsavel)
    {
        ValidarAlteracaoDadosEssenciais();
        
        if (string.IsNullOrWhiteSpace(Diagnostico))
            throw new RegraNegocioException("Não é permitido iniciar manutenção sem diagnóstico registrado.");

        // R17 (Regra Adicional 1): Equipamento em garantia exige autorização especial
        if (EquipamentoRelacionado.PossuiGarantiaAtiva(data) && !PossuiAutorizacaoFabricante)
        {
            throw new RegraNegocioException("Não é permitido iniciar manutenção local em equipamento sob garantia ativa sem autorização do fabricante.");
        }

        if (SituacaoAtual != SituacaoChamado.EmDiagnostico && SituacaoAtual != SituacaoChamado.AguardandoPeca)
            throw new RegraNegocioException("O chamado precisa estar em 'Em Diagnóstico' ou 'Aguardando Peça' para iniciar manutenção.");

        AdicionarMovimentacao(data, SituacaoAtual, SituacaoChamado.EmManutencao, "Manutenção física iniciada.", responsavel);
    }

    // R10: resolver chamado sem descrição da solução aplicada;
    public void Resolver(DateTime data, string solucao, string responsavel)
    {
        ValidarAlteracaoDadosEssenciais();
        if (string.IsNullOrWhiteSpace(solucao))
            throw new RegraNegocioException("Não é permitido resolver chamado sem descrição da solução aplicada.");

        if (SituacaoAtual != SituacaoChamado.EmManutencao && SituacaoAtual != SituacaoChamado.EmDiagnostico)
            throw new RegraNegocioException("Chamado deve estar em Diagnóstico ou Manutenção para ser resolvido.");

        Solucao = solucao;
        DataResolucao = data;
        AdicionarMovimentacao(data, SituacaoAtual, SituacaoChamado.Resolvido, $"Chamado resolvido. Solução: {solucao}", responsavel);
    }

    // R11: encerrar chamado que ainda não esteja resolvido;
    public void Encerrar(DateTime data, string responsavel)
    {
        ValidarAlteracaoDadosEssenciais();
        if (SituacaoAtual != SituacaoChamado.Resolvido)
            throw new RegraNegocioException("Não é permitido encerrar chamado que ainda não esteja resolvido.");

        AdicionarMovimentacao(data, SituacaoChamado.Resolvido, SituacaoChamado.Encerrado, "Chamado encerrado definitivamente.", responsavel);
    }

    // R12: cancelar chamado já encerrado;
    public void Cancelar(DateTime data, string responsavel)
    {
        if (SituacaoAtual == SituacaoChamado.Encerrado)
            throw new RegraNegocioException("Não é permitido cancelar um chamado já encerrado.");

        AdicionarMovimentacao(data, SituacaoAtual, SituacaoChamado.Cancelado, "Chamado cancelado pelo solicitante ou administrador.", responsavel);
    }

    // R13: reabrir chamado sem justificativa;
    public void Reabrir(DateTime data, string justificativa, IPoliticaReaberturaStrategy politicaReabertura, string responsavel)
    {
        if (SituacaoAtual != SituacaoChamado.Encerrado && SituacaoAtual != SituacaoChamado.Resolvido)
            throw new RegraNegocioException("Apenas chamados Resolvidos ou Encerrados podem ser reabertos.");

        if (string.IsNullOrWhiteSpace(justificativa))
            throw new RegraNegocioException("Não é permitido reabrir chamado sem justificativa.");

        if (politicaReabertura == null) throw new ArgumentNullException(nameof(politicaReabertura));

        // Aplica a política de reabertura (que pode disparar a R19 - limite de 7 dias)
        politicaReabertura.ValidarReabertura(this, data);

        Justificativa = justificativa;
        var situacaoAnterior = SituacaoAtual;

        // Limpa solução e diagnóstico antigos para reinício do ciclo
        Solucao = null;
        Diagnostico = null;
        PecaNecessaria = null;
        DataResolucao = null;

        AdicionarMovimentacao(data, situacaoAnterior, SituacaoChamado.Reaberto, $"Chamado reaberto. Motivo: {justificativa}", responsavel);
    }
}
