using System;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class PoliticaReaberturaPermissiva : IPoliticaReaberturaStrategy
{
    public void ValidarReabertura(Chamado chamado, DateTime dataReabertura)
    {
        // Sempre permite, contanto que o chamado tenha sido resolvido ou encerrado (validação básica feita na entidade)
    }
}
