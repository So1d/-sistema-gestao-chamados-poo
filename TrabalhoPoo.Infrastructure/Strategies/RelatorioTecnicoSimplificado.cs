using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Infrastructure.Strategies;

public class RelatorioTecnicoSimplificado : IGeracaoRelatorioStrategy
{
    public string GerarRelatorio(Chamado chamado)
    {
        return $"RELATÓRIO SIMPLIFICADO - Chamado {chamado.Protocolo} [{chamado.SituacaoAtual}] - " +
               $"Equipamento: {chamado.EquipamentoRelacionado.Nome} (ID: {chamado.EquipamentoRelacionado.Id}) - " +
               $"Solicitante: {chamado.Solicitante} - " +
               $"Técnico: {chamado.TecnicoResponsavel?.Nome ?? "Nenhum"} - " +
               $"Solução: {chamado.Solucao ?? "N/A"}";
    }
}
