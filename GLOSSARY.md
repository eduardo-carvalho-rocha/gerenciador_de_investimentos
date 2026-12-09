# Gerenciador de Ticker

Apoia o investidor na escolha de ações e fundos imobiliários para a sua carteira.

## Language

**Ticker**:
Um ativo negociado na bolsa, de um Tipo de ativo (como ação ou fundo imobiliário), identificado pelo seu código de negociação, como PETR4.

**Tipo de ativo**:
A categoria de um Ticker, escolhida pelo usuário numa lista que ele mantém. Começa com Ações e FIIs, que não podem ser excluídos porque a importação sabe lê-los; o usuário pode criar outros, como BDR, que não têm importação. Pode ser Oculto como a Corretora; ao ser ocultado perde o Percentual alvo e fica fora dos Consolidados. Cada um tem uma cor, que o identifica nos gráficos.
_Avoid_: Classe, categoria, tipo (sozinho, que se confunde com o Tipo / Setor)

**Percentual alvo**:
Quanto da Carteira o usuário quer ter num Tipo de ativo. A soma de todos não passa de 100%, mas pode ficar abaixo. É diferente do Alvo, que é o valor de cada Ticker no Rebalanceamento, e não muda o Rebalanceamento.
_Avoid_: Alvo (sozinho), Meta

**Consolidados**:
A visão da Carteira repartida por Tipo de ativo, comparando o que se tem com o Percentual alvo.

**Carteira**:
O conjunto das Posições. Nos Consolidados, o total dela soma o Valor atual dos Tipos de ativo visíveis: ficam de fora os Ocultos e as Posições sem preço.

**Valor atual**:
Quanto as Posições valem ao preço atual dos Tickers (quantidade vezes preço), somadas por Tipo de ativo.
_Avoid_: Valor investido (que é pelo preço médio)

**Percentual atual**:
Quanto o Valor atual de um Tipo de ativo representa do total da Carteira.

**Valor necessário**:
Quanto comprar ou vender de um Tipo de ativo para ele chegar ao Percentual alvo, redistribuindo o total que já existe, sem dinheiro novo. Uma diferença de até 2 pontos percentuais entre o Percentual atual e o alvo é considerada OK. Sem nenhum Percentual alvo definido, não há Valor necessário.

**Fonte**:
De onde veio a última gravação dos dados de um Ticker: um lugar de onde se importa, como o Investidor10, ou o próprio usuário (MANUAL). Não diz de onde veio cada dado: um Ticker pode conservar informações de uma Fonte anterior.
_Avoid_: Origem

**Corretora**:
Uma instituição pela qual o usuário investe, como a XP. É conhecida só pelo nome, e não há duas com o mesmo.
_Avoid_: Banco, instituição

**Oculta**:
Uma Corretora que continua cadastrada, mas deixa de ser oferecida. Ocultar não é excluir: o usuário pode reexibi-la.
_Avoid_: Inativa, desativada

**Recomendado**:
Um Ticker que o próprio usuário marcou, à mão, como recomendado. Cada Ticker é Recomendado no máximo uma vez: não faz sentido recomendar o mesmo Ticker duas vezes, então a nova tentativa avisa o usuário e apenas renova a data de atualização do Recomendado.
_Avoid_: Recomendação automática, histórico de recomendações

**Posição**:
O que o usuário tem de um Ticker na carteira: quantidade e preço médio de compra. Há no máximo uma por Ticker, e o Tipo de ativo dela é o do Ticker.
_Avoid_: Estoque

**Atual**:
Um Ticker cujo preço foi atualizado hoje. O que foi atualizado antes de hoje, ou nunca, não está Atual.

**Meta**:
A quantidade de Tickers diferentes que o usuário quer ter sempre na carteira. Há uma para cada Tipo de ativo. Define o peso de equilíbrio (100% dividido por ela) e é conferida contra os Recomendados; não escolhe nenhum Ticker.

**Rebalanceamento**:
A comparação entre as Posições e os Recomendados para decidir o que comprar e o que vender. O usuário marca um ou mais Tipos de ativo para exibir (só ações, só FIIs, ou os dois, por exemplo). Cada Tipo de ativo é sempre rebalanceado separadamente, com as próprias opções: um não conta no do outro.

**Status**:
A situação de um Ticker no Rebalanceamento: MANTER (Recomendado e com Posição), NOVO (Recomendado e sem Posição) ou VENDER (com Posição e não Recomendado, mesmo em prejuízo).

**Alvo**:
O valor (quantidade vezes preço atual) que cada Ticker Recomendado deve ter para pesar o equilíbrio dado pela Meta: com Meta 20, 5% do total (o que os Recomendados valem mais o Dinheiro disponível). Com menos Recomendados que a Meta, a parte dos que faltam fica reservada; com mais, o total é dividido pelo número de Recomendados. Os que não são Recomendados não contam.

**Excesso**:
Quanto uma Posição Recomendada vale (quantidade vezes preço atual) acima do Alvo, em geral porque o Ticker valorizou mais que os outros. O usuário escolhe se vende ou mantém; mantendo, o Alvo sobe para o valor da maior Posição Recomendada, e os demais é que recebem mais dinheiro até todos pesarem o mesmo.
_Avoid_: Lucro, valorização (que é a Variação)

**Novo aporte**:
O dinheiro novo que o usuário informa que vai investir no Rebalanceamento.
_Avoid_: Valor, valor digitado

**Dinheiro disponível**:
O Novo aporte somado ao das vendas: as dos Tickers com Status VENDER, sempre, e as do Excesso, se o usuário escolher vendê-lo. As compras completam cada Recomendado até o Alvo mesmo que passem dele.

**Ordem**:
O que o Rebalanceamento manda fazer com um Ticker: COMPRAR, VENDER TUDO (a Posição fica zerada) ou VENDER PARCIAL (há venda, mas parte da Posição continua na carteira). Um Ticker com Status MANTER pode ter ordem de VENDER PARCIAL, quando se vende o Excesso. Na tela, a coluna se chama "Ação".
_Avoid_: Ação (neste sentido; "ação" é o ativo)

**Variação**:
Quanto o preço atual está acima (ganho) ou abaixo (perda) do preço médio da Posição.

**Nota de corretagem**:
O documento que uma Corretora emite por um dia de operações do usuário. Tem data, Corretora, um número opcional (que pode se repetir: o programa só avisa) e é composta de Itens e Custos.
_Avoid_: Nota, recibo, extrato

**Item da nota**:
A Compra ou a Venda de um Ticker numa Nota de corretagem, com quantidade e valor unitário. É o que foi feito, diferente da Ordem, que é o que o Rebalanceamento manda fazer.
_Avoid_: Operação, ordem (neste sentido), lançamento

**Custo**:
Uma tarifa ou imposto cobrado numa Nota de corretagem, como Corretagem ou ISS. Tem natureza Débito (a Corretora cobra) ou Crédito (a Corretora devolve). O usuário mantém a lista de Custos e pode ocultá-los. Cada Nota recebe, ao ser criada, todos os Custos visíveis, com valor zero.
_Avoid_: Taxa, despesa, tarifa

**Rateio**:
A divisão do valor de um Custo entre os Itens da Nota, proporcional ao valor financeiro de cada um (compras e vendas juntas). O usuário pode fixar o valor de um Item à mão; o que sobra é dividido entre os demais, e a soma nunca passa do valor do Custo. Um Custo pode ficar sem Rateio.
_Avoid_: Distribuição (que é do Rebalanceamento), proporção

**Aplicado**:
Um Item da nota cujo efeito já foi lançado na Posição: a Compra soma quantidade e entra no preço médio, junto com a parte do Custo rateada a ela; a Venda só diminui a quantidade. Todo Item nasce não Aplicado, porque a Posição é mantida à mão e pode já conter a operação; o usuário confirma ao salvar a Nota. O programa lembra o que cada Item causou, e por isso alterar ou excluir um Item Aplicado desfaz exatamente esse efeito. Uma Posição que chega a zero deixa de existir.
_Avoid_: Lançado, processado, baixado
