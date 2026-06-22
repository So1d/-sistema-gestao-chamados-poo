using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Enums;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Application.Strategies;

public class TriagemManualObrigatoria : IEstrategiaTriagem
{
    public SituacaoChamado DeterminarProximaSituacao(Chamado chamado)
    {
        // Força a transição para 'EmTriagem' exigindo análise manual do atendente
        return SituacaoChamado.EmTriagem;
    }
}
