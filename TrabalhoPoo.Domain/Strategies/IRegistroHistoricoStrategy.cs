using TrabalhoPoo.Domain.Entities;

namespace TrabalhoPoo.Domain.Strategies;

public interface IRegistroHistoricoStrategy
{
    void RegistrarMovimentacao(Chamado chamado, Movimentacao movimentacao);
}
