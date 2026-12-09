using static GerenciadorDeInvestimentos.Rebalanceamento.FormatoDeRebalanceamento;

namespace GerenciadorDeInvestimentos.Rebalanceamento;

/// <summary>
/// O que cada opção dos combos do rebalanceamento faz, em palavras para o usuário.
/// Precisa acompanhar as regras de <see cref="CalculoDeRebalanceamento"/>.
/// </summary>
internal static class ExplicacaoDasOpcoes
{
    /// <summary>
    /// Uso: texto abaixo do combo de arredondamento. Parâmetros: indice. Retorno: a explicação.
    /// </summary>
    /// <param name="indice">Item selecionado, na ordem de <see cref="Rebalanceamento.Arredondamento"/>.</param>
    /// <returns>A explicação; vazio se não há item selecionado.</returns>
    public static string Arredondamento(int indice) => (Arredondamento)indice switch
    {
        Rebalanceamento.Arredondamento.ParaCima =>
            "Quando houver fracionamento de um Ticker, arredondar para o inteiro maior (1,01 -> 2).",
        Rebalanceamento.Arredondamento.ParaBaixo =>
            "Quando houver fracionamento de um Ticker, arredondar para o inteiro menor (1,99 -> 1).",
        _ => string.Empty
    };

    /// <summary>
    /// Uso: texto abaixo do combo de excedente, com o efeito de manter ou vender.
    /// Parâmetros: indice e resultado. Retorno: a explicação.
    /// </summary>
    /// <param name="indice">Item selecionado, na ordem de <see cref="Rebalanceamento.Excedente"/>.</param>
    /// <param name="resultado">Cálculo de um só tipo de ativo.</param>
    /// <returns>A explicação; vazio se não há item selecionado.</returns>
    public static string Excedente(int indice, ResultadoRebalanceamento resultado)
    {
        if (!System.Enum.IsDefined((Excedente)indice))
            return string.Empty;

        var percentual = PercentualCurto(resultado.PercentualDeEquilibrio);
        var quantos = resultado.TickersComExcedente;
        if (quantos == 0)
            return $"{TickersAcima(quantos, percentual)}.";

        var vender = (Excedente)indice == Rebalanceamento.Excedente.Vender;
        var acao = (vender ? "vendê-lo" : "mantê-lo") + (quantos > 1 ? "s" : string.Empty);
        return $"{TickersAcima(quantos, percentual)}, {acao} faz você precisar investir " +
            $"{Moeda(resultado.ValorAMaisParaManter)} a {(vender ? "menos" : "mais")} para manter a carteira " +
            $"equilibrada em {percentual}.";
    }

    /// <summary>
    /// Uso: início comum das frases sobre excedente. Parâmetros: quantos e percentual. Retorno: a oração.
    /// </summary>
    /// <param name="quantos">Quantos tickers têm excedente.</param>
    /// <param name="percentual">Peso de equilíbrio já formatado, como "5%".</param>
    /// <returns>Por exemplo, "2 Tickers estão acima de 5% da carteira".</returns>
    public static string TickersAcima(int quantos, string percentual) => quantos switch
    {
        0 => $"Nenhum Ticker está acima de {percentual} da carteira",
        1 => $"1 Ticker está acima de {percentual} da carteira",
        _ => $"{quantos} Tickers estão acima de {percentual} da carteira"
    };
}
