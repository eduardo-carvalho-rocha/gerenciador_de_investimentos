using ClosedXML.Excel;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Exportacao;

/// <summary>
/// Gera o Excel de uma nota de corretagem: "Resumo" (dados da nota e valor de cada Custo), "Operações" (os Itens) e
/// "Rateio" (a parte de cada Item em cada Custo dividido). É uma classe pura (sem formulários), fácil de testar:
/// lê a planilha de volta com o próprio ClosedXML.
/// </summary>
public static class ExportadorNotaCorretagem
{
    /// <summary>Nome da primeira planilha.</summary>
    public const string PlanilhaResumo = "Resumo";

    /// <summary>Nome da segunda planilha.</summary>
    public const string PlanilhaOperacoes = "Operações";

    /// <summary>Nome da terceira planilha.</summary>
    public const string PlanilhaRateio = "Rateio";

    private const string Moeda = "\"R$\" #,##0.00;-\"R$\" #,##0.00";

    private static readonly XLColor Azul = XLColor.FromArgb(0, 70, 190);
    private static readonly XLColor Vermelho = XLColor.FromArgb(190, 0, 0);

    /// <summary>
    /// Grava o arquivo (um existente é substituído).
    /// </summary>
    /// <param name="caminho">Arquivo a criar.</param>
    /// <param name="nota">A nota, com a corretora, os Itens (e o Ticker deles com o tipo) e os Custos (com os Rateios) carregados.</param>
    public static void Salvar(string caminho, NotaCorretagem_Model nota)
    {
        using var pasta = new XLWorkbook();
        EscreverResumo(pasta.Worksheets.Add(PlanilhaResumo), nota);
        EscreverOperacoes(pasta.Worksheets.Add(PlanilhaOperacoes), nota);
        EscreverRateio(pasta.Worksheets.Add(PlanilhaRateio), nota);
        pasta.SaveAs(caminho);
    }

    /// <summary>
    /// Escreve os dados da nota, os totais e os Custos.
    /// </summary>
    /// <param name="planilha">Planilha de destino.</param>
    /// <param name="nota">A nota.</param>
    private static void EscreverResumo(IXLWorksheet planilha, NotaCorretagem_Model nota)
    {
        var comprado = nota.Itens.Where(i => i.TipoOperacao == TipoOperacaoItem.Compra).Sum(i => i.Total);
        var vendido = nota.Itens.Where(i => i.TipoOperacao == TipoOperacaoItem.Venda).Sum(i => i.Total);
        var custos = nota.Custos.Sum(c => c.CustoComum?.TipoOperacao == TipoOperacaoCusto.Credito ? -c.Valor : c.Valor);

        var dados = new (string Rotulo, object? Valor)[]
        {
            ("Corretora", nota.Corretora?.Nome ?? string.Empty),
            ("Data da operação", nota.Data),
            ("Número da nota", nota.NumeroCorretagem),
            ("Criada em", nota.DataCriacao),
            ("Atualizada em", nota.DataModificacao),
            ("Total comprado", comprado),
            ("Total vendido", vendido),
            ("Custos (cobrados − devolvidos)", custos)
        };

        for (var i = 0; i < dados.Length; i++)
        {
            planilha.Cell(i + 1, 1).Value = dados[i].Rotulo;
            var celula = planilha.Cell(i + 1, 2);
            if (dados[i].Valor is { } valor)
                celula.Value = XLCellValue.FromObject(valor);

            celula.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            if (dados[i].Valor is decimal)
                celula.Style.NumberFormat.Format = Moeda;
            else if (dados[i].Valor is DateTime momento)
                celula.Style.DateFormat.Format = momento.TimeOfDay == TimeSpan.Zero ? "dd/mm/yyyy" : "dd/mm/yyyy hh:mm";
        }

        planilha.Range(1, 1, dados.Length, 1).Style.Font.Bold = true;
        planilha.Cell(6, 2).Style.Font.FontColor = Azul;
        planilha.Cell(7, 2).Style.Font.FontColor = Vermelho;

        var linha = dados.Length + 2;
        string[] titulos = ["Custo", "Natureza", "Valor (R$)", "Dividido entre os itens"];
        for (var c = 0; c < titulos.Length; c++)
            planilha.Cell(linha, c + 1).Value = titulos[c];
        planilha.Range(linha, 1, linha, titulos.Length).Style.Font.Bold = true;

        foreach (var custo in nota.Custos.OrderBy(c => c.CustoNome, StringComparer.CurrentCultureIgnoreCase))
        {
            linha++;
            planilha.Cell(linha, 1).Value = custo.CustoNome;
            planilha.Cell(linha, 2).Value = custo.NaturezaTexto;
            planilha.Cell(linha, 3).Value = custo.Valor;
            planilha.Cell(linha, 3).Style.NumberFormat.Format = Moeda;
            planilha.Cell(linha, 4).Value = custo.RateioProporcional ? "Sim" : "Não";
        }

        planilha.Columns().AdjustToContents();
    }

    /// <summary>
    /// Escreve um Item por linha: compras em azul e vendas em vermelho.
    /// </summary>
    /// <param name="planilha">Planilha de destino.</param>
    /// <param name="nota">A nota.</param>
    private static void EscreverOperacoes(IXLWorksheet planilha, NotaCorretagem_Model nota)
    {
        string[] titulos = ["Ticker", "Tipo", "Operação", "Valor unitário", "Quantidade", "Total"];
        for (var c = 0; c < titulos.Length; c++)
            planilha.Cell(1, c + 1).Value = titulos[c];
        planilha.Row(1).Style.Font.Bold = true;
        planilha.SheetView.FreezeRows(1);

        var linha = 1;
        foreach (var item in nota.Itens)
        {
            linha++;
            var venda = item.TipoOperacao == TipoOperacaoItem.Venda;
            planilha.Cell(linha, 1).Value = item.TickerCodigo;
            planilha.Cell(linha, 2).Value = item.TipoAtivoNome;
            planilha.Cell(linha, 3).Value = venda ? "Venda" : "Compra";
            planilha.Cell(linha, 4).Value = item.ValorUnitario;
            planilha.Cell(linha, 5).Value = item.Quantidade;
            planilha.Cell(linha, 6).Value = item.Total;
            planilha.Cell(linha, 4).Style.NumberFormat.Format = Moeda;
            planilha.Cell(linha, 5).Style.NumberFormat.Format = "#,##0";
            planilha.Cell(linha, 6).Style.NumberFormat.Format = Moeda;
            planilha.Range(linha, 1, linha, titulos.Length).Style.Font.FontColor = venda ? Vermelho : Azul;
        }

        planilha.Columns().AdjustToContents();
    }

    /// <summary>
    /// Escreve a parte de cada Item em cada Custo que é dividido entre os Itens.
    /// </summary>
    /// <param name="planilha">Planilha de destino.</param>
    /// <param name="nota">A nota.</param>
    private static void EscreverRateio(IXLWorksheet planilha, NotaCorretagem_Model nota)
    {
        string[] titulos = ["Custo", "Natureza", "Ticker", "Tipo", "Operação", "Valor de referência", "% do custo", "Valor rateado", "Cálculo"];
        for (var c = 0; c < titulos.Length; c++)
            planilha.Cell(1, c + 1).Value = titulos[c];
        planilha.Row(1).Style.Font.Bold = true;
        planilha.SheetView.FreezeRows(1);

        var linha = 1;
        foreach (var custo in nota.Custos.Where(c => c.RateioProporcional)
                     .OrderBy(c => c.CustoNome, StringComparer.CurrentCultureIgnoreCase))
        {
            foreach (var item in nota.Itens)
            {
                var parte = custo.Rateios.FirstOrDefault(r => ReferenceEquals(r.Item, item));
                if (parte is null)
                    continue;

                linha++;
                var venda = item.TipoOperacao == TipoOperacaoItem.Venda;
                planilha.Cell(linha, 1).Value = custo.CustoNome;
                planilha.Cell(linha, 2).Value = custo.NaturezaTexto;
                planilha.Cell(linha, 3).Value = item.TickerCodigo;
                planilha.Cell(linha, 4).Value = item.TipoAtivoNome;
                planilha.Cell(linha, 5).Value = venda ? "Venda" : "Compra";
                planilha.Cell(linha, 6).Value = item.Total;
                planilha.Cell(linha, 7).Value = parte.ValorPercentual;
                planilha.Cell(linha, 8).Value = parte.ValorMonetario;
                planilha.Cell(linha, 9).Value = parte.CalculoManual ? "Manual" : "Automático";
                planilha.Cell(linha, 6).Style.NumberFormat.Format = Moeda;
                planilha.Cell(linha, 7).Style.NumberFormat.Format = "#,##0.00\"%\"";
                planilha.Cell(linha, 8).Style.NumberFormat.Format = Moeda;
                planilha.Range(linha, 3, linha, 5).Style.Font.FontColor = venda ? Vermelho : Azul;
            }
        }

        planilha.Columns().AdjustToContents();
    }
}
