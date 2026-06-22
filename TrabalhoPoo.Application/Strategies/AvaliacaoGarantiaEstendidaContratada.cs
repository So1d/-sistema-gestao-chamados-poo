using System;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Interfaces;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class AvaliacaoGarantiaEstendidaContratada : IAvaliacaoGarantiaStrategy
{
    private readonly int _mesesAdicionais;

    public AvaliacaoGarantiaEstendidaContratada(int mesesAdicionais = 12)
    {
        _mesesAdicionais = mesesAdicionais;
    }

    public bool ValidarGarantiaAtiva(IAvaliavelGarantia item, DateTime dataReferencia)
    {
        // Se for um equipamento, soma meses adicionais à garantia do fabricante
        if (item is Equipamento equipamento)
        {
            var dataFimGarantiaFabricante = equipamento.DataAquisicao.AddMonths(equipamento.PeriodoGarantiaMeses);
            var dataFimGarantiaEstendida = dataFimGarantiaFabricante.AddMonths(_mesesAdicionais);
            return dataReferencia >= equipamento.DataAquisicao && dataReferencia <= dataFimGarantiaEstendida;
        }

        // Para outros itens (como ServicoTerceirizado), delega para o comportamento padrão
        return item.PossuiGarantiaAtiva(dataReferencia);
    }
}
