namespace GerenciadorDeInvestimentos.Rebalanceamento;

/// <summary>
/// Cabeçalho em duas linhas: colunas com grupo (<c>Tag</c>) mostram o grupo em cima, atravessando todas
/// as colunas dele, e o próprio título embaixo. As demais ocupam a altura inteira (padrão do grid).
/// </summary>
internal static class CabecalhoAgrupado
{
    /// <summary>Passa a desenhar o cabeçalho agrupado no grid.</summary>
    public static void Aplicar(DataGridView grid)
    {
        grid.CellPainting += Pintar;
        // O título do grupo atravessa várias colunas: precisa ser redesenhado por inteiro.
        grid.Scroll += (_, _) => grid.Invalidate();
        grid.ColumnWidthChanged += (_, _) => grid.Invalidate();
    }

    /// <summary>Coloca as colunas (vizinhas) sob o mesmo título.</summary>
    public static void Agrupar(string grupo, params DataGridViewColumn[] colunas)
    {
        foreach (var coluna in colunas)
            coluna.Tag = grupo;
    }

    private static void Pintar(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        var grid = (DataGridView)sender!;
        if (e.RowIndex != -1 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Tag is not string grupo)
            return;

        var colunas = grid.Columns.Cast<DataGridViewColumn>().Where(c => grupo.Equals(c.Tag)).ToList();
        var esquerda = e.CellBounds.Left - colunas.Where(c => c.Index < e.ColumnIndex).Sum(c => c.Width);
        var metade = e.CellBounds.Height / 2;
        var areaGrupo = new Rectangle(esquerda, e.CellBounds.Top, colunas.Sum(c => c.Width), metade);
        var areaTitulo = new Rectangle(e.CellBounds.Left, e.CellBounds.Top + metade, e.CellBounds.Width, e.CellBounds.Height - metade);

        e.PaintBackground(e.CellBounds, false);

        var g = e.Graphics!;
        var estado = g.Save();
        g.SetClip(e.CellBounds);

        using (var fundo = new SolidBrush(e.CellStyle!.BackColor))
        {
            // Em cima não há divisória entre as colunas do grupo; embaixo cada coluna tem a sua.
            g.FillRectangle(fundo, e.CellBounds.Left, e.CellBounds.Top + 1, e.CellBounds.Width, metade - 1);
            g.FillRectangle(fundo, e.CellBounds.Left, areaTitulo.Top, e.CellBounds.Width - 1, areaTitulo.Height - 1);
        }

        using (var linha = new Pen(grid.GridColor))
        {
            g.DrawLine(linha, e.CellBounds.Left, areaTitulo.Top, e.CellBounds.Right, areaTitulo.Top);
            g.DrawLine(linha, e.CellBounds.Right - 1, areaTitulo.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
            g.DrawLine(linha, areaGrupo.Right - 1, areaGrupo.Top, areaGrupo.Right - 1, areaGrupo.Bottom);
            g.DrawLine(linha, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
        }

        const TextFormatFlags centro = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            | TextFormatFlags.PreserveGraphicsClipping;
        TextRenderer.DrawText(g, grupo, e.CellStyle.Font, areaGrupo, e.CellStyle.ForeColor, centro);
        TextRenderer.DrawText(g, grid.Columns[e.ColumnIndex].HeaderText, e.CellStyle.Font, areaTitulo, e.CellStyle.ForeColor, centro);

        g.Restore(estado);
        e.Handled = true;
    }
}
