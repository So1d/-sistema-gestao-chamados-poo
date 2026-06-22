using System.Collections.Generic;

namespace TrabalhoPoo.Domain.Entities;

public class EquipeTecnica
{
    public string Nome { get; }
    public string AreaEspecialidade { get; }
    private readonly List<Tecnico> _membros = new();
    public IReadOnlyCollection<Tecnico> Membros => _membros.AsReadOnly();

    public EquipeTecnica(string nome, string areaEspecialidade)
    {
        Nome = nome;
        AreaEspecialidade = areaEspecialidade;
    }

    public void AdicionarMembro(Tecnico tecnico)
    {
        if (tecnico != null && !_membros.Contains(tecnico))
        {
            _membros.Add(tecnico);
        }
    }
}
