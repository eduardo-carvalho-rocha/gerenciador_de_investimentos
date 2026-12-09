using System.Drawing.Drawing2D;

namespace GerenciadorDeInvestimentos.TabelasDeApoio;

/// <summary>
/// Desenha a paleta de pintor do botão de escolher cor.
/// </summary>
internal static class IconeDePaleta
{
    /// <summary>
    /// Desenha a paleta no centro de uma área.
    /// </summary>
    /// <param name="grafico">Onde desenhar.</param>
    /// <param name="area">Área do botão.</param>
    public static void Desenhar(Graphics grafico, Rectangle area)
    {
        const int largura = 18;
        const int altura = 15;

        var x = area.X + (area.Width - largura) / 2;
        var y = area.Y + (area.Height - altura) / 2;
        var estado = grafico.Save();

        grafico.SmoothingMode = SmoothingMode.AntiAlias;
        grafico.FillEllipse(Brushes.BurlyWood, x, y, largura, altura);
        grafico.DrawEllipse(Pens.SaddleBrown, x, y, largura, altura);

        // As tintas e o furo do polegar.
        grafico.FillEllipse(Brushes.Red, x + 3, y + 3, 4, 4);
        grafico.FillEllipse(Brushes.Green, x + 8, y + 2, 4, 4);
        grafico.FillEllipse(Brushes.Blue, x + 12, y + 5, 4, 4);
        grafico.FillEllipse(Brushes.White, x + 5, y + 9, 4, 4);

        grafico.Restore(estado);
    }
}
