# Sistema de Gestão de Chamados, Atendimento Técnico e Manutenção de Equipamentos

Este projeto consiste em uma solução em C# organizada em múltiplos projetos por responsabilidade, desenvolvida para a disciplina de **Programação Orientada a Objetos (POO)**.

---

## 👥 Equipe
* **Cler**
* **Luis Felipe**

---

## 📂 Organização da Solução

A solução `TrabalhoPoo.slnx` é dividida em 4 projetos principais de forma a preservar o desacoplamento e a separação de responsabilidades (Clean Architecture / DDD-like):

1. **`TrabalhoPoo.Domain`** (Class Library):
   * Contém as entidades centrais do domínio (`Chamado`, `Setor`, `Tecnico`, `EquipeTecnica`, `Movimentacao`), a classe abstrata base `Equipamento` e suas especializações (`Computador`, `Projetor`, `Impressora`).
   * Define enums (`SituacaoChamado`, `CategoriaChamado`, `NivelPrioridade`) e exceções customizadas (`RegraNegocioException`).
   * Define os contratos comportamentais / interfaces (`IAvaliavelGarantia`) e as interfaces das estratégias de variação.
   * **Não possui dependência de nenhum outro projeto.**

2. **`TrabalhoPoo.Application`** (Class Library):
   * Contém a implementação das regras de negócio organizadas na forma de padrões de projeto (**Strategy Pattern**).
   * Implementa estratégias de cálculo de prioridade, políticas de triagem, seleção de equipes, avaliação de garantias adicionais/estendidas, avaliação de reincidências de defeito e controle de prazos de reabertura.
   * Depende apenas de `TrabalhoPoo.Domain`.

3. **`TrabalhoPoo.Infrastructure`** (Class Library):
   * Contém implementações concretas voltadas a mecanismos externos simulados (como auditoria em console/memória e geração de relatórios detalhados).
   * Depende de `TrabalhoPoo.Domain` e `TrabalhoPoo.Application`.

4. **`TrabalhoPoo.ConsoleApp`** (Console Application):
   * Projeto principal executável.
   * Configura o cenário de dados (setores, equipamentos, técnicos, equipes) e executa a demonstração dos **6 cenários obrigatórios**, imprimindo logs formatados e coloridos no console.
   * Depende de todos os projetos acima.

---

## 🧠 Decisões de Modelagem e Conceitos de POO

### 1. Herança, Abstrações e Especializações (Família Conceitual)
A classe abstrata [Equipamento](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Equipamento.cs) atua como base comum para a família conceitual de dispositivos:
* **Estado Reutilizado**: Atributos como `Id`, `Nome`, `Setor`, `DataAquisicao`, `PeriodoGarantiaMeses`, `Ativo` e `Reincidencias` são encapsulados na classe mãe.
* **Comportamentos Comuns**: O cálculo de validade de garantia do fabricante (`PossuiGarantiaAtiva`) e o contador de reincidências de falha são herdados de forma padronizada.
* **Especializações e Métodos Abstratos**:
  * O método abstrato `ObterDescricaoEspecifica()` é sobrescrito distribuído individualmente por [Computador](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Computador.cs) (mostrando RAM, processador e SO), [Projetor](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Projetor.cs) (horas de uso da lâmpada) e [Impressora](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Impressora.cs) (total de páginas impressas e tecnologia).
  * O método virtual `EhCriticoParaOperacao()` é sobrescrito para aplicar regras próprias: computadores que atuam como servidores são sempre críticos, projetores cuja vida útil de lâmpada esteja acima de 95% do limite tornam-se críticos e impressoras com mais de 50.000 páginas impressas em setores críticos demandam atenção.

### 2. Polimorfismo Sem Hierarquia Comum (Interfaces)
Para estender comportamentos a objetos de naturezas distintas sem forçar acoplamento por herança, foi criada a interface [IAvaliavelGarantia](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Interfaces/IAvaliavelGarantia.cs).
* É implementada tanto pela classe abstrata `Equipamento` (dispositivos físicos) quanto pela classe [ServicoTerceirizado](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/ServicoTerceirizado.cs) (contratos de suporte em nuvem, licenças de software externas ou convênios de manutenção).
* O código principal demonstra polimorfismo ao processar uma lista contendo ambos os tipos sob a abstração de `IAvaliavelGarantia`, avaliando prazos de vigência de forma uniforme (Cenário 6).

### 3. Variações sem Condicionais Acopladas (Strategy Pattern)
Para evitar grandes estruturas de `switch/case` ou `if/else` ao lidar com políticas mutáveis, o sistema delega essas decisões para interfaces de Strategy:
* **Cálculo de Prioridade**: `CalculoPrioridadeBase`, `CalculoPrioridadeSetorCritico` e `CalculoPrioridadeGarantia`.
* **Triagem**: `TriagemAutomaticaCompleta` e `TriagemManualObrigatoria`.
* **Seleção de Equipe**: `SelecaoEquipePorCategoria` e `SelecaoEquipePorSetor`.
* **Avaliação de Garantia**: `AvaliacaoGarantiaPeloFabricante` e `AvaliacaoGarantiaEstendidaContratada`.
* **Registro de Histórico**: `RegistroHistoricoConsole` e `RegistroHistoricoMemoria`.
* **Relatório Técnico**: `RelatorioTecnicoSimplificado` e `RelatorioTecnicoDetalhado`.
* **Política de Reabertura**: `PoliticaReaberturaPermissiva` e `PoliticaReaberturaRestritaPrazo`.
* **Avaliação de Reincidência**: `AvaliacaoReincidenciaContadorSimples` e `AvaliacaoReincidenciaPorIntervalo`.

---

## 🔒 Regras de Negócio Implementadas

### Regras Mínimas Obrigatórias (R1 a R16)
* **R1**: Impedir registro de chamado sem solicitante, setor, equipamento ou descrição do problema (Constructor do `Chamado`).
* **R2**: Impedir registro para equipamento inexistente ou inativo (Constructor do `Chamado`).
* **R3**: Impedir registro com categoria inexistente (Constructor do `Chamado`).
* **R4**: Impedir aprovação de chamado sem triagem prévia quando esta for obrigatória (Método `Aprovar`).
* **R5**: Impedir recusa de chamado sem justificativa (Método `Recusar`).
* **R6**: Impedir encaminhamento de chamado sem equipe responsável (Método `Encaminhar`).
* **R7**: Impedir início de diagnóstico sem técnico vinculado (Método `IniciarDiagnostico`).
* **R8**: Impedir início de manutenção sem diagnóstico registrado (Método `IniciarManutencao`).
* **R9**: Impedir marcação do chamado como aguardando peça sem informar a peça necessária (Método `MarcarAguardandoPeca`).
* **R10**: Impedir resolução de chamado sem descrição da solução aplicada (Método `Resolver`).
* **R11**: Impedir encerramento de chamado que ainda não esteja resolvido (Método `Encerrar`).
* **R12**: Impedir cancelamento de chamado já encerrado (Método `Cancelar`).
* **R13**: Impedir reabertura de chamado sem justificativa (Método `Reabrir`).
* **R14**: Impedir alteração de dados essenciais (ex: descrição do problema) de chamado já encerrado (Encapsulamento na propriedade `DescricaoProblema` e métodos do `Chamado`).
* **R15**: Impedir registro de movimentação com data anterior à abertura do chamado (Método `AdicionarMovimentacao`).
* **R16**: Impedir registro de movimentação incompatível com a situação atual (Método `AdicionarMovimentacao`).

### Regras Adicionais Próprias da Equipe (R17 a R20)
* **R17 (Garantia de Fabricante / Manutenção Local)**: Não é permitido iniciar manutenção física local (`EmManutencao`) em equipamentos que possuam garantia de fabricante ativa, a menos que uma autorização especial do fabricante tenha sido obtida e registrada no chamado (`PossuiAutorizacaoFabricante`).
* **R18 (Status de Técnicos)**: Não é permitido vincular técnicos que estejam marcados como inativos (`Ativo = false`) ao atendimento do chamado.
* **R19 (Prazo Limite de Reaberturas)**: Sob a política `PoliticaReaberturaRestritaPrazo`, um chamado resolvido ou encerrado só pode ser reaberto se a tentativa ocorrer dentro de um limite máximo de 7 dias a partir da data de resolução original.
* **R20 (Grau de Criticidade)**: Não é permitido elevar a prioridade atual do chamado para `Critica` se o setor de origem do chamado e o equipamento relacionado não possuírem características de criticidade intrínseca (evita inflar filas de atendimento comum).

---

## 🚀 Como Executar o Projeto

Certifique-se de possuir o .NET SDK (versão 8.0, 9.0 ou 10.0) instalado no seu sistema.

1. Navegue até a pasta raiz do projeto (`trabalho_poo`).
2. Para restaurar as dependências e compilar a solução:
   ```bash
   dotnet build
   ```
3. Para executar os cenários de testes interativos e demonstrativos no terminal:
   ```bash
   dotnet run --project TrabalhoPoo.ConsoleApp/TrabalhoPoo.ConsoleApp.csproj
   ```
4. Para executar toda a suíte de testes unitários automatizados (xUnit) cobrindo as regras de negócio:
   ```bash
   dotnet test
   ```
