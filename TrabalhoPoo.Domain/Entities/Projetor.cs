using System;

namespace TrabalhoPoo.Domain.Entities;

public class Projetor : Equipamento
{
    public int HorasUsoLampada { get; private set; }
    public int LimiteHorasLampada { get; }

    public Projetor(
        string id, 
        string nome, 
        Setor setor, 
        DateTime dataAquisicao, 
        int periodoGarantiaMeses,
        int limiteHorasLampada,
        int horasUsoLampada = 0,
        bool ativo = true) 
        : base(id, nome, setor, dataAquisicao, periodoGarantiaMeses, ativo)
    {
        LimiteHorasLampada = limiteHorasLampada;
        HorasUsoLampada = horasUsoLampada;
    }

    public void RegistrarUso(int horas)
    {
        if (horas > 0)
        {
            HorasUsoLampada += horas;
        }
    }

    public override string ObterDescricaoEspecifica()
    {
        return $"Projetor: Lâmpada com {HorasUsoLampada}/{LimiteHorasLampada} horas de uso.";
    }

    public override bool EhCriticoParaOperacao()
    {
        // Se as horas de uso ultrapassaram 95% do limite, o projetor é considerado crítico (risco iminente de queimar a lâmpada em aula/reunião)
        return HorasUsoLampada >= (LimiteHorasLampada * 0.95);
    }
}
