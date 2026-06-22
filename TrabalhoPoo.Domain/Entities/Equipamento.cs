using System;
using TrabalhoPoo.Domain.Interfaces;

namespace TrabalhoPoo.Domain.Entities;

public abstract class Equipamento : IAvaliavelGarantia
{
    public string Id { get; }
    public string Nome { get; }
    public Setor Setor { get; set; }
    public bool Ativo { get; set; }
    public DateTime DataAquisicao { get; }
    public int PeriodoGarantiaMeses { get; }
    public int Reincidencias { get; private set; }

    protected Equipamento(string id, string nome, Setor setor, DateTime dataAquisicao, int periodoGarantiaMeses, bool ativo = true)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id do equipamento não pode ser vazio.");
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome do equipamento não pode ser vazio.");
        
        Id = id;
        Nome = nome;
        Setor = setor ?? throw new ArgumentNullException(nameof(setor));
        DataAquisicao = dataAquisicao;
        PeriodoGarantiaMeses = periodoGarantiaMeses;
        Ativo = ativo;
        Reincidencias = 0;
    }

    public string ObterIdentificador() => Id;

    public virtual bool PossuiGarantiaAtiva(DateTime dataReferencia)
    {
        if (dataReferencia < DataAquisicao) return false;
        return dataReferencia <= DataAquisicao.AddMonths(PeriodoGarantiaMeses);
    }

    public virtual string ObterDetalhesGarantia()
    {
        return $"Garantia de fabricante até {DataAquisicao.AddMonths(PeriodoGarantiaMeses):dd/MM/yyyy} ({PeriodoGarantiaMeses} meses a partir de {DataAquisicao:dd/MM/yyyy})";
    }

    public void RegistrarDefeitoReincidente()
    {
        Reincidencias++;
    }

    public void LimparReincidencias()
    {
        Reincidencias = 0;
    }

    public abstract string ObterDescricaoEspecifica();
    
    public virtual bool EhCriticoParaOperacao() => false;
}
