using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class CalculoPrioridadeSetorCritico : ICalculoPrioridadeStrategy
{
    public NivelPrioridade CalcularPrioridade(Chamado chamado)
    {
        // Se o setor de origem for crítico, eleva a prioridade para Crítica
        if (chamado.SetorOrigem.EhCritico)
        {
            return NivelPrioridade.Critica;
        }

        // Caso contrário, eleva em 1 nível da prioridade inicial (se possível)
        if (chamado.PrioridadeInicial == NivelPrioridade.Baixa) return NivelPrioridade.Media;
        if (chamado.PrioridadeInicial == NivelPrioridade.Media) return NivelPrioridade.Alta;
        return chamado.PrioridadeInicial;
    }
}
