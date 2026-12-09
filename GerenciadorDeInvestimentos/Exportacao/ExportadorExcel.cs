using ClosedXML.Excel;

namespace GerenciadorDeInvestimentos.Exportacao;

/// <summary>
/// Uma coluna da planilha exportada.
/// </summary>
/// <param name="Titulo">Texto do cabeçalho da coluna.</param>
/// <param name="FormatoNumero">Formato numérico do Excel (ex.: <c>#,##0.00</c>); <c>null</c> para o formato geral.</param>
public sealed record ColunaExcel(string Titulo, string? FormatoNumero);

/// <summary>
/// Gera arquivos do Excel (.xlsx) a partir de colunas e linhas já preparadas. É uma classe pura (sem formulários),
/// fácil de testar: lê as planilhas de volta com o próprio ClosedXML.
/// </summary>
public static class ExportadorExcel
{
    /// <summary>
    /// Formato de moeda do Excel para reais com duas casas; valores negativos aparecem como "-R$ 2,00".
    /// </summary>
    private const string FormatoMoeda2 = "\"R$\" #,##0.00;-\"R$\" #,##0.00";

    /// <summary>
    /// Formato de moeda do Excel para reais com cinco casas (preço médio).
    /// </summary>
    private const string FormatoMoeda5 = "\"R$\" #,##0.00000;-\"R$\" #,##0.00000";

    /// <summary>
    /// Formato de moeda do Excel para reais sem casas decimais.
    /// </summary>
    private const string FormatoMoeda0 = "\"R$\" #,##0;-\"R$\" #,##0";

    /// <summary>
    /// Converte o formato de exibição do grid (formato do .NET, como "C2" ou "N0") para um formato numérico do Excel.
    /// Formatos personalizados (como <c>#,##0.00"%"</c>) já são compatíveis e são mantidos.
    /// </summary>
    /// <param name="formatoDotNet">Formato do grid; vazio ou <c>null</c> significa sem formato.</param>
    /// <returns>O formato do Excel, ou <c>null</c> para usar o formato geral.</returns>
    public static string? ConverterFormato(string? formatoDotNet)
    {
        if (string.IsNullOrWhiteSpace(formatoDotNet))
            return null;

        return formatoDotNet.Trim() switch
        {
            "C" or "C2" => FormatoMoeda2,
            "C0" => FormatoMoeda0,
            "C5" => FormatoMoeda5,
            "N" or "N2" => "#,##0.00",
            "N0" => "#,##0",
            "N1" => "#,##0.0",
            "N3" => "#,##0.000",
            // No Excel, "mm" é mês depois de dd e minuto depois de hh; o restante é igual ao do .NET.
            "dd/MM/yyyy HH:mm:ss" => "dd/mm/yyyy hh:mm:ss",
            var personalizado => personalizado
        };
    }

    /// <summary>
    /// Grava um arquivo .xlsx com uma planilha de dados.
    /// Números (<see cref="decimal"/>, <see cref="double"/>, inteiros) vão como números do Excel, com o formato da
    /// coluna; texto vai como texto; <c>null</c> deixa a célula em branco. O cabeçalho fica em negrito e congelado,
    /// e a largura das colunas é ajustada ao conteúdo.
    /// </summary>
    /// <param name="caminho">Caminho do arquivo a criar (um arquivo existente é substituído).</param>
    /// <param name="nomePlanilha">Nome da planilha de dados.</param>
    /// <param name="colunas">Colunas, na ordem em que aparecem.</param>
    /// <param name="linhas">Linhas de dados; cada uma com um valor por coluna.</param>
    public static void Salvar(
        string caminho,
        string nomePlanilha,
        IReadOnlyList<ColunaExcel> colunas,
        IEnumerable<IReadOnlyList<object?>> linhas)
    {
        using var pasta = new XLWorkbook();
        var planilha = pasta.Worksheets.Add(nomePlanilha);

        // Cabeçalho.
        for (var c = 0; c < colunas.Count; c++)
            planilha.Cell(1, c + 1).Value = colunas[c].Titulo;
        planilha.Row(1).Style.Font.Bold = true;
        planilha.SheetView.FreezeRows(1);

        // Dados.
        var linhaAtual = 1;
        foreach (var linha in linhas)
        {
            linhaAtual++;
            for (var c = 0; c < colunas.Count && c < linha.Count; c++)
                EscreverCelula(planilha.Cell(linhaAtual, c + 1), linha[c]);
        }

        // Formato numérico de cada coluna (aplicado às linhas de dados).
        if (linhaAtual > 1)
        {
            for (var c = 0; c < colunas.Count; c++)
            {
                if (colunas[c].FormatoNumero is { } formato)
                    planilha.Range(2, c + 1, linhaAtual, c + 1).Style.NumberFormat.Format = formato;
            }
        }

        planilha.Columns().AdjustToContents();

        pasta.SaveAs(caminho);
    }

    /// <summary>
    /// Escreve um valor em uma célula, mantendo números como números e o resto como texto.
    /// </summary>
    /// <param name="celula">Célula de destino.</param>
    /// <param name="valor">Valor a escrever; <c>null</c> deixa a célula em branco.</param>
    private static void EscreverCelula(IXLCell celula, object? valor)
    {
        switch (valor)
        {
            case null:
                break;
            case decimal d:
                celula.Value = d;
                break;
            case double d:
                celula.Value = d;
                break;
            case float f:
                celula.Value = (double)f;
                break;
            case int i:
                celula.Value = i;
                break;
            case long l:
                celula.Value = l;
                break;
            case short s:
                celula.Value = s;
                break;
            case DateTime dataHora:
                celula.Value = dataHora;
                break;
            default:
                celula.Value = valor.ToString() ?? string.Empty;
                break;
        }
    }
}
