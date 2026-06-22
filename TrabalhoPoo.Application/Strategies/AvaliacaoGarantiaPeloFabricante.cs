using System;
using TrabalhoPoo.Domain.Interfaces;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class AvaliacaoGarantiaPeloFabricante : IAvaliacaoGarantiaStrategy
{
    public bool ValidarGarantiaAtiva(IAvaliavelGarantia item, DateTime dataReferencia)
    {
        // Usa a verificação padrão de garantia do próprio item (fabricante)
        return item.PossuiGarantiaAtiva(dataReferencia);
    }
}
