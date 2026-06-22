using System;
using TrabalhoPoo.Domain.Interfaces;

namespace TrabalhoPoo.Domain.Entities;

public class ServicoTerceirizado : IAvaliavelGarantia
{
    public string IdContrato { get; }
    public string Fornecedor { get; }
    public string DescricaoServico { get; }
    public DateTime DataInicio { get; }
    public DateTime DataFim { get; }
    public int SlaHoras { get; }

    public ServicoTerceirizado(string idContrato, string fornecedor, string descricaoServico, DateTime dataInicio, DateTime dataFim, int slaHoras)
    {
        if (string.IsNullOrWhiteSpace(idContrato)) throw new ArgumentException("Id do contrato não pode ser vazio.");
        if (string.IsNullOrWhiteSpace(fornecedor)) throw new ArgumentException("Fornecedor não pode ser vazio.");

        IdContrato = idContrato;
        Fornecedor = fornecedor;
        DescricaoServico = descricaoServico;
        DataInicio = dataInicio;
        DataFim = dataFim;
        SlaHoras = slaHoras;
    }

    public string ObterIdentificador() => IdContrato;

    public bool PossuiGarantiaAtiva(DateTime dataReferencia)
    {
        return dataReferencia >= DataInicio && dataReferencia <= DataFim;
    }

    public string ObterDetalhesGarantia()
    {
        return $"Contrato de suporte ativo com '{Fornecedor}' até {DataFim:dd/MM/yyyy}. SLA: {SlaHoras}h.";
    }
}
