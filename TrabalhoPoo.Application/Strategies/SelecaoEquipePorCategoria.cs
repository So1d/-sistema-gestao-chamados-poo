using System.Collections.Generic;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class SelecaoEquipePorCategoria : ISelecaoEquipeStrategy
{
    private readonly Dictionary<CategoriaChamado, EquipeTecnica> _mapaEquipes;

    public SelecaoEquipePorCategoria(Dictionary<CategoriaChamado, EquipeTecnica> mapaEquipes)
    {
        _mapaEquipes = mapaEquipes ?? new Dictionary<CategoriaChamado, EquipeTecnica>();
    }

    public EquipeTecnica SelecionarEquipeResponsavel(Chamado chamado)
    {
        if (_mapaEquipes.TryGetValue(chamado.Categoria, out var equipe))
        {
            return equipe;
        }

        // Equipe padrão se não encontrar correspondência
        return new EquipeTecnica("Suporte Técnico Geral", "Geral");
    }
}
