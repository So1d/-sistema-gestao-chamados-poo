using System;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class CalculoPrioridadeGarantia : ICalculoPrioridadeStrategy
{
    public NivelPrioridade CalcularPrioridade(Chamado chamado)
    {
        // Se o equipamento estiver em garantia ativa, eleva para pelo menos Alta (SLA de fornecedor)
        if (chamado.EquipamentoRelacionado.PossuiGarantiaAtiva(DateTime.Now))
        {
            return NivelPrioridade.Alta;
        }

        return chamado.PrioridadeInicial;
    }
}
