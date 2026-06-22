using System;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class AvaliacaoReincidenciaPorIntervalo : IAvaliacaoReincidenciaStrategy
{
    private readonly int _mesesRecentes;

    public AvaliacaoReincidenciaPorIntervalo(int mesesRecentes = 6)
    {
        _mesesRecentes = mesesRecentes;
    }

    public bool AvaliarReincidencia(Equipamento equipamento, DateTime dataReferencia)
    {
        // Se o equipamento foi adquirido nos últimos _mesesRecentes meses e já apresentou pelo menos 1 falha, é reincidente precoce
        if (equipamento.Reincidencias >= 1)
        {
            var mesesDeUso = (dataReferencia.Year - equipamento.DataAquisicao.Year) * 12 + dataReferencia.Month - equipamento.DataAquisicao.Month;
            if (mesesDeUso <= _mesesRecentes)
            {
                return true;
            }
        }
        return false;
    }
}
