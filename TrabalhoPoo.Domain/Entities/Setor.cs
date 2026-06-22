namespace TrabalhoPoo.Domain.Entities;

public class Setor
{
    public string Nome { get; }
    public string Codigo { get; }
    public bool EhCritico { get; }

    public Setor(string nome, string codigo, bool ehCritico = false)
    {
        Nome = nome;
        Codigo = codigo;
        EhCritico = ehCritico;
    }
}
