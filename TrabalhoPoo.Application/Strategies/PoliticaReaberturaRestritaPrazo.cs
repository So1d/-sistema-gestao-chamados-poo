using System;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Exceptions;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class PoliticaReaberturaRestritaPrazo : IPoliticaReaberturaStrategy
{
    private readonly int _diasLimite;

    public PoliticaReaberturaRestritaPrazo(int diasLimite = 7)
    {
        _diasLimite = diasLimite;
    }

    public void ValidarReabertura(Chamado chamado, DateTime dataReabertura)
    {
        if (chamado.DataResolucao.HasValue)
        {
            var diferencaDias = (dataReabertura - chamado.DataResolucao.Value).TotalDays;
            if (diferencaDias > _diasLimite)
            {
                throw new RegraNegocioException(
                    $"Não é permitido reabrir o chamado. O prazo limite de {_diasLimite} dias expirou " +
                    $"(resolvido em {chamado.DataResolucao.Value:dd/MM/yyyy}, tentativa em {dataReabertura:dd/MM/yyyy}).");
            }
        }
    }
}
