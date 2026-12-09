# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Aplicação desktop Windows Forms (.NET 9, EF Core 8 + SQLite) para carteira de ações e FIIs: importa dados de fontes (hoje só o Investidor10), guarda posições e recomendados e calcula o rebalanceamento. Não há API, servidor nem `appsettings.json`. O [README.md](README.md) descreve as funcionalidades e as regras de negócio.

## Comandos

```powershell
dotnet build Gerenciador_De_Investimentos.sln
dotnet test Gerenciador_De_Investimentos.sln
dotnet test Gerenciador_De_Investimentos.sln --filter "FullyQualifiedName~CalculoDeRebalanceamentoTests"          # uma classe
dotnet test Gerenciador_De_Investimentos.sln --filter "FullyQualifiedName~VendeOExcessoEUsaODinheiroNasCompras"   # um teste
dotnet run --project GerenciadorDeInvestimentos/Gerenciador_De_Investimentos.csproj

dotnet ef migrations list --project GerenciadorDeInvestimentos/Gerenciador_De_Investimentos.csproj
dotnet ef migrations add NomeDaMigration --project GerenciadorDeInvestimentos/Gerenciador_De_Investimentos.csproj
```

A pasta é `GerenciadorDeInvestimentos/`, mas o projeto se chama `Gerenciador_De_Investimentos.csproj`. Não há linter nem `.editorconfig`.

## Linguagem e convenções

- Código, nomes, comentários XML, textos de tela e commits são em **português**.
- [GLOSSARY.md](GLOSSARY.md) define os termos do domínio (Posição, Recomendado, Atual, Alvo, Excesso, Ordem...) e os sinônimos a evitar. Use esses nomes e atualize o glossário quando um conceito mudar. "Ação" é o ativo; a coluna "Ação" da tela corresponde a `Ordem` no código.
- Números exibidos e digitados são pt-BR; valores financeiros são `decimal`.

## Arquitetura

Um único projeto, com pastas por funcionalidade (uma por aba — a de Configurações é `TabelasDeApoio`, distinta de `Configuracao`, que é o JSON; a de Consolidados é `Consolidados` —, mais `Origem`, `Cadastro`, `Exportacao`, `Configuracao`). Não há injeção de dependência: cada operação cria seu `GerenciadorDeInvestimentos_DBContext` com `using`.

**Telas e regras.** `Frm_Principal` só hospeda os `UserControl`s das abas. Cada aba é editável no designer (controles em `*.Designer.cs`) e não lê banco nem configuração antes de `Carregar()`. `Recarregar()` é chamado ao entrar na aba, porque os dados podem ter mudado em outra. A exceção ao designer é `Frm_TickerManual`, montado em código. As regras ficam em classes sem controles (`CalculoDeRebalanceamento`, `CadastroManualDeTicker`, `FiltroDeTickers`...), e é nelas que a lógica nova deve entrar.

`AbaRebalanceamento` é uma só aba, com um combo de marcação "Tipo de ativo" (só os tipos visíveis; ao menos um fica marcado). O cálculo é sempre por tipo: cada tipo marcado é calculado à parte, com as próprias opções em uma seção do JSON (`ConfiguracaoRebalanceamento.Secao`: `RebalanceamentoACOES`, `RebalanceamentoFII`, `Rebalanceamento<id>`; o nome antigo `Rebalanceamento` ainda é lido e some ao regravar), e os resultados são só juntados na tabela, no Excel e na nota. As opções só são editáveis com um tipo marcado. Os tipos marcados são lembrados.

**Rebalanceamento.** `LeitorDeAtivosRebalanceamento` cruza posições e recomendados → `CalculoDeRebalanceamento.Calcular` (puro) → grid (`LinhasDeRebalanceamento`) e Excel (`ExportadorRebalanceamento`). Uma mudança de coluna precisa ser feita nos dois. Uma mudança de regra precisa ser refletida em `ExplicacaoDasOpcoes` (texto abaixo de cada combo) e em `ResumoDeRebalanceamento` (parágrafo do rodapé por tipo, repetido na planilha "Resumo"). A ordem dos valores dos enums `Arredondamento` e `Excedente` é a ordem dos itens dos combos, e a de `StatusRebalanceamento` é a ordem das linhas.

**Consolidados.** `LeitorDeConsolidados` → `CalculoDeConsolidados.Calcular` (puro, com a tolerância de 2 pontos) → grid, `ObservacoesDeConsolidados` e `GraficoDePizza` (desenhado em GDI+, sem biblioteca). O percentual alvo e a cor ficam em `Tipo_Ativo_Model`; a soma máxima de 100 e o zeramento ao ocultar são regras de `CadastroDeTipoAtivo`, e a cor de um tipo novo vem de `PaletaDeCores`. Tipos de ativo usam `ICadastroComPercentualECor`, que acrescenta essas colunas ao `PainelDeCadastroSimples`.

**Aba Configurações.** `AbaConfiguracoes` tem um menu à esquerda; uma tabela nova ganha um item no menu e um painel próprio, como `PainelDeCadastroSimples`, ligado a uma classe `ICadastroSimples` (corretoras e tipos de ativo). Dados iniciais entram por `InsertData` na migration, para não voltarem depois de excluídos.

**Nota de corretagem.** A pasta `NotaDeCorretagem` tem a aba (lista), o detalhe `Frm_NotaCorretagem` (montado em código, como `Frm_TickerManual`, com o contexto aberto até Salvar), `CadastroDeNotaCorretagem` e as regras puras: `RateioDeCustos` (divisão de um custo), `RateioDaNota` (mantém as linhas de rateio) e `AtualizacaoDaPosicao` (calcula o efeito em "Minha posição" num `PlanoDePosicao`, que só grava em `Aplicar`). Cada Item guarda o efeito aplicado (veja [docs/adr/0002](docs/adr/0002-efeito-da-nota-guardado-em-cada-item.md)). Os custos são uma tabela de apoio (`CadastroSimplesDeCusto`, com a escolha extra "Natureza" do `ICadastroSimples`). Os valores de `TipoOperacaoCusto` e `TipoOperacaoItem` são persistidos e não podem mudar.

**Vínculo com o ticker.** `PosicaoAtual_Model`, `Recomendado_Model` e os itens da nota referenciam `Ticker_Model` por id, com exclusão restrita; há no máximo uma posição e um recomendado por ticker. A posição não repete código nem tipo de ativo: ambos vêm do ticker (use `Include`). Em "Minha posição", um código ainda não cadastrado abre antes o `Frm_TickerManual`.

**Fontes dos dados.** Cada fonte implementa `IFonteDeTickers` (pasta `Origem`) e é registrada em `CatalogoDeFontes`; ela só lê. `ImportadorDeTickers` (progresso, cancelamento, erros) e `GravacaoDeFonte` são comuns: uma fonte nova não deve exigir mudança em tela, banco ou gravação. Na `FonteInvestidor10`, `SiteInvestidor10Client` (intervalo entre requisições, redirecionamentos manuais) alimenta leitores que dependem de XPath sobre o HTML do site. Há duas regras de gravação em `Ticker_Model` (veja [docs/adr/0001](docs/adr/0001-gravacao-de-dados-de-varias-fontes.md)):

- `GravacaoDeFonte.Aplicar` (importação e consulta): substitui só os campos declarados em `CamposFornecidos`; a consulta (`CadastroManualDeTicker.GravarDaFonte`) mantém o nome já gravado.
- `CadastroManualDeTicker.Gravar`: campos em branco mantêm o valor atual e a fonte vira `MANUAL`.

**Coluna nova do grid de Tickers.** Além da propriedade em `Ticker_Model` e da migration, registre-a em `Helper/CatalogoColunasTicker` (grid, lista de campos e configuração salva partem dele), preencha-a no leitor correspondente e inclua-a nos campos que a fonte declara (`CamposLidos`).

**Persistência.** O banco é `basedados/base.db` ao lado do executável; `Program.Main` aplica as migrations antes de abrir a janela. Os tipos de ativo ficam em `Tipo_Ativo_Model`; Ações (id 0) e FIIs (id 1) são fixos (podem ser renomeados e ocultados, não excluídos) porque as fontes dependem deles. `Ticker_Model` guarda o id na coluna `TipoAtivo`; um tipo em uso não pode ser excluído.

**Configurações.** `basedados/configuracoes.json` é compartilhado: a aba Tickers usa a raiz e cada rebalanceamento usa uma seção própria. Quem grava deve preservar as partes dos outros (veja `ConfiguracaoTickersService.Salvar` e `ArquivoConfiguracao`). As telas da nota de corretagem guardam tamanho e largura das colunas em chaves `Janela*` (`ConfiguracaoDeJanela`).

**Dúvidas** Em caso de dúvidas ou divergências, não faça inferencias, pergunte de forma numerada e sequencial. Se não houver consenso, registre a decisão em `docs/adr/` (veja [docs/adr/0000](docs/adr/0000-adr.md)).

**Migration** Ao criar uma migration, sugira um nome curto, em português, descrevendo a alteração. 

**Commit** Não faça commit automaticamente, pergunte se deve ser feito o commit e sugira uma mensagem que será adicionada ao commit, e sugira uma mensagem curta, em português, descrevendo a alteração. Se for uma correção de bug, inclua o número do ticket (ex.: `#123`). Se for uma nova funcionalidade, descreva-a brevemente (ex.: `Adiciona filtro por tipo de ativo`). Evite mensagens genéricas como "Atualiza código" ou "Refatora".

<!-- Regras de numeração de versão do software -->
## Versionamento

### Formato
`MAJOR.MINOR.PATCH` (exemplo: 2.4.1)

- **MAJOR**: mudança que quebra a compatibilidade (ex.: remover uma função ou alterar um contrato de integração). Zera MINOR e PATCH.
- **MINOR**: nova funcionalidade compatível com a versão anterior. Zera PATCH.
- **PATCH**: correção de erro ou ajuste pequeno, sem nova funcionalidade.

### Onde a versão fica
Arquivo `Directory.Build.props`, na raiz da solução:

```xml
<!-- Versão única, aplicada a todos os projetos da solução -->
<Project>
  <PropertyGroup>
    <Version>1.0.0</Version>
  </PropertyGroup>
</Project>
```

### Quando atualizar
- Ao concluir uma alteração no código, sugira o novo número e explique o motivo.
- Só altere a versão depois da minha confirmação.
- Mudanças apenas em comentários ou documentação não geram nova versão.
- Em caso de dúvida entre MAJOR, MINOR e PATCH, pergunte.

### Histórico
A cada nova versão, registre no início do `CHANGELOG.md`:

```markdown
<!-- Modelo de registro de uma versão -->
## [1.1.0] - AAAA-MM-DD
### Adicionado
### Alterado
### Corrigido
```

<!-- Regras de documentação de funções e métodos -->
## Documentação de código

**Obrigatório:** toda função e todo método, inclusive privados e construtores, deve ter comentário XML de documentação, em português.

- `<summary>`: o que faz, quando usar, o que retorna e quais parâmetros recebe.
- `<param>`: um para cada parâmetro, com significado e valores aceitos.
- `<returns>`: o que é retornado, inclusive em casos como nulo ou lista vazia. Não usar em construtores, `void` ou `Task` sem resultado.
- `<exception>`: exceções lançadas pelo método, quando houver.

Ao criar ou alterar um método, crie ou atualize o comentário na mesma alteração.

### Modelo
```csharp
/// <summary>
/// Uso: busca o nome de um cliente para exibição em telas e relatórios.
/// Parâmetros: codigoCliente (código do cliente).
/// Retorno: nome do cliente, ou null se não for encontrado.
/// </summary>
/// <param name="codigoCliente">Código do cliente. Deve ser maior que zero.</param>
/// <returns>Nome do cliente, ou null se não for encontrado.</returns>
/// <exception cref="ArgumentOutOfRangeException">Código menor ou igual a zero.</exception>
public string? BuscarNomeCliente(int codigoCliente)
{
    // Valida o parâmetro antes de consultar
    if (codigoCliente <= 0)
        throw new ArgumentOutOfRangeException(nameof(codigoCliente));

    // Consulta o repositório de clientes
    return _repositorio.ObterNome(codigoCliente);
}
```

## Testes

xUnit em `Gerenciador_De_Investimentos.Tests`. Não há `InternalsVisibleTo`: só tipos `public` são testáveis (várias classes de regra, como `FiltroDeTickers`, são `internal`). Testes de banco usam SQLite em memória com `Database.Migrate()`, passando `DbContextOptions` ao contexto; o construtor sem parâmetros usa o banco real.

