using System;
using TrabalhoPoo.Domain.Enums;

namespace TrabalhoPoo.Domain.Entities;

public class Movimentacao
{
    public DateTime Data { get; }
    public SituacaoChamado SituacaoDe { get; }
    public SituacaoChamado SituacaoPara { get; }
    public string Descricao { get; }
    public string Responsavel { get; }

    public Movimentacao(DateTime data, SituacaoChamado situacaoDe, SituacaoChamado situacaoPara, string descricao, string responsavel)
    {
        Data = data;
        SituacaoDe = situacaoDe;
        SituacaoPara = situacaoPara;
        Descricao = descricao;
        Responsavel = responsavel;
    }
}
