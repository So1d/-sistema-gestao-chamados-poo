using System;
using Xunit;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;
using TrabalhoPoo.Domain.Exceptions;
using TrabalhoPoo.Domain.Strategies;
using TrabalhoPoo.Application.Strategies;

namespace TrabalhoPoo.Tests;

public class RegrasNegocioTests
{
    private readonly Setor _setorNormal;
    private readonly Setor _setorCritico;
    private readonly Computador _computadorAtivo;
    private readonly Computador _computadorInativo;
    private readonly TriagemAutomaticaCompleta _triagemAuto;
    private readonly PoliticaReaberturaRestritaPrazo _reaberturaRestrita;

    public RegrasNegocioTests()
    {
        _setorNormal = new Setor("Administrativo", "ADM", ehCritico: false);
        _setorCritico = new Setor("UTI Médica", "UTI", ehCritico: true);
        _computadorAtivo = new Computador("EQ-01", "PC Recop", _setorNormal, DateTime.Now.AddMonths(-12), 12, "Intel i3", 8, "Windows");
        _computadorInativo = new Computador("EQ-02", "PC Antigo", _setorNormal, DateTime.Now.AddMonths(-36), 12, "Core 2 Duo", 2, "Linux", ativo: false);
        _triagemAuto = new TriagemAutomaticaCompleta();
        _reaberturaRestrita = new PoliticaReaberturaRestritaPrazo(7);
    }

    [Fact]
    public void Test_R1_ImpedirChamadoSemSolicitante()
    {
        var ex = Assert.Throws<RegraNegocioException>(() =>
            new Chamado("CH-01", "", _setorNormal, _computadorAtivo, "Erro de tela azul", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media)
        );
        Assert.Equal("Não é permitido registrar chamado sem solicitante.", ex.Message);
    }

    [Fact]
    public void Test_R2_ImpedirChamadoEquipamentoInativo()
    {
        var ex = Assert.Throws<RegraNegocioException>(() =>
            new Chamado("CH-02", "Luis", _setorNormal, _computadorInativo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media)
        );
        Assert.Contains("Não é permitido registrar chamado para equipamento inativo", ex.Message);
    }

    [Fact]
    public void Test_R4_ImpedirAprovacaoSemTriagem()
    {
        var chamado = new Chamado("CH-03", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        
        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.Aprovar(DateTime.Now, "Supervisor", triagemPreviaRealizada: false)
        );
        Assert.Equal("Não é permitido aprovar chamado sem triagem prévia quando ela for obrigatória.", ex.Message);
    }

    [Fact]
    public void Test_R5_ImpedirRecusaSemJustificativa()
    {
        var chamado = new Chamado("CH-04", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        
        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.Recusar(DateTime.Now, "  ", "Supervisor")
        );
        Assert.Equal("Não é permitido recusar chamado sem justificativa.", ex.Message);
    }

    [Fact]
    public void Test_R8_ImpedirManutencaoSemDiagnostico()
    {
        var chamado = new Chamado("CH-05", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        
        chamado.Triar(DateTime.Now, _triagemAuto, "Robo");
        chamado.Encaminhar(DateTime.Now, new EquipeTecnica("Eq-1", "Hardware"), "Supervisor");
        chamado.VincularTecnico(DateTime.Now, new Tecnico("T-01", "João"), "Supervisor");
        chamado.IniciarDiagnostico(DateTime.Now, "João");
        
        // Diagnóstico NÃO está registrado
        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.IniciarManutencao(DateTime.Now, "João")
        );
        Assert.Equal("Não é permitido iniciar manutenção sem diagnóstico registrado.", ex.Message);
    }

    [Fact]
    public void Test_R9_ImpedirAguardarPecaSemInformarPeca()
    {
        var chamado = new Chamado("CH-06", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        chamado.Triar(DateTime.Now, _triagemAuto, "Robo");
        chamado.Encaminhar(DateTime.Now, new EquipeTecnica("Eq-1", "Hardware"), "Supervisor");
        chamado.VincularTecnico(DateTime.Now, new Tecnico("T-01", "João"), "Supervisor");
        chamado.IniciarDiagnostico(DateTime.Now, "João");
        
        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.MarcarAguardandoPeca(DateTime.Now, "", "João")
        );
        Assert.Equal("Não é permitido marcar chamado como aguardando peça sem informar a peça necessária.", ex.Message);
    }

    [Fact]
    public void Test_R10_ImpedirResolucaoSemSolucao()
    {
        var chamado = new Chamado("CH-07", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        chamado.Triar(DateTime.Now, _triagemAuto, "Robo");
        chamado.Encaminhar(DateTime.Now, new EquipeTecnica("Eq-1", "Hardware"), "Supervisor");
        chamado.VincularTecnico(DateTime.Now, new Tecnico("T-01", "João"), "Supervisor");
        chamado.IniciarDiagnostico(DateTime.Now, "João");
        
        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.Resolver(DateTime.Now, "", "João")
        );
        Assert.Equal("Não é permitido resolver chamado sem descrição da solução aplicada.", ex.Message);
    }

    [Fact]
    public void Test_R11_ImpedirEncerramentoSemResolvido()
    {
        var chamado = new Chamado("CH-08", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        
        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.Encerrar(DateTime.Now, "Luis")
        );
        Assert.Equal("Não é permitido encerrar chamado que ainda não esteja resolvido.", ex.Message);
    }

    [Fact]
    public void Test_R12_ImpedirCancelarChamadoEncerrado()
    {
        var chamado = new Chamado("CH-09", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        chamado.Triar(DateTime.Now, _triagemAuto, "Robo");
        chamado.Encaminhar(DateTime.Now, new EquipeTecnica("Eq-1", "Hardware"), "Supervisor");
        chamado.VincularTecnico(DateTime.Now, new Tecnico("T-01", "João"), "Supervisor");
        chamado.IniciarDiagnostico(DateTime.Now, "João");
        chamado.RegistrarDiagnostico("Diagnóstico OK");
        chamado.IniciarManutencao(DateTime.Now, "João");
        chamado.Resolver(DateTime.Now, "Solução OK", "João");
        chamado.Encerrar(DateTime.Now, "Luis");

        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.Cancelar(DateTime.Now, "Luis")
        );
        Assert.Equal("Não é permitido cancelar um chamado já encerrado.", ex.Message);
    }

    [Fact]
    public void Test_R13_ImpedirReaberturaSemJustificativa()
    {
        var chamado = new Chamado("CH-10", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        chamado.Triar(DateTime.Now, _triagemAuto, "Robo");
        chamado.Encaminhar(DateTime.Now, new EquipeTecnica("Eq-1", "Hardware"), "Supervisor");
        chamado.VincularTecnico(DateTime.Now, new Tecnico("T-01", "João"), "Supervisor");
        chamado.IniciarDiagnostico(DateTime.Now, "João");
        chamado.RegistrarDiagnostico("Diagnóstico OK");
        chamado.IniciarManutencao(DateTime.Now, "João");
        chamado.Resolver(DateTime.Now, "Solução OK", "João");
        chamado.Encerrar(DateTime.Now, "Luis");

        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.Reabrir(DateTime.Now, "", new PoliticaReaberturaPermissiva(), "Luis")
        );
        Assert.Equal("Não é permitido reabrir chamado sem justificativa.", ex.Message);
    }

    [Fact]
    public void Test_R14_ImpedirAlterarChamadoEncerrado()
    {
        var chamado = new Chamado("CH-11", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        chamado.Triar(DateTime.Now, _triagemAuto, "Robo");
        chamado.Encaminhar(DateTime.Now, new EquipeTecnica("Eq-1", "Hardware"), "Supervisor");
        chamado.VincularTecnico(DateTime.Now, new Tecnico("T-01", "João"), "Supervisor");
        chamado.IniciarDiagnostico(DateTime.Now, "João");
        chamado.RegistrarDiagnostico("Diagnóstico OK");
        chamado.IniciarManutencao(DateTime.Now, "João");
        chamado.Resolver(DateTime.Now, "Solução OK", "João");
        chamado.Encerrar(DateTime.Now, "Luis");

        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.DescricaoProblema = "Tentando alterar"
        );
        Assert.Equal("Não é permitido alterar dados essenciais de um chamado encerrado.", ex.Message);
    }

    [Fact]
    public void Test_R17_ImpedirManutencaoGarantiaSemAutorizacao()
    {
        // Projetor comprado hoje, garantia fabricante de 12 meses ativa
        var projetorEmGarantia = new Projetor("EQ-03", "Projetor", _setorNormal, DateTime.Now, 12, 1000);
        var chamado = new Chamado("CH-12", "Luis", _setorNormal, projetorEmGarantia, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        chamado.Triar(DateTime.Now, _triagemAuto, "Robo");
        chamado.Encaminhar(DateTime.Now, new EquipeTecnica("Eq-1", "Hardware"), "Supervisor");
        chamado.VincularTecnico(DateTime.Now, new Tecnico("T-01", "João"), "Supervisor");
        chamado.IniciarDiagnostico(DateTime.Now, "João");
        chamado.RegistrarDiagnostico("Diagnóstico");

        // Manutenção impedida por garantia ativa
        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.IniciarManutencao(DateTime.Now, "João")
        );
        Assert.Equal("Não é permitido iniciar manutenção local em equipamento sob garantia ativa sem autorização do fabricante.", ex.Message);
    }

    [Fact]
    public void Test_R18_ImpedirVincularTecnicoInativo()
    {
        var chamado = new Chamado("CH-13", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        chamado.Triar(DateTime.Now, _triagemAuto, "Robo");
        chamado.Encaminhar(DateTime.Now, new EquipeTecnica("Eq-1", "Hardware"), "Supervisor");

        var tecnicoInativo = new Tecnico("T-02", "Pedro", ativo: false);

        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.VincularTecnico(DateTime.Now, tecnicoInativo, "Supervisor")
        );
        Assert.Contains("porque ele está inativo", ex.Message);
    }

    [Fact]
    public void Test_R19_ImpedirReaberturaAposSeteDias()
    {
        var chamado = new Chamado("CH-14", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Media);
        chamado.Triar(DateTime.Now, _triagemAuto, "Robo");
        chamado.Encaminhar(DateTime.Now, new EquipeTecnica("Eq-1", "Hardware"), "Supervisor");
        chamado.VincularTecnico(DateTime.Now, new Tecnico("T-01", "João"), "Supervisor");
        chamado.IniciarDiagnostico(DateTime.Now, "João");
        chamado.RegistrarDiagnostico("Diagnóstico OK");
        chamado.IniciarManutencao(DateTime.Now, "João");
        
        var dataResolucao = DateTime.Now;
        chamado.Resolver(dataResolucao, "Solução OK", "João");
        chamado.Encerrar(dataResolucao, "Luis");

        // Tentativa de reabrir após 8 dias da resolução
        var dataTentativa = dataResolucao.AddDays(8);
        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.Reabrir(dataTentativa, "Problema reincidiu", _reaberturaRestrita, "Luis")
        );
        Assert.Contains("O prazo limite de 7 dias expirou", ex.Message);
    }

    [Fact]
    public void Test_R20_ImpedirPrioridadeCriticaSetorNaoCritico()
    {
        var chamado = new Chamado("CH-15", "Luis", _setorNormal, _computadorAtivo, "Erro", DateTime.Now, CategoriaChamado.Hardware, NivelPrioridade.Baixa);
        
        // Tentativa de elevar para prioridade Crítica em setor e equipamentos normais
        var ex = Assert.Throws<RegraNegocioException>(() =>
            chamado.AplicarEstrategiaPrioridade(new TestForcarCritica())
        );
        Assert.Equal("Não é permitido definir a prioridade como crítica para equipamentos e setores não-críticos.", ex.Message);
    }

    private class TestForcarCritica : ICalculoPrioridadeStrategy
    {
        public NivelPrioridade CalcularPrioridade(Chamado chamado) => NivelPrioridade.Critica;
    }
}
