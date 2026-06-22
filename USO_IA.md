# Registro de Uso de Inteligência Artificial

Este documento detalha o registro do uso de ferramentas de Inteligência Artificial no desenvolvimento do projeto, detalhando os prompts estruturados enviados pela equipe, as soluções recebidas da IA e as decisões técnicas tomadas.

---

## 🛠️ Detalhes das Interações (Prompts e Respostas)

### Interação 1: Análise de Requisitos e Definição da Arquitetura
* **Prompt Enviado pela Equipe**:
  ```text
  Por favor, leia o arquivo contido em 'Cler.pdf' com a especificação de requisitos do projeto prático de POO. 
  Gere uma estrutura de solução em C# (.NET 10) organizada em múltiplos projetos físicos para manter a separação de responsabilidades (Domain-Driven Design / Clean Architecture). 
  A solução deve conter:
  1. Projeto para o domínio puro (Domain), sem dependências externas;
  2. Projeto para regras de aplicação e lógica de fluxo (Application);
  3. Projeto para simulação de infraestrutura, logs e relatórios (Infrastructure);
  4. Projeto executável do tipo Console para rodar a demonstração (ConsoleApp).
  Crie a solução e os arquivos .csproj e configure as referências entre eles.
  ```
  
* **Resposta Recebida**:
  * Análise do escopo do problema de gerenciamento de chamados técnicos e manutenção de equipamentos.
  * Geração do arquivo de solução `TrabalhoPoo.slnx` e dos projetos de classes separados por responsabilidade.
  * Criação dos enums de estado do chamado (`SituacaoChamado`, `CategoriaChamado`, `NivelPrioridade`) e exceções básicas de domínio (`RegraNegocioException`).

* **Trechos do Projeto Influenciados**:
  * Configuração da solução, do diretório do projeto e dependências entre projetos no build.

---

### Interação 2: Modelagem das Entidades e Regras de Domínio
* **Prompt Enviado pela Equipe**:
  ```text
  Com base na arquitetura definida, implemente o modelo de domínio do sistema. 
  Crie a classe abstrata Equipamento, contendo o estado comum compartilhado (ID, nome, data de aquisição, garantia) e o comportamento comum de registrar falhas. 
  Sob ela, herde os tipos específicos: Computador, Projetor e Impressora, especializando suas propriedades de hardware e seus métodos de descrição e criticidade operacional. 
  Adicionalmente, defina uma interface 'IAvaliavelGarantia' para expor a verificação de garantia. 
  Crie uma classe ServicoTerceirizado (que represente contratos de terceiros e não herda de Equipamento) e faça com que implemente essa interface. 
  Isso servirá para demonstrarmos o conceito de polimorfismo sem hierarquia comum de classes.
  ```
  
* **Resposta Recebida**:
  * Implementação da classe base `Equipamento.cs` e suas subclasses concretas (`Computador.cs`, `Projetor.cs`, `Impressora.cs`).
  * Implementação de `ServicoTerceirizado.cs` e da interface `IAvaliavelGarantia.cs`.
  * Criação da estrutura robusta da entidade rica `Chamado.cs` protegendo as propriedades internas.

* **Trechos do Projeto Influenciados**:
  * Todos os arquivos da pasta `TrabalhoPoo.Domain/Entities` e `TrabalhoPoo.Domain/Interfaces`.

---

### Interação 3: Injeção de Comportamento via Strategy Pattern
* **Prompt Enviado pela Equipe**:
  ```text
  Para evitar o acoplamento do fluxo do chamado com regras que variam de acordo com o contexto operacional (evitando blocos aninhados de if/else e switch/case nas classes de domínio), implemente o padrão de projeto comportamental Strategy.
  Crie interfaces de Strategy no Domain e implemente variações concretas no Application e no Infrastructure para:
  - Cálculo de prioridade do chamado (base vs. setor crítico vs. sob garantia);
  - Política de triagem (manual obrigatória vs. automática direta);
  - Seleção de equipe técnica (por setor vs. por categoria de chamado);
  - Verificação de validade de garantia (padrão fabricante vs. garantia estendida contratada);
  - Log de auditoria (console colorido vs. lista de auditoria em memória);
  - Relatório técnico (simplificado em uma linha vs. relatório detalhado formatado).
  O Chamado deve receber os contratos das estratégias por parâmetro em seus métodos e delegar a decisão.
  ```
  
* **Resposta Recebida**:
  * Estruturação de interfaces em `Domain/Strategies`.
  * Criação de estratégias de negócios em `Application/Strategies` (cálculo de prioridades, controle de datas limites de reabertura, garantia estendida, etc.).
  * Criação de estratégias de infraestrutura simulada em `Infrastructure/Strategies` (relatórios e logs de auditoria).

* **Trechos do Projeto Influenciados**:
  * Lógica operacional de `Chamado.cs` e os arquivos de estratégias concretas.

---

### Interação 4: Resolução de Warnings do Compilador e Ajuste do Ciclo de Reabertura
* **Prompt Enviado pela Equipe**:
  ```text
  Ao executar o build no .NET 10, percebi que algumas propriedades de preenchimento tardio na classe Chamado (como TecnicoResponsavel, Diagnostico e Solucao) estão gerando avisos do compilador de tipos de referência não anuláveis sem inicialização (CS8618).
  Por favor, declare essas propriedades como nullable explicitamente.
  Adicionalmente, verifiquei que o ciclo de reabertura falha ao tentar reiniciar o atendimento, pois o chamado vai para a situação 'Reaberto', mas os métodos de vínculo técnico e início de diagnóstico exigiam estritamente que a situação fosse 'Encaminhado' ou 'AguardandoTecnico'. 
  Ajuste a máquina de estados interna do chamado para permitir transições limpas a partir do estado 'Reaberto'.
  ```
  
* **Resposta Recebida**:
  * Correção de 9 warnings de compilação em `Chamado.cs` com a adição do operador nullable `?` nas propriedades necessárias.
  * Ajuste das guardas de segurança em `VincularTecnico` e `IniciarDiagnostico` em `Chamado.cs` para validar e permitir o fluxo após reaberturas.

* **Trechos do Projeto Influenciados**:
  * Ajustes finais de lógica de controle de estado em `Chamado.cs`.

---

### Interação 5: Criação do Projeto de Testes Unitários com xUnit
* **Prompt Enviado pela Equipe**:
  ```text
  Para consolidar a corretude da aplicação e assegurar que as regras de negócio mínimas (R1 a R16) e regras de negócio adicionais criadas por nós (R17 a R20) permaneçam protegidas contra regressão, adicione um projeto de testes automatizados utilizando xUnit (.NET 10).
  O projeto de testes deve fazer referência a Domain e Application e testar exaustivamente cenários de sucesso (fluxo feliz) e cenários de exceção de transições de estados e validações de regras. 
  Escreva pelo menos 15 testes e garanta que todos passem com sucesso.
  ```
  
* **Resposta Recebida**:
  * Inicialização do projeto de testes unitários `TrabalhoPoo.Tests` com vinculação à solução `.slnx`.
  * Escrita da classe de teste `RegrasNegocioTests.cs` cobrindo 15 cenários de testes detalhados de regras de negócio.
  * Execução dos testes via CLI com resultado 100% de sucesso.

* **Trechos do Projeto Influenciados**:
  * Adicionado o projeto `TrabalhoPoo.Tests` e o arquivo `RegrasNegocioTests.cs`.

---

## 💡 Resumo do que foi aprendido
1. **Modelagem Orientada a Domínio (DDD) em POO**: A separação de lógica de domínio pura (entidades e interfaces de contrato) em um projeto isolado (`TrabalhoPoo.Domain`) impede o acoplamento com frameworks ou lógica de console, tornando o núcleo de negócio testável e limpo.
2. **Strategy Pattern para Manutenibilidade**: O uso do padrão Strategy permitiu alterar dinamicamente o cálculo de prioridades, triagem, garantias e formatos de relatórios sem alterar nenhuma linha de código da classe `Chamado` ou de `Equipamento`, eliminando grandes blocos de `if-else`/`switch-case`.
3. **Polimorfismo com Interfaces**: O uso de `IAvaliavelGarantia` provou que interfaces são fundamentais para viabilizar comportamentos polimórficos entre classes conceitualmente desligadas (ex: equipamentos físicos vs. serviços contratados em nuvem).
4. **Tratamento de Estado na Entidade**: Manter o controle do ciclo de vida e a validação de regras de transição dentro do próprio objeto `Chamado` (Tell, Don't Ask) protege a integridade dos dados e do processo.

---

## ⚖️ Decisões Aceitas, Adaptadas ou Descartadas

### ✅ Decisões Aceitas
* **Estrutura de Projetos Separados**: A divisão em 4 projetos (`Domain`, `Application`, `Infrastructure`, `ConsoleApp`) sugerida pela IA foi aceita integralmente por refletir fielmente a exigência de separação de responsabilidades do trabalho acadêmico.
* **Uso de In-Memory e Console Logs**: A simulação em memória do histórico e dos relatórios foi adotada conforme permitido pelo enunciado, focando na pureza da orientação a objetos.

### 📐 Decisões Adaptadas
* **Fluxo de Transições no Estado `Reaberto`**: Inicialmente, a máquina de estados exigia que todo diagnóstico passasse por `AguardandoTecnico` após a triagem. Adaptamos a regra para permitir que chamados em situação `Reaberto` possam iniciar diagnóstico ou vincular técnico diretamente, espelhando com precisão o cenário prático onde o mesmo técnico retoma o atendimento imediatamente.
* **Garantia Estendida como Strategy**: Adaptamos a estratégia de garantia estendida para que adicionasse dinamicamente meses de vigência à propriedade base de garantia de fabricante do equipamento, estendendo de forma flexível as validações.

### ❌ Decisões Descartadas
* **Uso de Bancos de Dados**: A possibilidade de acoplar um banco de dados leve (como SQLite) ou biblioteca de mapeamento (Entity Framework Core) foi descartada para evitar complexidade desnecessária de infraestrutura e focar estritamente nas regras de negócio e nos conceitos puristas de POO (herança, encapsulamento, polimorfismo).
