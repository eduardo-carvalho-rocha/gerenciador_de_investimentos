# Cada item da nota guarda o efeito que causou na posição

Uma Nota de corretagem pode atualizar "Minha posição", e o usuário pode alterar ou excluir a nota depois. Por isso cada Item aplicado guarda o que lançou na Posição (a quantidade e o valor de custo movimentados), e desfazer o Item é subtrair exatamente esses números. A alternativa de refazer a Posição do zero a partir de todas as notas não serve: a Posição é mantida à mão e já contém operações que nunca virarão nota. A de recalcular o efeito a partir do estado atual do Item também não, porque o Item pode ter sido editado depois de aplicado, e o preço médio de uma Venda depende do preço médio daquele momento.

## Consequências

- Nenhuma nota é aplicada sozinha: todo Item nasce não aplicado, e o usuário confirma ao salvar. Notas antigas, de operações já lançadas à mão na Posição, simplesmente ficam sem aplicar.
- Desfazer uma Compra ou uma Venda é exato mesmo que a Posição tenha sido mexida à mão depois, porque só a parte da nota é subtraída. Se subtrair deixaria a quantidade negativa, o programa recusa e avisa.
- O Item ganha colunas que só existem para isso. Se um dia a Posição passar a ser derivada das notas, elas deixam de ser necessárias.
- Editar um Item aplicado é desfazer o efeito guardado e aplicar o novo, nunca somar a diferença.
