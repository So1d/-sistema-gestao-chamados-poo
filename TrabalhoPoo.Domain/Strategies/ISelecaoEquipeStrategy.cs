using TrabalhoPoo.Domain.Entities;

namespace TrabalhoPoo.Domain.Strategies;

public interface ISelecaoEquipeStrategy
{
    EquipeTecnica SelecionarEquipeResponsavel(Chamado chamado);
}
