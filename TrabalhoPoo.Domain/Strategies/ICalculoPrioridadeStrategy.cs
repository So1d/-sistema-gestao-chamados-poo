using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;

namespace TrabalhoPoo.Domain.Strategies;

public interface ICalculoPrioridadeStrategy
{
    NivelPrioridade CalcularPrioridade(Chamado chamado);
}
