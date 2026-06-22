using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;

namespace TrabalhoPoo.Domain.Strategies;

public interface IEstrategiaTriagem
{
    SituacaoChamado DeterminarProximaSituacao(Chamado chamado);
}
