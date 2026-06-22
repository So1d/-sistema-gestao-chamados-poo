using System;
using System.Text;
using TrabalhoPoo.Domain.Entities;
using TrabalhoPoo.Domain.Strategies;

namespace TrabalhoPoo.Infrastructure.Strategies;

public class RelatorioTecnicoDetalhado : IGeracaoRelatorioStrategy
{
    public string GerarRelatorio(Chamado chamado)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=============================================================");
        sb.AppendLine($"           RELATÓRIO TÉCNICO DETALHADO DO CHAMADO            ");
        sb.AppendLine("=============================================================");
        sb.AppendLine($"Protocolo:      {chamado.Protocolo}");
        sb.AppendLine($"Situação Atual: {chamado.SituacaoAtual}");
        sb.AppendLine($"Data Abertura:  {chamado.DataAbertura:dd/MM/yyyy HH:mm:ss}");
        sb.AppendLine($"Solicitante:    {chamado.Solicitante} (Setor: {chamado.SetorOrigem.Nome} [{(chamado.SetorOrigem.EhCritico ? "CRÍTICO" : "NORMAL")}])");
        sb.AppendLine($"Categoria:      {chamado.Categoria}");
        sb.AppendLine($"Prioridade:     {chamado.PrioridadeAtual} (Inicial: {chamado.PrioridadeInicial})");
        sb.AppendLine("-------------------------------------------------------------");
        sb.AppendLine("DADOS DO EQUIPAMENTO:");
        sb.AppendLine($"  ID:           {chamado.EquipamentoRelacionado.Id}");
        sb.AppendLine($"  Nome:         {chamado.EquipamentoRelacionado.Nome}");
        sb.AppendLine($"  Ativo:        {(chamado.EquipamentoRelacionado.Ativo ? "Sim" : "Não")}");
        sb.AppendLine($"  Garantia:     {chamado.EquipamentoRelacionado.ObterDetalhesGarantia()}");
        sb.AppendLine($"  Garantia OK?  {(chamado.EquipamentoRelacionado.PossuiGarantiaAtiva(DateTime.Now) ? "SIM" : "NÃO")}");
        sb.AppendLine($"  Especificações: {chamado.EquipamentoRelacionado.ObterDescricaoEspecifica()}");
        sb.AppendLine($"  Reincidências:  {chamado.EquipamentoRelacionado.Reincidencias}");
        sb.AppendLine("-------------------------------------------------------------");
        sb.AppendLine("EQUIPE E TÉCNICO RESPONSÁVEL:");
        sb.AppendLine($"  Equipe:       {chamado.EquipeResponsavel?.Nome ?? "Não designada"} (Área: {chamado.EquipeResponsavel?.AreaEspecialidade ?? "N/A"})");
        sb.AppendLine($"  Técnico:      {chamado.TecnicoResponsavel?.Nome ?? "Não vinculado"} (ID: {chamado.TecnicoResponsavel?.Id ?? "N/A"})");
        sb.AppendLine("-------------------------------------------------------------");
        sb.AppendLine("ACOMPANHAMENTO TÉCNICO:");
        sb.AppendLine($"  Descrição do Problema: {chamado.DescricaoProblema}");
        sb.AppendLine($"  Diagnóstico Técnico:   {chamado.Diagnostico ?? "Pendente"}");
        sb.AppendLine($"  Peça Necessária:       {chamado.PecaNecessaria ?? "Nenhuma"}");
        sb.AppendLine($"  Solução Aplicada:      {chamado.Solucao ?? "Não resolvida"}");
        sb.AppendLine($"  Justificativa:         {chamado.Justificativa ?? "Nenhuma registrada"}");
        sb.AppendLine("-------------------------------------------------------------");
        sb.AppendLine("HISTÓRICO DE MOVIMENTAÇÕES:");
        
        int i = 1;
        foreach (var mov in chamado.Movimentacoes)
        {
            sb.AppendLine($"  {i++}. [{mov.Data:dd/MM/yyyy HH:mm:ss}] ({mov.SituacaoDe} -> {mov.SituacaoPara}) por {mov.Responsavel}");
            sb.AppendLine($"     Det: {mov.Descricao}");
        }
        sb.AppendLine("=============================================================");
        return sb.ToString();
    }
}
