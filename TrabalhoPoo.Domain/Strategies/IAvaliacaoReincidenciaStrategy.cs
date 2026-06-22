using System;
using TrabalhoPoo.Domain.Entities;

namespace TrabalhoPoo.Domain.Strategies;

public interface IAvaliacaoReincidenciaStrategy
{
    bool AvaliarReincidencia(Equipamento equipamento, DateTime dataReferencia);
}
