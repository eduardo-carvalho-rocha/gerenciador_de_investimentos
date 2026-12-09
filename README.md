# Gerenciador de Investimentos

Aplicação desktop (C#, .NET 9, Windows Forms) para quem mantém uma carteira de ações e FIIs da B3 e quer decidir o que comprar e o que vender sem montar planilhas à mão.
Ela importa cotações e indicadores do Investidor10, guarda posições, recomendados e notas de corretagem em um SQLite local e calcula o rebalanceamento: todos os recomendados de um mesmo tipo passam a ter o mesmo peso.
Não há servidor, conta ou chave de API, e as regras de cálculo ficam em classes puras, testáveis sem tela.

> A aplicação não recomenda ativos nem executa ordens. Quem escolhe os recomendados é o usuário; o sistema faz as contas.

## Destaques

- **Domínio real, regras explícitas.** Rebalanceamento por tipo de ativo, rateio de custos de nota de corretagem, preço médio e comparação com percentuais alvo, todos em `decimal`.
- **Regras isoladas da interface.** Cálculos são funções puras sobre `records` imutáveis; 107 testes xUnit passam, vários contra um SQLite real em memória.
- **Integração externa resiliente.** Scraping educado (intervalo entre requisições, redirecionamentos controlados, cancelamento e erros por ativo) por trás de um contrato que aceita novas fontes sem mexer em tela, banco ou gravação.
- **Decisões registradas.** Duas [ADRs](docs/adr/), um [glossário](GLOSSARY.md) do domínio e comentários XML em todos os métodos.
- **Entrega automatizada.** A cada publicação na `main`, o GitHub Actions testa, gera um executável único (sem exigir o .NET instalado) e cria a Release com a versão do `Directory.Build.props`.

---

## Como executar

### Executável pronto

Baixe o ZIP `GerenciadorDeInvestimentos-vX.Y.Z-win-x64.zip` na página de Releases do repositório e execute. Ele inclui o .NET; não há instalação.

### A partir do código

Requisitos: Windows, SDK do .NET 9 e acesso à internet só para importar ou consultar cotações. Não há banco de dados externo, `appsettings.json`, `.env` ou chaves.

```powershell
git clone https://github.com/eduardo-carvalho-rocha/gerenciador_de_ticker.git
cd gerenciador_de_ticker

dotnet build Gerenciador_De_Investimentos.sln
dotnet test Gerenciador_De_Investimentos.sln
dotnet run --project GerenciadorDeInvestimentos/Gerenciador_De_Investimentos.csproj
```

Na primeira execução, o banco é criado e as migrations são aplicadas. Os dados ficam em `basedados/` ao lado do executável (em desenvolvimento, `GerenciadorDeInvestimentos/bin/Debug/net9.0-windows7.0/basedados/`), então `Debug` e `Release` têm bancos distintos.

### Primeiro uso

1. Na aba **Tickers**, importe ações e/ou FIIs (ou use **Adicionar manualmente** para poucos ativos, o que é bem mais rápido).
2. Em **Minha posição**, cadastre ticker, preço médio e quantidade.
3. Em **Rebalanceamento**, marque os **Tipos de ativo**, adicione os recomendados, informe o novo aporte e a quantidade de ativos que a carteira deve conter, e escolha o arredondamento e o que fazer com o excedente.
4. Exporte para Excel ou use **Criar Nota de Corretagem** para registrar as compras e vendas. Em **Configurações**, defina o percentual alvo de cada tipo e compare em **Consolidados**.

---

## Funcionalidades e regras de negócio

### Tickers

- Fonte de importação escolhida pelo usuário (hoje, Investidor10) e lembrada. A coluna **Fonte** mostra quem gravou cada ticker por último (`INVESTIDOR10` ou `MANUAL`).
- Importação separada de ações e de FIIs, com progresso, cancelamento e resumo (inseridos, atualizados, com erro).
- Ações: preço, liquidez diária, setor e indicadores de valuation, eficiência, rentabilidade, dividendos e endividamento. FIIs: preço, liquidez diária, P/VP, Dividend Yield, tipo de fundo e vacância.
- **Adicionar manualmente** consulta primeiro o código na fonte; se não o achar (ou o site falhar), libera o preenchimento. Duplo clique em uma linha edita o ticker.
- Busca sem diferenciar acentos, filtros por tipo e setor, escolha de colunas, ordenação e exportação para Excel.

### Minha posição

- Quantidade e preço médio por ticker; cadastrar o mesmo código atualiza a posição existente.
- A posição é sempre de um ticker cadastrado: código e tipo de ativo vêm dele. Um código novo abre antes o cadastro do ticker, e desistir dele desiste da posição.
- Total investido, exclusão, busca, filtros, ordenação e exportação.
- O preço médio é informado pelo usuário e pode ser atualizado pelas notas de corretagem, mas a posição continua editável à mão.

### Rebalanceamento

Uma só aba, com um combo de marcação **Tipo de ativo** (só os visíveis; ao menos um fica marcado, e a escolha é lembrada). Cada tipo marcado é calculado à parte, com as próprias opções, e os resultados são juntados na tabela, no Excel e na nota.

Cada ticker recebe um **status** e uma **ordem**:

| Status | Condição | Ordem possível |
|---|---|---|
| `NOVO` | Recomendado, sem posição | Comprar |
| `MANTER` | Recomendado, com posição | Comprar ou vender parcial (excedente) |
| `VENDER` | Com posição, não recomendado | Vender tudo |

O **alvo** de cada recomendado é:

```
alvo = (valor atual dos recomendados com cotação + dinheiro disponível) / maior(meta, nº de recomendados)
```

- Com meta 20, cada ticker deve pesar 5%. Com menos recomendados que a meta, a parte dos que faltam fica reservada.
- Mantendo o excedente, o alvo passa a ser o valor da maior posição recomendada, para os demais a alcançarem.
- O **dinheiro disponível** é o novo aporte mais as vendas dos não recomendados, somado ao excedente quando ele é vendido. As compras completam cada recomendado até o alvo, mesmo que passem do disponível.

| Opção | Escolhas |
|---|---|
| Arredondamento das compras | Para cima (1,01 → 2) ou para baixo (1,99 → 1) |
| Excedente (o que passa do alvo) | Manter ou vender (em unidades inteiras, para baixo) |

Ativos sem preço ficam fora do cálculo e são listados em um aviso. A coluna **Atual** indica se o preço foi atualizado no dia.

Também há:

- Resumo no rodapé, por tipo: tickers acima do peso, o que será vendido, o dinheiro disponível, o valor final da carteira e quanto falta ou sobra. Clicar em um ticker explica, abaixo, como se chegou à quantidade dele.
- Variação sobre o preço médio e percentual atual na carteira.
- Colunas "Após operação": quantidade, valor e percentual de cada ticker depois das compras e vendas.
- Meta de quantidade de ativos por tipo, conferida contra os recomendados.
- Exportação para Excel com cabeçalhos agrupados, cores e uma planilha de resumo. Em toda exportação, o programa pergunta se deseja abrir o arquivo.

### Nota de Corretagem

- Lista com atualização, data, corretora, total comprado (azul) e vendido (vermelho), sem os custos; filtro por corretora, ordenação, exportação e exclusão com confirmação.
- No detalhe: data, corretora, número (opcional; repetido na mesma corretora e data só avisa), itens (compra ou venda de um ticker cadastrado) e custos. Nada é gravado até **Salvar**.
- **Rateio:** cada custo pode ser dividido entre os itens, proporcional ao volume. Digitar o valor de um item o fixa, e o resto é dividido entre os demais. Fixar acima do total impede a gravação; centavos de arredondamento ficam com o item de maior volume.
- **Criar Nota de Corretagem**, no Rebalanceamento: cria a nota de hoje com as compras e vendas da tela, ao preço atual.
- **Minha posição:** ao salvar, o programa mostra o efeito e pergunta se deve atualizar. A compra soma a quantidade e entra no preço médio com a parte dos custos; a venda só diminui a quantidade; posição zerada deixa de existir. Cada item guarda o que lançou, então alterar ou excluir um item aplicado desfaz exatamente esse efeito ([ADR 0002](docs/adr/0002-efeito-da-nota-guardado-em-cada-item.md)).

### Consolidados

- Uma linha por tipo de ativo visível: **% Alvo**, **R$ Atual**, **% Atual** e **R$ Necessário**, mais o total e um gráfico de pizza com as cores dos tipos (desenhado em GDI+, sem biblioteca).
- **R$ Necessário** é `% Alvo × total − R$ Atual`, sem dinheiro novo: vermelho para comprar, azul para vender. Até 2 pontos percentuais de diferença aparece como **OK**; sem percentual definido, **—**.
- Tipos ocultos e posições sem preço ficam fora do total e são informados abaixo da tabela.
- Os percentuais alvo não alteram o cálculo do Rebalanceamento.

### Configurações

- **Corretoras** (C6, XP, Genial, Rico e Clear vêm cadastradas), **tipos de ativo** e **custos da nota**, cada um com adicionar, editar, excluir e ocultar. Nomes são obrigatórios e únicos, ignorando maiúsculas e espaços nas pontas.
- Exclusão é definitiva e bloqueada se houver uso (corretora com notas, custo usado em nota, tipo com tickers); nesse caso, use Ocultar. Os dados iniciais não voltam depois de excluídos.
- **Tipo de ativo:** tem **% Alvo** (soma máxima de 100%) e **cor**; ocultar um tipo zera o percentual. Ações e FIIs podem ser renomeados e ocultados, mas não excluídos, porque as fontes dependem deles. Um tipo novo começa com 0% e uma cor bem diferente das usadas.
- **Custo da nota:** Corretagem, Taxa de liquidação, Emolumentos, ISS e IRRF (Débito) vêm cadastrados. A natureza, Débito ou Crédito, não muda depois que uma nota o usa.

---

## Arquitetura e decisões técnicas

É um monólito desktop em um único projeto, com **pastas por funcionalidade** (uma por aba, mais `Origem`, `Cadastro`, `Exportacao`, `Configuracao`), e não projetos por camada.

| Papel | Exemplos |
|---|---|
| Interface (`UserControl` e formulários) | `Frm_Principal`, `AbaTickers`, `AbaMinhaPosicao`, `AbaRebalanceamento`, `AbaNotaCorretagem`, `AbaConsolidados`, `AbaConfiguracoes` |
| Regras sem dependência de controles | `CalculoDeRebalanceamento`, `CalculoDeConsolidados`, `RateioDeCustos`, `AtualizacaoDaPosicao`, `CadastroManualDeTicker`, `CadastroDeRecomendado`, `CadastroDeTipoAtivo` |
| Integração externa | `Origem/`: contrato das fontes, importação comum e leitores do Investidor10 |
| Persistência | `GerenciadorDeInvestimentos_DBContext` (EF Core) e `configuracoes.json` |

```mermaid
graph TD
    Site[Investidor10] -->|HTML| Cliente[SiteInvestidor10Client]
    Cliente --> Leitores[Leitores de lista e detalhe<br/>HtmlAgilityPack]
    Leitores --> Fonte[FonteInvestidor10<br/>IFonteDeTickers]
    Fonte --> Importador[ImportadorDeTickers + GravacaoDeFonte]
    Importador --> DB[(SQLite<br/>basedados/base.db)]

    UI[Abas WinForms] -->|cadastros, posições,<br/>recomendados, notas| DB
    DB --> Leitor[LeitorDeAtivosRebalanceamento]
    Leitor -->|AtivoRebalanceamento| Calculo[CalculoDeRebalanceamento<br/>função pura]
    Calculo -->|ResultadoRebalanceamento| UI
    DB --> Cons[CalculoDeConsolidados<br/>função pura]
    Cons --> UI
    UI --> Excel[Exportação .xlsx<br/>ClosedXML]
    UI <--> Config[configuracoes.json]
```

### Decisões e trade-offs

**Cálculo como função pura.** `CalculoDeRebalanceamento.Calcular` e `CalculoDeConsolidados.Calcular` recebem `records` imutáveis e devolvem linhas e totais, sem acessar banco, relógio ou tela. As regras são testadas com poucos dados.

**`decimal` e arredondamento.** Antes de converter um valor em quantidade inteira, a divisão é arredondada a 8 casas, para que um resíduo como `99,9999999…` não vire 99 ações. A venda de excedente é sempre para baixo e limitada ao que há em carteira.

**SQLite embarcado, migrations na inicialização.** `Database.Migrate()` roda no `Main` antes de a janela abrir, de forma síncrona de propósito (o `Main` do WinForms é STA e a tela não pode consultar tabelas inexistentes). O histórico está unificado em `MigracaoInicial`; um banco criado antes dessa unificação tem outro histórico e deve ser recriado ou exportado. *Custo:* um usuário, uma máquina, sem backup automático.

**Integridade no banco.** Índice único no código do ticker; relação 1:1 entre recomendado e ticker; no máximo uma posição por ticker; posição, recomendado e itens de nota referenciam o ticker por id, com exclusão restrita. Os testes verificam essas restrições em um SQLite real.

**Fontes intercambiáveis.** Uma fonte (`IFonteDeTickers`) só lê. Progresso, cancelamento, erros e gravação são comuns, então uma fonte nova exige uma classe e uma linha em `CatalogoDeFontes`. Cada fonte declara os campos que fornece, e só eles substituem o que está gravado ([ADR 0001](docs/adr/0001-gravacao-de-dados-de-varias-fontes.md)).

**Cotações por scraping, não por API.** Não exige cadastro nem chave. A leitura usa XPath com HtmlAgilityPack, e os rótulos dos indicadores são normalizados (sem acentos, espaços e pontuação) antes do mapeamento. *Custo:* uma mudança de layout do site quebra a importação; é a maior fragilidade do projeto.

**Importação educada, resiliente e cancelável.**
- Intervalo aleatório de 1 a 5 s entre requisições, timeout de 30 s e `User-Agent` que identifica a aplicação.
- Cada ticker é gravado assim que lido: cancelar ou falhar no meio não descarta o que já foi importado.
- Falha de rede, timeout ou página sem dados em um ativo vai para o resumo, e a importação segue.
- `async`/`await` com `IProgress<T>` e `CancellationToken` mantêm a interface responsiva.
- Redirecionamentos seguidos manualmente: no máximo 5, só no mesmo domínio e promovidos de volta a HTTPS.

*Custo:* como as requisições são sequenciais e espaçadas, importar centenas de ativos leva vários minutos, e uma nova importação sobrescreve, nos campos que a fonte fornece, o que foi editado à mão.

**Telas leem o banco, nunca o site.** Para o usuário não decidir com cotação antiga sem perceber, a coluna **Atual** marca o que foi atualizado no dia.

**Efeito da nota guardado em cada item.** A posição também é editada à mão, então desfazer uma nota subtrai exatamente o que ela lançou, em vez de refazer a posição a partir das notas ([ADR 0002](docs/adr/0002-efeito-da-nota-guardado-em-cada-item.md)).

**Configurações tolerantes a falhas.** Preferências (colunas, larguras, ordenação, filtros, opções por tipo de ativo, tamanho das janelas) vão para um JSON compartilhado: cada tela preserva as seções das outras ao gravar, a escrita é atômica (arquivo temporário renomeado), valores inválidos são descartados na leitura e um arquivo corrompido resulta na configuração padrão.

**Linguagem do domínio.** O [`GLOSSARY.md`](GLOSSARY.md) define termos como *Posição*, *Recomendado*, *Alvo*, *Excesso* e *Ordem*, usados nos nomes das classes e na interface. Por isso o código é em português.

### Estrutura do projeto

```
Gerenciador_De_Investimentos.sln
├── GerenciadorDeInvestimentos/            Aplicação (Gerenciador_De_Investimentos.csproj)
│   ├── Program.cs                  SQLite, migrations e janela principal
│   ├── Frm_Principal.cs            Janela que reúne as abas
│   ├── Tickers/                    Aba Tickers: grid, filtros, colunas, importação
│   ├── MinhaPosicao/               Aba Minha posição
│   ├── Rebalanceamento/            Aba Rebalanceamento: cálculo, leitura, resumo e explicações
│   ├── NotaDeCorretagem/           Aba Nota de Corretagem: notas, rateio e atualização da posição
│   ├── Consolidados/               Aba Consolidados: carteira por tipo e gráfico de pizza
│   ├── TabelasDeApoio/             Aba Configurações: corretoras, tipos de ativo e custos
│   ├── Cadastro/                   Regras de cadastro (ticker, recomendados, corretoras, custos, tipos)
│   ├── Origem/                     Fontes de importação (Investidor10)
│   ├── Exportacao/                 Geração de arquivos Excel
│   ├── Configuracao/               Leitura e gravação do configuracoes.json
│   ├── Model/  DBContext/  Migrations/
│   ├── Controles/                  Campos numéricos com máscara
│   └── Helper/                     Caminhos, números pt-BR, catálogo de colunas
├── GerenciadorDeInvestimentos.Tests/      Testes xUnit
├── docs/adr/                       Decisões de arquitetura
├── GLOSSARY.md                     Vocabulário do domínio
└── CHANGELOG.md                    Histórico de versões
```

### Stack

| Tecnologia | Versão | Papel |
|---|---|---|
| C# / .NET (`net9.0-windows7.0`) | 9 | Linguagem e runtime, com *nullable reference types* |
| Windows Forms | — | Interface desktop |
| Entity Framework Core + `Sqlite.Core` | 8.0.0 | Mapeamento, consultas e migrations |
| `SQLitePCLRaw.bundle_e_sqlite3` | 3.0.3 | Binário nativo do SQLite |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.7 | Migrations (somente desenvolvimento) |
| HtmlAgilityPack | 1.13.1 | Leitura do HTML do Investidor10 |
| ClosedXML | 0.105.1 | Planilhas `.xlsx` sem precisar do Excel |
| `System.Text.Json` | — | Arquivo de configurações |
| xUnit | 2.9.2 | Testes automatizados |
| GitHub Actions | — | Testes, executável único e Release |

---

## Exemplo do cálculo

A aplicação não expõe API HTTP; o contrato central é o método de cálculo, usado assim nos testes:

```csharp
var ativos = new[]
{
    // Ticker, Empresa, PrecoAtual, RecomendadoTickerId, TemPosicao, PrecoMedio, Qtd
    new AtivoRebalanceamento("PETR4", "Petrobras", 10m, 1,    true,  8m,  300m),
    new AtivoRebalanceamento("VALE3", "Vale",      10m, 2,    false, 0m,  0m),
    new AtivoRebalanceamento("ITUB4", "Itaú",      20m, null, true,  25m, 100m),
};

var resultado = CalculoDeRebalanceamento.Calcular(
    ativos,
    valorInformado: 1000m,
    meta: 2,
    Excedente.Vender,
    Arredondamento.ParaBaixo);
```

Resultado (preços fictícios):

| Ticker | Status | Ordem | Quantidade | Observação |
|---|---|---|---|---|
| VALE3 | `NOVO` | Comprar | 300 | Passa a 50% dos recomendados |
| PETR4 | `MANTER` | Comprar | 0 | Já vale o alvo de R$ 3.000 |
| ITUB4 | `VENDER` | Vender tudo | 100 | Os R$ 2.000 entram nas compras |

## Arquivo de configurações

`basedados/configuracoes.json` é criado e mantido pela interface. Trecho ilustrativo:

```json
{
  "Colunas": [{ "Propriedade": "PrecoAtual", "Largura": 140 }],
  "OrdenarPor": "Ticker",
  "OrdemCrescente": true,
  "FiltroTipo": "FII",
  "RebalanceamentoACOES": {
    "Meta": 10,
    "Valor": "1.000,00",
    "Arredondamento": "ParaBaixo",
    "Excedente": "Manter",
    "Larguras": {}
  },
  "JanelaNotaDeCorretagem": {
    "Largura": 1180,
    "Altura": 800,
    "Colunas": { "Itens.Ticker": 110 }
  }
}
```

---

## Qualidade, segurança e boas práticas

**Testes (107 casos xUnit):**
- Rebalanceamento: excedente, meta, arredondamento, resíduo de divisão, ativos sem cotação, variação e valores após a operação.
- Consolidados: percentuais, diferença necessária e tolerância de 2 pontos.
- Tipos de ativo: soma máxima de 100%, zeramento ao ocultar, tipos fixos e cor de tipo novo.
- Nota de corretagem: rateio, cadastro e efeito aplicado e desfeito na posição.
- Posição ligada ao ticker, recomendados e corretoras, com restrições verificadas em SQLite em memória (não um provedor falso).
- Gravação do que vem de uma fonte, com fonte falsa: campos não fornecidos, data sem preço e item com erro.
- Configuração (preservação de seções, formato antigo) e conteúdo do Excel, lido de volta após a gravação.
- Leitura de vacância de FIIs e de indicadores de ações a partir de HTML.

**Validação de entrada:** o cadastro manual valida o formato do código, nome obrigatório e números em pt-BR, e reporta todos os erros de uma vez. Campos monetários e de quantidade usam controles com máscara.

**Tratamento de erros:** as exceções são tratadas no ponto da operação (banco, rede, E/S), com mensagem ao usuário; os filtros `catch ... when` limitam a captura aos tipos esperados.

**Segurança:** sem credenciais no repositório; acesso ao banco por EF Core (consultas parametrizadas); dados só na máquina local; requisições por HTTPS. O banco não é criptografado.

**Documentação de código:** todo método, inclusive privado, tem comentário XML em português.

---

## Limitações conhecidas e próximos passos

### Limitações

- **Dependência do HTML de terceiros.** Só há uma fonte de cotações; quem usar o projeto deve respeitar os termos do Investidor10.
- **Sem proventos nem imposto.** As notas registram compras, vendas e custos e podem atualizar a posição, mas não há proventos, rentabilidade ou apuração de imposto, e a posição não é derivada das notas.
- **Somente Windows**, um usuário e um banco local, sem autenticação.
- **Acoplamento nas telas.** O acesso a dados é criado diretamente nos formulários e classes de cadastro (`new GerenciadorDeInvestimentos_DBContext()`), sem injeção de dependência.
- **Cobertura parcial.** Faltam testes para o importador, o leitor de listas, a conversão de números pt-BR e os filtros.
- **Sem logs nem tratamento global de exceções.** O fluxo de CI só roda na `main` (para a Release); pull requests não são testados automaticamente.
- **Versões do EF Core desalinhadas** (runtime 8.0.0, ferramentas 10.0.7, em um projeto .NET 9).

### Roadmap

1. Testes dos leitores com páginas HTML salvas, para detectar quebras de layout.
2. Build e testes em pull requests, além da Release na `main`.
3. Log em arquivo e handler global de exceções.
4. Novas fontes, como planilhas ou uma API oficial.
5. Alinhamento das versões do EF Core.
6. Proventos, rentabilidade e posição derivada das notas.
7. Importação mais rápida: pular ativos já atualizados no dia, antes de considerar paralelismo (que aumentaria a carga sobre o site).
8. Backup do banco e instalador.
9. Separar o domínio em um projeto sem dependência de Windows Forms (hoje `ApresentacaoDaOrdem` usa `Color`), abrindo caminho para outra interface.
