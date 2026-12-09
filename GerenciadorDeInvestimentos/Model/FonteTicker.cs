namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// Valores de <see cref="Ticker_Model.Fonte"/> já em uso. Cada fonte de importação define o seu código em
/// <see cref="Origem.IFonteDeTickers.Codigo"/>.
/// </summary>
public static class FonteTicker
{
    /// <summary>
    /// Ticker importado do site Investidor10.
    /// </summary>
    public const string Investidor10 = "INVESTIDOR10";

    /// <summary>
    /// Ticker cadastrado ou alterado manualmente pelo usuário (botão "Adicionar manualmente").
    /// </summary>
    public const string Manual = "MANUAL";
}
