using ClosedXML.Excel;
using GerenciadorDeInvestimentos.Rebalanceamento;

namespace GerenciadorDeInvestimentos.Exportacao;

/// <summary>
/// Gera o .xlsx da aba "Rebalanceamento AÇÃO": uma planilha que repete a tabela da tela (cabeçalhos em duas
/// linhas e cores, com números como números) e uma planilha "Resumo" com as opções e os totais.
/// </summary>
public static class ExportadorRebalanceamento
{
    public const string PlanilhaTabela = "Rebalanceamento";
    public const string PlanilhaResumo = "Resumo";

    private static readonly string Moeda = ExportadorExcel.ConverterFormato("C2")!;
    private const string Percentual = "#,##0.00\"%\"";

    private sealed record Coluna(string? Grupo, string Titulo, Func<LinhaRebalanceamento, Celula> Valor);

    private readonly record struct Celula(object? Valor, string? Formato = null, XLColor? Cor = null);

    private static readonly Coluna[] Colunas =
    [
        new(null, "Ticker", l => new(l.Ativo.Ticker)),
        new(null, "Empresa", l => new(l.Ativo.Empresa)),
        new(null, "Atual", l => l.Ativo.EstaAtual(DateTime.Today)
            ? new("SIM", Cor: XLColor.FromColor(Color.Blue))
            : new("NÃO", Cor: XLColor.FromColor(Color.Red))),
        new("Sua carteira", "Preço Médio", l => l.Ativo.TemPosicao ? new(l.Ativo.PrecoMedio, Moeda) : default),
        new("Sua carteira", "Qtd atual", l => l.Ativo.TemPosicao ? Quantidade(l.Ativo.Qtd) : default),
        new("Sua carteira", "R$", l => l.Ativo.TemPosicao ? new(l.Ativo.PrecoMedio * l.Ativo.Qtd, Moeda) : default),
        new(null, "Valor atual", l => l.Ativo.PrecoAtual > 0 ? new(l.Ativo.PrecoAtual, Moeda) : new("sem cotação")),
        new("Variação", "%", l => Variacao(l, l.VariacaoPercentual, Percentual)),
        new("Variação", "R$", l => Variacao(l, l.VariacaoValor, Moeda)),
        new("Variação", "Total", l => Variacao(l, l.VariacaoTotal, Moeda)),
        new(null, "Status", l => new(l.Status.ToString(), Cor: l.Status switch
        {
            StatusRebalanceamento.MANTER => XLColor.FromColor(Color.Green),
            StatusRebalanceamento.NOVO => XLColor.FromColor(Color.Blue),
            _ => XLColor.FromColor(Color.Red)
        })),
        new(null, "Ação", l => new(l.Ordem.Texto(), Cor: XLColor.FromColor(l.Ordem.Cor()))),
        new("Comprar", "Quantidade", l => l.Ordem == Ordem.COMPRAR ? Quantidade(l.Quantidade) : default),
        new("Comprar", "Valor", l => new(l.ValorCompra, Moeda)),
        new("Vender", "Quantidade", l => l.Ordem != Ordem.COMPRAR ? Quantidade(l.Quantidade) : default),
        new("Vender", "Valor", l => new(l.ValorVenda, Moeda)),
        new(null, "% atual", l => new(l.PercentualAtual, Percentual)),
        new("Após operação", "Qtd", l => Quantidade(l.QtdApos)),
        new("Após operação", "Valor", l => new(l.ValorApos, Moeda)),
        new("Após operação", "%", l => new(l.PercentualApos, Percentual))
    ];

    /// <summary>
    /// Grava o arquivo (um existente é substituído).
    /// </summary>
    /// <param name="caminho">Arquivo a criar.</param>
    /// <param name="linhas">Linhas da tabela, na ordem da tela.</param>
    /// <param name="resumo">Pares rótulo/valor da planilha "Resumo"; valores <see cref="decimal"/> saem em reais.</param>
    public static void Salvar(
        string caminho,
        IReadOnlyList<LinhaRebalanceamento> linhas,
        IReadOnlyList<(string Rotulo, object Valor)> resumo)
    {
        using var pasta = new XLWorkbook();
        EscreverTabela(pasta.Worksheets.Add(PlanilhaTabela), linhas);
        EscreverResumo(pasta.Worksheets.Add(PlanilhaResumo), resumo);
        pasta.SaveAs(caminho);
    }

    private static void EscreverTabela(IXLWorksheet planilha, IReadOnlyList<LinhaRebalanceamento> linhas)
    {
        for (var c = 0; c < Colunas.Length; c++)
        {
            var (grupo, titulo, _) = Colunas[c];
            if (grupo is null)
            {
                planilha.Cell(1, c + 1).Value = titulo;
                planilha.Range(1, c + 1, 2, c + 1).Merge();
                continue;
            }

            planilha.Cell(2, c + 1).Value = titulo;

            // A primeira coluna do grupo escreve o nome dele, mesclado sobre todas as colunas do grupo.
            if (c == 0 || Colunas[c - 1].Grupo != grupo)
            {
                var ultima = Array.FindLastIndex(Colunas, x => x.Grupo == grupo);
                planilha.Cell(1, c + 1).Value = grupo;
                planilha.Range(1, c + 1, 1, ultima + 1).Merge();
            }
        }

        var cabecalho = planilha.Range(1, 1, 2, Colunas.Length).Style;
        cabecalho.Font.Bold = true;
        cabecalho.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        cabecalho.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        cabecalho.Border.InsideBorder = XLBorderStyleValues.Thin;
        cabecalho.Border.OutsideBorder = XLBorderStyleValues.Thin;
        planilha.SheetView.FreezeRows(2);

        for (var i = 0; i < linhas.Count; i++)
        {
            for (var c = 0; c < Colunas.Length; c++)
            {
                var (valor, formato, cor) = Colunas[c].Valor(linhas[i]);
                if (valor is null)
                    continue;

                var celula = planilha.Cell(i + 3, c + 1);
                celula.Value = XLCellValue.FromObject(valor);
                if (formato is not null && valor is decimal)
                    celula.Style.NumberFormat.Format = formato;
                if (cor is not null)
                    celula.Style.Font.FontColor = cor;
            }
        }

        planilha.Columns().AdjustToContents();
    }

    private static void EscreverResumo(IXLWorksheet planilha, IReadOnlyList<(string Rotulo, object Valor)> resumo)
    {
        for (var i = 0; i < resumo.Count; i++)
        {
            planilha.Cell(i + 1, 1).Value = resumo[i].Rotulo;

            var celula = planilha.Cell(i + 1, 2);
            celula.Value = XLCellValue.FromObject(resumo[i].Valor);
            celula.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            if (resumo[i].Valor is decimal)
                celula.Style.NumberFormat.Format = Moeda;
            else if (resumo[i].Valor is DateTime)
                celula.Style.DateFormat.Format = "dd/mm/yyyy hh:mm";
        }

        planilha.Column(1).Style.Font.Bold = true;
        planilha.Columns().AdjustToContents();
    }

    /// <summary>Quantidades inteiras sem casas decimais (um formato com "#" opcional deixaria um ponto solto).</summary>
    private static Celula Quantidade(decimal? valor) =>
        valor is { } v ? new(v, v == decimal.Truncate(v) ? "#,##0" : "#,##0.00") : default;

    private static Celula Variacao(LinhaRebalanceamento linha, decimal? valor, string formato) =>
        new(valor, formato, linha.VariacaoValor switch
        {
            > 0 => XLColor.FromColor(Color.Blue),
            < 0 => XLColor.FromColor(Color.Red),
            _ => null
        });
}
