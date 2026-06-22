using System;

namespace TrabalhoPoo.Domain.Entities;

public class Computador : Equipamento
{
    public string Processador { get; }
    public int MemoriaRamGb { get; }
    public string SistemaOperacional { get; }
    public bool EhServidor { get; }

    public Computador(
        string id, 
        string nome, 
        Setor setor, 
        DateTime dataAquisicao, 
        int periodoGarantiaMeses,
        string processador, 
        int memoriaRamGb, 
        string sistemaOperacional, 
        bool ehServidor = false,
        bool ativo = true) 
        : base(id, nome, setor, dataAquisicao, periodoGarantiaMeses, ativo)
    {
        Processador = processador;
        MemoriaRamGb = memoriaRamGb;
        SistemaOperacional = sistemaOperacional;
        EhServidor = ehServidor;
    }

    public override string ObterDescricaoEspecifica()
    {
        return $"Computador: {Processador}, {MemoriaRamGb}GB RAM, {SistemaOperacional}{(EhServidor ? " (Servidor)" : "")}";
    }

    public override bool EhCriticoParaOperacao()
    {
        // Computadores que atuam como servidores são sempre críticos.
        return EhServidor;
    }
}
