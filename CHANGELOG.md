# Changelog

As versões seguem o formato `MAJOR.MINOR.PATCH` descrito no [CLAUDE.md](CLAUDE.md#versionamento). A mais recente fica no início.

## [1.0.0] - 2026-12-09

Primeira versão. Aplicação desktop para Windows que acompanha uma carteira de ações e FIIs e calcula o que comprar e vender para equilibrá-la.

### Adicionado

#### Tickers
- Importação de ações e FIIs do Investidor10, com progresso, cancelamento e resumo dos erros (inseridos, atualizados e com erro).
- Cadastro e edição manual, com consulta prévia à fonte escolhida.
- Coluna **Fonte**, que mostra quem gravou cada ticker por último.
- Busca, filtros por tipo e setor, escolha de colunas, ordenação e exportação para Excel.

#### Minha posição
- Quantidade e preço médio por ticker cadastrado, com total investido. Código e tipo de ativo vêm do ticker; um código novo abre antes o cadastro do ticker.
- Exclusão, busca, filtros, ordenação e exportação para Excel.

#### Rebalanceamento
- Aba única com combo de **Tipo de ativo**: cada tipo marcado é calculado à parte, com as próprias opções, e os resultados aparecem juntos.
- Cálculo a partir dos tickers recomendados pelo usuário, com peso de equilíbrio definido pela quantidade de tickers que a carteira deve conter.
- Venda dos tickers não recomendados, com o dinheiro somado ao novo aporte.
- Excedente: vender o que passa do alvo ou mantê-lo, investindo nos demais até alcançarem a maior posição.
- Arredondamento das compras para cima ou para baixo.
- Resumo no rodapé por tipo de ativo, com o valor final da carteira, e explicação de como se chegou à quantidade do ticker selecionado.
- Colunas "Após operação" (quantidade, valor e percentual depois das compras e vendas), variação sobre o preço médio e indicação de preço atualizado no dia.
- Edição do ticker com duplo clique.
- **Criar Nota de Corretagem** com as compras e vendas da tela.
- Exportação para Excel, com planilha de resumo.

#### Nota de Corretagem
- Lista de notas com filtro por corretora, ordenação, exclusão e exportação para Excel.
- Compras, vendas e custos de cada nota, com rateio dos custos entre os itens.
- Atualização opcional de Minha posição, desfeita exatamente quando o item é alterado ou excluído.

#### Consolidados
- Carteira repartida por tipo de ativo: percentual atual, percentual alvo, valor necessário para chegar a ele e gráfico de pizza.

#### Configurações
- Cadastro de corretoras, tipos de ativo (com percentual alvo e cor) e custos da nota, com opção de ocultar.

#### Dados e distribuição
- Banco SQLite local, atualizado por migrations ao abrir o programa, e configurações salvas em JSON.
- Depois de qualquer exportação para Excel, o programa pergunta se deseja abrir o arquivo.
- 107 testes automatizados (xUnit).
- Workflow do GitHub Actions: a cada publicação na `main`, executa os testes, gera um executável único para Windows (não exige o .NET instalado) e anexa o ZIP a uma Release com o número desta versão.

### Alterado
- Projeto, pastas e solution renomeados de `GerenciadorDeTicker` para `GerenciadorDeInvestimentos`.
- Histórico de migrations unificado em uma só, `MigracaoInicial`; bancos criados antes dela devem ser recriados.
