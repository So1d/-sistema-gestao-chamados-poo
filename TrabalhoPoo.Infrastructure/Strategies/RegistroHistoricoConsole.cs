using System;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Infrastructure.Strategies;

public class RegistroHistoricoConsole : IRegistroHistoricoStrategy
{
    public void RegistrarMovimentacao(Chamado chamado, Movimentacao movimentacao)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[HISTÓRICO CONSOLE] Chamado: {chamado.Protocolo} | Transição: {movimentacao.SituacaoDe} -> {movimentacao.SituacaoPara}");
        Console.ResetColor();
        Console.WriteLine($"                  Data: {movimentacao.Data:dd/MM/yyyy HH:mm:ss}");
        Console.WriteLine($"                  Responsável: {movimentacao.Responsavel}");
        Console.WriteLine($"                  Descrição: {movimentacao.Descricao}");
        Console.WriteLine(new string('-', 60));
    }
}
