using System.Globalization;

namespace GerenciadorDeInvestimentos.Cadastro;

/// <summary>
/// Cores dos tipos de ativo: escolhe a de um tipo novo e converte entre o texto gravado e <see cref="Color"/>.
/// </summary>
public static class PaletaDeCores
{
    /// <summary>
    /// Distância a partir da qual uma cor da paleta é considerada bem diferente das usadas.
    /// </summary>
    private const double DistanciaSuficiente = 120;

    /// <summary>
    /// Cores preferidas, bem separadas entre si, na ordem em que são oferecidas.
    /// </summary>
    private static readonly string[] Preferidas =
    [
        "#1F77B4", "#FF7F0E", "#2CA02C", "#D62728", "#9467BD", "#8C564B",
        "#E377C2", "#7F7F7F", "#BCBD22", "#17BECF", "#FFD700", "#000080"
    ];

    /// <summary>
    /// Escolhe a cor de um tipo novo: a mais distante das já usadas, preferindo as da paleta e, quando elas
    /// ficam parecidas demais com as usadas, procurando também numa grade com outras cores.
    /// </summary>
    /// <param name="usadas">Cores "#RRGGBB" dos tipos existentes; textos inválidos são ignorados.</param>
    /// <returns>A cor escolhida, no formato "#RRGGBB".</returns>
    public static string Escolher(IEnumerable<string> usadas)
    {
        var cores = usadas.Select(Ler).OfType<Color>().ToList();

        if (cores.Count == 0)
            return Preferidas[0];

        // Distância de uma candidata até a cor usada mais parecida com ela.
        double Folga(Color candidata) => cores.Min(c => Distancia(candidata, c));

        var preferida = Preferidas.Select(ParaCor).MaxBy(Folga);

        return ParaTexto(Folga(preferida) >= DistanciaSuficiente
            ? preferida
            : Preferidas.Select(ParaCor).Concat(GradeDeCores()).MaxBy(Folga));
    }

    /// <summary>
    /// Converte o texto gravado em cor, para desenhar.
    /// </summary>
    /// <param name="texto">Cor no formato "#RRGGBB".</param>
    /// <returns>A cor, ou cinza se o texto for inválido.</returns>
    public static Color ParaCor(string? texto) => Ler(texto) ?? Color.Gray;

    /// <summary>
    /// Converte uma cor no texto gravado.
    /// </summary>
    /// <param name="cor">Cor; a transparência é ignorada.</param>
    /// <returns>O texto "#RRGGBB".</returns>
    public static string ParaTexto(Color cor) => $"#{cor.R:X2}{cor.G:X2}{cor.B:X2}";

    /// <summary>
    /// Lê um texto "#RRGGBB".
    /// </summary>
    /// <param name="texto">Texto a ler.</param>
    /// <returns>A cor, ou <c>null</c> se o texto não estiver no formato.</returns>
    private static Color? Ler(string? texto) =>
        texto is { Length: 7 } && texto[0] == '#'
        && int.TryParse(texto.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var rgb)
            ? Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255)
            : null;

    /// <summary>
    /// Distância entre duas cores, com pesos que aproximam o que o olho percebe ("redmean").
    /// </summary>
    /// <param name="a">Primeira cor.</param>
    /// <param name="b">Segunda cor.</param>
    /// <returns>Zero para cores iguais; cerca de 765 entre preto e branco.</returns>
    private static double Distancia(Color a, Color b)
    {
        var vermelhoMedio = (a.R + b.R) / 2.0;
        double r = a.R - b.R, g = a.G - b.G, azul = a.B - b.B;

        return Math.Sqrt((2 + vermelhoMedio / 256) * r * r + 4 * g * g
            + (2 + (255 - vermelhoMedio) / 256) * azul * azul);
    }

    /// <summary>
    /// Cores de uma grade de 4 níveis por canal, sem as claras demais para aparecer num fundo branco.
    /// </summary>
    /// <returns>As cores candidatas.</returns>
    private static IEnumerable<Color> GradeDeCores()
    {
        int[] niveis = [0, 85, 170, 255];

        return from r in niveis
               from g in niveis
               from b in niveis
               where r + g + b <= 600
               select Color.FromArgb(r, g, b);
    }
}
