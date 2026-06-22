namespace TrabalhoPoo.Domain.Entities;

public class Tecnico
{
    public string Id { get; }
    public string Nome { get; }
    public bool Ativo { get; }

    public Tecnico(string id, string nome, bool ativo = true)
    {
        Id = id;
        Nome = nome;
        Ativo = ativo;
    }
}
