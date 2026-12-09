using System.Globalization;

namespace GerenciadorDeInvestimentos.Rebalanceamento;

/// <summary>Como os números aparecem na aba de rebalanceamento.</summary>
internal static class FormatoDeRebalanceamento
{
    private static readonly CultureInfo Cultura = new("pt-BR");

    public static string Moeda(decimal valor) => valor.ToString("C2", Cultura);

    public static string Quantidade(decimal valor) => valor.ToString("#,0.##", Cultura);

    /// <summary>
    /// Uso: peso de equilíbrio dentro de uma frase. Parâmetros: valor. Retorno: o percentual sem zeros à direita.
    /// </summary>
    /// <param name="valor">Percentual (5 = 5%).</param>
    /// <returns>Por exemplo, "5%" ou "33,33%".</returns>
    public static string PercentualCurto(decimal valor) => valor.ToString("0.##", Cultura) + "%";

    public static string Percentual(decimal? valor) =>
        valor is { } v ? v.ToString("N2", Cultura) + "%" : string.Empty;
}
