namespace GerenciadorDeInvestimentos.Exportacao;

/// <summary>
/// Exporta para o Excel o que está em um <see cref="DataGridView"/>: as colunas visíveis, na ordem em que aparecem
/// na tela, e as linhas exibidas no momento (com filtros e ordenação já aplicados).
/// Colunas de botão não são dados e ficam de fora.
/// </summary>
public static class GridParaExcel
{
    /// <summary>
    /// Lê as colunas e as linhas do grid. Valores numéricos permanecem numéricos; o valor ausente de uma coluna
    /// numérica que o grid mostra como zero é exportado como zero; os demais valores (texto, enumerações) são
    /// exportados como o texto exibido no grid. Linhas totalmente em branco (separadores) são descartadas.
    /// </summary>
    /// <param name="grid">Grid de origem.</param>
    /// <param name="colunas">Colunas exportadas, na ordem da tela.</param>
    /// <param name="linhas">Linhas exportadas.</param>
    public static void Extrair(
        DataGridView grid,
        out List<ColunaExcel> colunas,
        out List<IReadOnlyList<object?>> linhas)
    {
        var visiveis = grid.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible && c is not DataGridViewButtonColumn)
            .OrderBy(c => c.DisplayIndex)
            .ToList();

        colunas = visiveis
            .Select(c => new ColunaExcel(
                c.HeaderText,
                ExportadorExcel.ConverterFormato(c.DefaultCellStyle.Format)))
            .ToList();

        linhas = new List<IReadOnlyList<object?>>();
        foreach (DataGridViewRow linhaGrid in grid.Rows)
        {
            if (linhaGrid.IsNewRow)
                continue;

            var valores = new object?[visiveis.Count];
            for (var c = 0; c < visiveis.Count; c++)
                valores[c] = ValorDaCelula(linhaGrid.Cells[visiveis[c].Index]);

            // Separadores em branco não são dados.
            if (valores.All(v => v is null or ""))
                continue;

            linhas.Add(valores);
        }
    }

    /// <summary>
    /// Exporta o grid para um arquivo .xlsx (veja <see cref="ExportadorExcel.Salvar"/>).
    /// </summary>
    /// <param name="grid">Grid de origem.</param>
    /// <param name="caminho">Arquivo a criar.</param>
    /// <param name="nomePlanilha">Nome da planilha de dados.</param>
    public static void Exportar(DataGridView grid, string caminho, string nomePlanilha)
    {
        Extrair(grid, out var colunas, out var linhas);
        ExportadorExcel.Salvar(caminho, nomePlanilha, colunas, linhas);
    }

    /// <summary>
    /// Obtém o valor a exportar de uma célula do grid.
    /// </summary>
    /// <param name="celula">Célula do grid.</param>
    /// <returns>Número, texto ou <c>null</c> (célula em branco).</returns>
    private static object? ValorDaCelula(DataGridViewCell celula)
    {
        var valor = celula.Value;

        // Números e datas continuam do tipo original (o Excel os formata pela coluna).
        if (valor is decimal or double or float or int or long or short or DateTime)
            return valor;

        if (valor is null or DBNull)
        {
            // O grid de tickers mostra o valor ausente como zero formatado (NullValue); as demais colunas, em branco.
            var textoNulo = celula.InheritedStyle.NullValue as string;
            return string.IsNullOrEmpty(textoNulo) ? null : 0m;
        }

        // Texto e enumerações: o que está na tela (a descrição do tipo, por exemplo).
        return celula.FormattedValue?.ToString();
    }
}
