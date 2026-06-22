using System;
using TrabalhoPoo.Domain.Entities;

namespace TrabalhoPoo.Domain.Strategies;

public interface IPoliticaReaberturaStrategy
{
    void ValidarReabertura(Chamado chamado, DateTime dataReabertura);
}
