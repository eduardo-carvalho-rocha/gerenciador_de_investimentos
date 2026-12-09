using static GerenciadorDeInvestimentos.Rebalanceamento.FormatoDeRebalanceamento;

namespace GerenciadorDeInvestimentos.Rebalanceamento;

/// <summary>
/// Preenche a tabela de rebalanceamento. As colunas (criadas no designer) são localizadas pelo nome.
/// </summary>
internal static class LinhasDeRebalanceamento
{
    public static readonly Color CorGanho = Color.Blue;
    public static readonly Color CorPerda = Color.Red;
    public static readonly Color CorManter = Color.Green;

    public static void Adicionar(DataGridView grid, LinhaRebalanceamento linha)
    {
        var ativo = linha.Ativo;
        var row = grid.Rows[grid.Rows.Add()];

        void Preencher(string coluna, string texto, Color? cor = null)
        {
            var celula = row.Cells[coluna];
            celula.Value = texto;
            if (cor is { } c)
            {
                celula.Style.ForeColor = c;
                celula.Style.SelectionForeColor = c;
                celula.Style.SelectionBackColor = Color.Gainsboro;
            }
        }

        Preencher("Ticker", ativo.Ticker);
        Preencher("Empresa", ativo.Empresa);
        var atual = ativo.EstaAtual(DateTime.Today);
        Preencher("Atualizado", atual ? "SIM" : "NÃO", atual ? CorGanho : CorPerda);
        if (ativo.TemPosicao)
        {
            Preencher("PrecoMedio", Moeda(ativo.PrecoMedio));
            Preencher("QtdAtual", Quantidade(ativo.Qtd));
            Preencher("Investido", Moeda(ativo.PrecoMedio * ativo.Qtd));
        }

        Preencher("ValorAtual", ativo.PrecoAtual > 0 ? Moeda(ativo.PrecoAtual.Value) : "sem cotação");

        if (linha.VariacaoValor is { } variacao)
        {
            Color? cor = variacao > 0 ? CorGanho : variacao < 0 ? CorPerda : null;
            Preencher("VariacaoPercentual", Percentual(linha.VariacaoPercentual), cor);
            Preencher("VariacaoValor", Moeda(variacao), cor);
            Preencher("VariacaoTotal", Moeda(linha.VariacaoTotal ?? 0), cor);
        }

        Preencher("Status", linha.Status.ToString(), linha.Status switch
        {
            StatusRebalanceamento.MANTER => CorManter,
            StatusRebalanceamento.NOVO => CorGanho,
            _ => CorPerda
        });
        Preencher("Ordem", linha.Ordem.Texto(), linha.Ordem.Cor());

        if (linha.Quantidade is { } quantidade)
            Preencher(linha.Ordem == Ordem.COMPRAR ? "QtdCompra" : "QtdVenda", Quantidade(quantidade));
        if (linha.ValorCompra is { } compra)
            Preencher("ValorCompra", Moeda(compra));
        if (linha.ValorVenda is { } venda)
            Preencher("ValorVenda", Moeda(venda));
        Preencher("PercentualAtual", Percentual(linha.PercentualAtual));
        if (linha.QtdApos is { } qtdApos)
            Preencher("QtdApos", Quantidade(qtdApos));
        if (linha.ValorApos is { } valorApos)
            Preencher("ValorApos", Moeda(valorApos));
        Preencher("PercentualApos", Percentual(linha.PercentualApos));

        if (ativo.RecomendadoTickerId is { } tickerId)
            row.Tag = tickerId;
        else
            row.Cells["Excluir"] = new DataGridViewTextBoxCell { Value = string.Empty };
    }
}
