using System;

namespace TrabalhoPoo.Domain.Interfaces;

public interface IAvaliavelGarantia
{
    string ObterIdentificador();
    bool PossuiGarantiaAtiva(DateTime dataReferencia);
    string ObterDetalhesGarantia();
}
