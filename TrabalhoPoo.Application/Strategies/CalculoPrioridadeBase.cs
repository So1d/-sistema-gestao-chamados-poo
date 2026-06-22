using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class CalculoPrioridadeBase : ICalculoPrioridadeStrategy
{
    public NivelPrioridade CalcularPrioridade(Chamado chamado)
    {
        // Retorna a prioridade inicial padrão do chamado
        return chamado.PrioridadeInicial;
    }
}
