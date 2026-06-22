using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class TriagemAutomaticaCompleta : IEstrategiaTriagem
{
    public SituacaoChamado DeterminarProximaSituacao(Chamado chamado)
    {
        // Se todas as informações básicas estão presentes, aprova direto
        if (chamado.EquipamentoRelacionado != null && 
            !string.IsNullOrWhiteSpace(chamado.DescricaoProblema) && 
            !string.IsNullOrWhiteSpace(chamado.Solicitante))
        {
            return SituacaoChamado.Aprovado;
        }

        return SituacaoChamado.EmTriagem;
    }
}
