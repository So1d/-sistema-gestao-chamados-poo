using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class SelecaoEquipePorSetor : ISelecaoEquipeStrategy
{
    private readonly EquipeTecnica _equipeCritica;
    private readonly EquipeTecnica _equipeGeral;

    public SelecaoEquipePorSetor(EquipeTecnica equipeCritica, EquipeTecnica equipeGeral)
    {
        _equipeCritica = equipeCritica;
        _equipeGeral = equipeGeral;
    }

    public EquipeTecnica SelecionarEquipeResponsavel(Chamado chamado)
    {
        // Se o setor do chamado for crítico, envia para a equipe especializada
        if (chamado.SetorOrigem.EhCritico)
        {
            return _equipeCritica;
        }

        return _equipeGeral;
    }
}
