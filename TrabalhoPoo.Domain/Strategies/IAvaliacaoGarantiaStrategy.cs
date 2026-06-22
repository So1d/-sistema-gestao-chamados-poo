using System;
using TrabalhoPoo.Domain.Interfaces;

namespace TrabalhoPoo.Domain.Strategies;

public interface IAvaliacaoGarantiaStrategy
{
    bool ValidarGarantiaAtiva(IAvaliavelGarantia item, DateTime dataReferencia);
}
