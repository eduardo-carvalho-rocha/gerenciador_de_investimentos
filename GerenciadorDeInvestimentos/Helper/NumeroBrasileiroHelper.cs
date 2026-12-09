using System.Globalization;
using System.Text.RegularExpressions;

namespace GerenciadorDeInvestimentos.Helper;

/// <summary>
/// Converte textos numéricos no formato brasileiro exibidos pelo site Investidor10
/// (ex.: "4,44", "7,87%", "R$ 29,39 M", "R$ 3,17 Bilhões") para <see cref="decimal"/>.
/// </summary>
public static class NumeroBrasileiroHelper
{
    /// <summary>
    /// Cultura pt-BR: vírgula como separador decimal e ponto como separador de milhar.
    /// </summary>
    private static readonly CultureInfo CulturaBr = new("pt-BR");

    /// <summary>
    /// Reconhece: sinal opcional, "R$" opcional, número (milhar com ponto e decimal com vírgula)
    /// e, ao final, um sufixo opcional (%, K, Mil, M, Milhões, B, Bilhões...).
    /// </summary>
    private static readonly Regex PadraoNumero = new(
        @"^(?<sinal1>-)?\s*(?:R\$)?\s*(?<sinal2>-)?\s*(?<numero>\d[\d.]*(?:,\d+)?)\s*(?<sufixo>%|[A-Za-zÀ-ÿ]+)?$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>
    /// Converte o texto para <see cref="decimal"/>.
    /// <list type="bullet">
    /// <item>Valores vazios ou sem informação ("-", "--", "N/A", "NA") retornam <c>null</c>.</item>
    /// <item>O símbolo "%" é removido e o número é mantido como está ("7,87%" vira 7,87).</item>
    /// <item>Os sufixos multiplicam o valor: K/Mil = 1.000; M/Mi/Milhão/Milhões = 1.000.000; B/Bi/Bilhão/Bilhões = 1.000.000.000.</item>
    /// <item>Texto fora do formato esperado ou com sufixo desconhecido retorna <c>null</c>.</item>
    /// </list>
    /// </summary>
    /// <param name="texto">Texto lido da página (pode ser nulo).</param>
    /// <returns>O valor convertido ou <c>null</c> quando não for possível converter.</returns>
    public static decimal? ParaDecimal(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        // Normaliza espaços especiais (ex.: espaço não separável) e remove espaços nas pontas.
        var limpo = texto.Replace(' ', ' ').Trim();

        if (EhSemInformacao(limpo))
            return null;

        var correspondencia = PadraoNumero.Match(limpo);
        if (!correspondencia.Success)
            return null;

        if (!decimal.TryParse(correspondencia.Groups["numero"].Value, NumberStyles.Number, CulturaBr, out var valor))
            return null;

        var multiplicador = ObterMultiplicador(correspondencia.Groups["sufixo"].Value);
        if (multiplicador is null)
            return null;

        valor *= multiplicador.Value;

        // O sinal pode vir antes ou depois do "R$" (ex.: "-0,53" ou "R$ -0,53").
        return correspondencia.Groups["sinal1"].Success || correspondencia.Groups["sinal2"].Success
            ? -valor
            : valor;
    }

    /// <summary>
    /// Converte o texto para <see cref="decimal"/> ou, quando não houver informação, devolve zero.
    /// Usado na exibição, onde <c>null</c> deve aparecer como 0.
    /// </summary>
    /// <param name="texto">Texto lido da página (pode ser nulo).</param>
    public static decimal ParaDecimalOuZero(string? texto) => ParaDecimal(texto) ?? 0m;

    /// <summary>
    /// Indica se o texto representa "sem informação" (ex.: "-", "--", "N/A", "NA").
    /// </summary>
    private static bool EhSemInformacao(string texto)
    {
        return texto is "-" or "--" or "—"
            || texto.Equals("N/A", StringComparison.OrdinalIgnoreCase)
            || texto.Equals("NA", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Devolve o fator multiplicador do sufixo (1 quando não há sufixo ou é "%").
    /// Retorna <c>null</c> se o sufixo não for reconhecido.
    /// </summary>
    /// <param name="sufixo">Sufixo capturado após o número (pode ser vazio).</param>
    private static decimal? ObterMultiplicador(string sufixo)
    {
        return sufixo.ToUpperInvariant() switch
        {
            "" or "%" => 1m,
            "K" or "MIL" => 1_000m,
            "M" or "MI" or "MILHAO" or "MILHÃO" or "MILHOES" or "MILHÕES" => 1_000_000m,
            "B" or "BI" or "BILHAO" or "BILHÃO" or "BILHOES" or "BILHÕES" => 1_000_000_000m,
            _ => null
        };
    }
}
