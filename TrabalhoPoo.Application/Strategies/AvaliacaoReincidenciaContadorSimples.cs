using System;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class AvaliacaoReincidenciaContadorSimples : IAvaliacaoReincidenciaStrategy
{
    private readonly int _limiteDefeitos;

    public AvaliacaoReincidenciaContadorSimples(int limiteDefeitos = 2)
    {
        _limiteDefeitos = limiteDefeitos;
    }

    public bool AvaliarReincidencia(Equipamento equipamento, DateTime dataReferencia)
    {
        // Considera reincidente se o equipamento registrou mais de _limiteDefeitos defeitos
        return equipamento.Reincidencias > _limiteDefeitos;
    }
}
