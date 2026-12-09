# Cada fonte substitui só o que fornece

Tickers podem ser importados de várias fontes, e nem todas têm os mesmos dados (uma planilha pode trazer só o preço). Por isso cada fonte declara os campos que fornece: só eles substituem o que está gravado, inclusive quando vêm em branco, e os demais são mantidos. A alternativa de substituir o registro inteiro apagaria indicadores; a de tratar qualquer branco como "manter" deixaria para sempre um valor que a própria fonte deixou de informar.

## Consequências

- `Fonte` diz só quem gravou por último: um ticker pode mostrar uma fonte e conservar dados de outra. Registrar a fonte de cada campo não compensa o custo.
- `AtualizadoEm` só muda na importação quando a fonte traz o preço, porque é por essa data que o rebalanceamento considera o preço atual. O cadastro manual continua marcando a data sempre.
- Uma importação ainda sobrescreve, nos campos que fornece, o que foi digitado à mão.
