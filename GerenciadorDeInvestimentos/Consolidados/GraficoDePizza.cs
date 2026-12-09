using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace GerenciadorDeInvestimentos.Consolidados;

/// <summary>
/// Uma fatia da pizza.
/// </summary>
/// <param name="Nome">Texto da legenda.</param>
/// <param name="Percentual">Tamanho da fatia, de 0 a 100.</param>
/// <param name="Cor">Cor da fatia.</param>
public sealed record FatiaDePizza(string Nome, decimal Percentual, Color Cor);

/// <summary>
/// Gráfico de pizza com a legenda à direita. Fatias de 0% não aparecem.
/// </summary>
public sealed class GraficoDePizza : Control
{
    /// <summary>As fatias desenhadas.</summary>
    private IReadOnlyList<FatiaDePizza> _fatias = [];

    /// <summary>
    /// Cria o gráfico, sem fatias.
    /// </summary>
    public GraficoDePizza()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    /// <summary>
    /// As fatias a desenhar. Atribuir redesenha o gráfico.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<FatiaDePizza> Fatias
    {
        get => _fatias;
        set
        {
            _fatias = value.Where(f => f.Percentual > 0).ToList();
            Invalidate();
        }
    }

    /// <summary>
    /// Desenha a pizza e a legenda, ou um aviso quando não há valores.
    /// </summary>
    /// <param name="e">Dados do desenho.</param>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (_fatias.Count == 0)
        {
            TextRenderer.DrawText(e.Graphics, "Sem valores para exibir.", Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        var cultura = CultureInfo.GetCultureInfo("pt-BR");
        var legendas = _fatias.Select(f => $"{f.Nome}  {f.Percentual.ToString("N2", cultura)}%").ToList();

        const int margem = 12;
        var marca = Font.Height - 2;
        var larguraDaLegenda = legendas.Max(l => TextRenderer.MeasureText(l, Font).Width) + marca + margem;
        var diametro = Math.Min(Width - larguraDaLegenda - 3 * margem, Height - 2 * margem);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        if (diametro > 0)
            DesenharPizza(e.Graphics, new Rectangle(margem, (Height - diametro) / 2, diametro, diametro));

        var x = Math.Max(margem, diametro + 2 * margem);
        var passo = Font.Height + 8;
        var y = Math.Max(margem, (Height - passo * _fatias.Count) / 2);

        for (var i = 0; i < _fatias.Count; i++, y += passo)
        {
            using var pincel = new SolidBrush(_fatias[i].Cor);
            e.Graphics.FillRectangle(pincel, x, y + 1, marca, marca);
            TextRenderer.DrawText(e.Graphics, legendas[i], Font, new Point(x + marca + 6, y), ForeColor);
        }
    }

    /// <summary>
    /// Desenha as fatias no sentido horário, começando no alto.
    /// </summary>
    /// <param name="grafico">Onde desenhar.</param>
    /// <param name="area">Quadrado que contém a pizza.</param>
    private void DesenharPizza(Graphics grafico, Rectangle area)
    {
        var total = (float)_fatias.Sum(f => f.Percentual);
        var inicio = -90f;
        using var contorno = new Pen(Color.White, 1.5f);

        foreach (var fatia in _fatias)
        {
            var angulo = (float)fatia.Percentual / total * 360f;
            using var pincel = new SolidBrush(fatia.Cor);

            grafico.FillPie(pincel, area, inicio, angulo);

            // Uma fatia única não tem divisória.
            if (_fatias.Count > 1)
                grafico.DrawPie(contorno, area, inicio, angulo);

            inicio += angulo;
        }
    }
}
