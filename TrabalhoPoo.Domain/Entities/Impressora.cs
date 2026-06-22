using System;

namespace TrabalhoPoo.Domain.Entities;

public class Impressora : Equipamento
{
    public string TecnologiaImpressao { get; }
    public int TotalPaginasImpressas { get; private set; }

    public Impressora(
        string id, 
        string nome, 
        Setor setor, 
        DateTime dataAquisicao, 
        int periodoGarantiaMeses,
        string tecnologiaImpressao,
        int totalPaginasImpressas = 0,
        bool ativo = true) 
        : base(id, nome, setor, dataAquisicao, periodoGarantiaMeses, ativo)
    {
        TecnologiaImpressao = tecnologiaImpressao;
        TotalPaginasImpressas = totalPaginasImpressas;
    }

    public void RegistrarImpressoes(int paginas)
    {
        if (paginas > 0)
        {
            TotalPaginasImpressas += paginas;
        }
    }

    public override string ObterDescricaoEspecifica()
    {
        return $"Impressora {TecnologiaImpressao}: {TotalPaginasImpressas} páginas impressas.";
    }

    public override bool EhCriticoParaOperacao()
    {
        // Impressoras de rede em setores administrativos que imprimem muito (> 50.000 páginas) e podem falhar
        return TotalPaginasImpressas > 50000 && Setor.EhCritico;
    }
}
