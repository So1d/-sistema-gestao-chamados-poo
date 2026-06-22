using System.Collections.Generic;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Infrastructure.Strategies;

public class RegistroHistoricoMemoria : IRegistroHistoricoStrategy
{
    private readonly List<string> _auditLog = new();
    public IReadOnlyList<string> Logs => _auditLog.AsReadOnly();

    public void RegistrarMovimentacao(Chamado chamado, Movimentacao movimentacao)
    {
        var logEntry = $"[AUDITORIA MEMÓRIA] [{movimentacao.Data:yyyy-MM-dd HH:mm:ss}] Chamado {chamado.Protocolo}: " +
                       $"Transição de {movimentacao.SituacaoDe} para {movimentacao.SituacaoPara} por {movimentacao.Responsavel}. " +
                       $"Detalhe: {movimentacao.Descricao}";
        _auditLog.Add(logEntry);
    }
}
