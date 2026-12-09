namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// As fontes de importação disponíveis. É o único lugar a alterar, além da própria classe, para incluir uma fonte.
/// </summary>
public static class CatalogoDeFontes
{
    /// <summary>
    /// Todas as fontes, na ordem em que aparecem na lista da tela. A primeira é a padrão.
    /// </summary>
    public static IReadOnlyList<IFonteDeTickers> Todas { get; } = [new FonteInvestidor10()];

    /// <summary>
    /// Fonte selecionada quando o usuário ainda não escolheu nenhuma.
    /// </summary>
    public static IFonteDeTickers Padrao => Todas[0];

    /// <summary>
    /// Uso: encontra uma fonte pelo código salvo na configuração.
    /// Parâmetros: codigo (<see cref="IFonteDeTickers.Codigo"/>).
    /// Retorno: a fonte, ou <c>null</c>.
    /// </summary>
    /// <param name="codigo">Código da fonte; pode ser <c>null</c>.</param>
    /// <returns>A fonte com esse código, ou <c>null</c> se não houver.</returns>
    public static IFonteDeTickers? Obter(string? codigo) => Todas.FirstOrDefault(f => f.Codigo == codigo);
}
