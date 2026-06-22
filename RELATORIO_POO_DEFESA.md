# Relatório Técnico-Conceitual de POO: O "Beabá" do Sistema e Guia de Defesa Oral

Este relatório foi elaborado especialmente para apoiar a equipe (**Cler e Luis Felipe**) na preparação para a defesa oral do trabalho de Programação Orientada a Objetos (POO). Ele explica os conceitos estruturais do sistema de forma didática ("passo a passo") e responde diretamente às perguntas obrigatórias exigidas pela banca de avaliação.

---

## 🛠️ PARTE 1: O "Beabá" dos Conceitos de POO Aplicados no Projeto

### 1. Classes vs. Objetos
* **O que é uma Classe?** É o "molde", a planta ou o gabarito. Ela define a estrutura (atributos/propriedades) e os comportamentos (métodos) que os objetos daquele tipo possuirão.
  * *Exemplo no projeto:* A classe [Computador](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Computador.cs) define que todo computador do sistema terá um `Processador` e `MemoriaRamGb`.
* **O que é um Objeto?** É uma instância física e concreta da classe na memória, com valores reais preenchidos.
  * *Exemplo no projeto:* O objeto `computadorPadrao` com ID `REQ-101`, 8GB de RAM e processador "Intel Core i5".

### 2. Encapsulamento
* **O que é?** É a técnica de esconder os detalhes internos de funcionamento de um objeto e proteger seus dados contra acessos/modificações indevidas. O estado do objeto só deve ser alterado por métodos que a própria classe expõe.
  * *Exemplo no projeto:* Em [Chamado](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Chamado.cs), a propriedade `SituacaoAtual` tem um modificador `private set`. Isso impede que o sistema mude a situação do chamado arbitrariamente (ex: `chamado.SituacaoAtual = SituacaoChamado.Resolvido`). A alteração do estado é controlada de forma estrita pelos métodos públicos como `Resolver()`, que validam se todas as regras de negócio foram respeitadas antes de fazer a transição de estado.
  * *Outro exemplo:* A propriedade `DescricaoProblema` possui validação no `set`. Se alguém tentar alterar os dados essenciais de um chamado que já esteja em estado `Encerrado`, o encapsulamento dispara uma exceção impedindo a operação.

### 3. Abstração e Herança (Família Conceitual)
* **O que é Abstração?** É focar apenas nas características essenciais de um objeto para o domínio do sistema, ignorando detalhes irrelevantes.
* **O que é Herança?** É o mecanismo que permite que uma classe filha herde propriedades e métodos de uma classe mãe, promovendo o reaproveitamento de código e a organização hierárquica.
  * *Exemplo no projeto:* A classe [Equipamento](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Equipamento.cs) é uma classe **abstrata** (não pode ser instanciada diretamente). Ela representa o conceito abstrato de um equipamento. As subclasses concretas ([Computador](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Computador.cs), [Projetor](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Projetor.cs), [Impressora](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Entities/Impressora.cs)) herdam de `Equipamento` para reaproveitar propriedades comuns (`Id`, `Nome`, `Setor`, etc.), mas implementam seus próprios comportamentos específicos.

### 4. Polimorfismo
* **O que é?** É a capacidade de um objeto se comportar de formas diferentes dependendo do seu contexto. Em programação, significa tratar objetos de diferentes subclasses como se fossem da classe base (ou interface comum) e invocar métodos que respondem de acordo com o tipo real do objeto.
  * *Momento 1 de Polimorfismo no Projeto*: Tratar diferentes objetos pelo mesmo contrato ou classe abstrata. No Cenário 6, criamos uma lista de `IAvaliavelGarantia` contendo computadores, projetores e também o objeto `ServicoTerceirizado` (que representa um contrato de suporte em nuvem).
  * *Momento 2 de Polimorfismo no Projeto*: Executar uma lista de comportamentos variados sem que o código principal precise conhecer cada implementação concreta. O laço de repetição (`foreach`) no `Program.cs` apenas invoca `item.PossuiGarantiaAtiva(dataReferencia)` e `item.ObterDetalhesGarantia()`. O console não precisa saber se o item é um projetor ou um suporte de nuvem terceirizado para executar a verificação correta.

### 5. Interfaces (Contratos de Comportamento)
* **O que é?** Uma interface é um contrato que define um conjunto de comportamentos (métodos) sem implementá-los. Qualquer classe que "assine" o contrato é obrigada a implementar esses métodos. É a chave para desacoplar classes e criar polimorfismo entre tipos que não compartilham a mesma linha de parentesco (herança).
  * *Exemplo no projeto:* [IAvaliavelGarantia](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Interfaces/IAvaliavelGarantia.cs) define que qualquer item avaliável em termos de garantia deve expor `PossuiGarantiaAtiva(DateTime dataReferencia)` e `ObterDetalhesGarantia()`. Isso permite avaliar a garantia de um `Equipamento` físico e de um `ServicoTerceirizado` sem que eles precisem herdar de uma classe comum.

---

## 🏫 PARTE 2: Guia de Respostas para a Defesa Oral

A banca de avaliação exigirá que cada integrante explique pontos específicos das decisões de modelagem e arquitetura. Abaixo estão as respostas exatas baseadas no código do nosso sistema:

### ❓ Perguntas da Banca e Respostas

#### 1. Por que determinadas estruturas foram modeladas como Entidades?
> **Resposta:** Estruturas como `Chamado`, `Equipamento` (e suas subclasses), `Tecnico` e `EquipeTecnica` foram modeladas como entidades porque possuem uma **identidade própria que persiste ao longo do tempo**, independente de suas propriedades mudarem.
> * Por exemplo: Um chamado é identificado de forma única pelo seu `Protocolo`. Mesmo que mudemos a descrição do problema, o técnico associado ou a situação atual, ele continua sendo o mesmo chamado físico.
> * Já a estrutura `Movimentacao` foi modelada como um objeto de valor histórico imutável: ela é definida pelos dados contidos nela (data, situação origem, situação destino) e não precisa de uma identidade única (ID) além disso.

#### 2. Por que determinada Abstração foi criada?
> **Respostas:**
> * A classe abstrata `Equipamento` foi criada para isolar e generalizar os dados e comportamentos comuns a qualquer tipo de hardware. Isso evita duplicar código como controle de reincidências de defeito e verificação básica da garantia do fabricante.
> * As interfaces de estratégia (como `ICalculoPrioridadeStrategy` e `IEstrategiaTriagem`) foram criadas como abstrações para permitir que as regras de negócio fossem modificadas e estendidas sem alterar a classe core de domínio `Chamado`.

#### 3. Onde houve reaproveitamento por Herança?
> **Resposta:** O reaproveitamento de estado e comportamento ocorre na hierarquia de `Equipamento`. As subclasses `Computador`, `Projetor` e `Impressora` herdam os campos comuns de `Equipamento` (como `Id`, `Nome`, `DataAquisicao` e o método de registro de falhas reincidentes `RegistrarDefeitoReincidente()`). O estado do equipamento é reaproveitado na herança, enquanto cada filho foca exclusivamente nos dados da sua especialidade (memória no computador, horas da lâmpada no projetor e contagem de páginas impressas na impressora).

#### 4. Onde houve uso de Contratos de Comportamento (Interfaces)?
> **Resposta:** Ocorre em dois núcleos principais:
> 1. No contrato de garantia: com [IAvaliavelGarantia](file:///home/machado/Desktop/trabalho_poo/TrabalhoPoo.Domain/Interfaces/IAvaliavelGarantia.cs), permitindo verificar garantia de equipamentos físicos e serviços de suporte contratados da AWS de maneira idêntica.
> 2. Nos contratos de variação de comportamento (Strategies): todas as interfaces em `Domain/Strategies` (como `IPoliticaReaberturaStrategy`, `ISelecaoEquipeStrategy`, etc.) agem como contratos de comportamento para o fluxo do chamado.

#### 5. Como o sistema evita Acoplamento Excessivo?
> **Resposta:** O sistema evita acoplamento utilizando a **Injeção de Dependências de Comportamento** através do padrão **Strategy**. A classe `Chamado` não instancia nenhuma estratégia diretamente (ela não faz `new CalculoPrioridadeSetorCritico()`). Ao invés disso, o método correspondente recebe o contrato `ICalculoPrioridadeStrategy` por parâmetro. O chamado delega o processamento da regra para a interface, permanecendo 100% isolado de como cada cálculo específico é computado. Além disso, a separação em projetos físicos impede que a lógica do domínio dependa do console de apresentação ou do banco de dados simulado.

#### 6. Quais regras de negócio foram protegidas pelo Domínio?
> **Resposta:** O domínio protege a consistência e a integridade de todas as transições de estado do chamado (máquina de estados). Por exemplo:
> * O domínio impede que um chamado sem diagnóstico seja colocado em manutenção (R8).
> * O domínio protege chamados encerrados de terem seus dados modificados (R14).
> * O domínio impede reaberturas após o prazo ou sem justificativa (R13 e R19).
> * O domínio garante que equipamentos sob garantia ativa não recebam intervenção física sem aprovação (R17).
> Essas proteções estão dentro da própria entidade `Chamado`, garantindo que nenhuma parte do sistema consiga colocar um chamado em um estado inválido ou inconsistente.

#### 7. Quais partes poderiam evoluir sem alterar as classes centrais do Domínio?
> **Resposta:** Graças ao uso do padrão Strategy, todas as políticas de comportamento podem evoluir de forma independente. Podemos criar novas regras de cálculo de prioridade (ex: priorizar chamados de diretores), novas regras de triagem (ex: triagem automatizada integrada com IA externa) ou integrar uma persistência em banco de dados real na camada de Infraestrutura, sem que a classe core `Chamado` precise sofrer qualquer modificação.

---

## 📈 PARTE 3: Resumo Visual da Arquitetura do Sistema

```mermaid
classDiagram
    class IAvaliavelGarantia {
        <<interface>>
        +ObterIdentificador() string
        +PossuiGarantiaAtiva(DateTime) bool
        +ObterDetalhesGarantia() string
    }

    class Equipamento {
        <<abstract>>
        +Id string
        +Nome string
        +Setor Setor
        +DataAquisicao DateTime
        +PeriodoGarantiaMeses int
        +Reincidencias int
        +RegistrarDefeitoReincidente() void
        +ObterDescricaoEspecifica()* string
    }

    class Computador {
        +Processador string
        +MemoriaRamGb int
        +SistemaOperacional string
        +EhServidor bool
    }

    class Projetor {
        +HorasUsoLampada int
        +LimiteHorasLampada int
        +RegistrarUso(int) void
    }

    class Impressora {
        +TecnologiaImpressao string
        +TotalPaginasImpressas int
        +RegistrarImpressoes(int) void
    }

    class ServicoTerceirizado {
        +IdContrato string
        +Fornecedor string
        +DataFim DateTime
        +SlaHoras int
    }

    IAvaliavelGarantia <|.. Equipamento : implementa
    IAvaliavelGarantia <|.. ServicoTerceirizado : implementa
    Equipamento <|-- Computador : herda
    Equipamento <|-- Projetor : herda
    Equipamento <|-- Impressora : herda

    class Chamado {
        +Protocolo string
        +Solicitante string
        +SetorOrigem Setor
        +EquipamentoRelacionado Equipamento
        +SituacaoAtual SituacaoChamado
        +PrioridadeAtual NivelPrioridade
        +Diagnostico string
        +Solucao string
        +AplicarEstrategiaPrioridade(ICalculoPrioridadeStrategy) void
        +Triar(DateTime, IEstrategiaTriagem, string) void
        +Reabrir(DateTime, string, IPoliticaReaberturaStrategy, string) void
    }

    Chamado --> Equipamento : associa-se
    Chamado --> Setor : pertence
```
