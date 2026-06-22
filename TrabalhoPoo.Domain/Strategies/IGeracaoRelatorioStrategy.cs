using TrabalhoPoo.Domain.Entities;

namespace TrabalhoPoo.Domain.Strategies;

public interface IGeracaoRelatorioStrategy
{
    string GerarRelatorio(Chamado chamado);
}
