using System.Globalization;
using System.Reflection;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Tickers;

/// <summary>
/// Regras de filtro e ordenação da lista de tickers, sem depender dos controles da tela.
/// </summary>
internal static class FiltroDeTickers
{
    /// <summary>
    /// Texto da opção que reúne os ativos sem tipo ou setor.
    /// </summary>
    private const string TextoSemInformacao = "Sem informação";

    /// <summary>
    /// Cultura brasileira usada na busca e na ordem alfabética das opções.
    /// </summary>
    private static readonly CultureInfo CulturaBr = new("pt-BR");

    /// <summary>
    /// As opções do filtro de tipo: "Tudo" e os tipos informados, na ordem em que vierem.
    /// </summary>
    /// <param name="tipos">Tipos a oferecer (os visíveis).</param>
    /// <returns>A lista de opções, com "Tudo" primeiro.</returns>
    public static List<OpcaoFiltroTipo> OpcoesDeTipo(IEnumerable<Tipo_Ativo_Model> tipos) =>
        new OpcaoFiltroTipo[] { new("Tudo", null) }
            .Concat(tipos.Select(t => new OpcaoFiltroTipo(t.Nome, t.Id)))
            .ToList();

    /// <summary>
    /// Opções do filtro de Tipo/Setor: "Tudo", os valores distintos (em ordem alfabética) dos tickers do tipo
    /// informado e, se existirem ativos sem a informação, "Sem informação".
    /// </summary>
    public static List<OpcaoFiltroTipoSetor> OpcoesDeTipoSetor(IReadOnlyCollection<Ticker_Model> tickers, int? tipo)
    {
        var doTipo = tipo.HasValue ? tickers.Where(t => t.TipoAtivoId == tipo.Value) : tickers;
        var valores = doTipo.Select(t => t.Tipo_Setor.Trim()).ToList();

        var opcoes = new List<OpcaoFiltroTipoSetor> { new("Tudo", null) };
        opcoes.AddRange(valores
            .Where(v => v.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(v => v, StringComparer.Create(CulturaBr, ignoreCase: true))
            .Select(v => new OpcaoFiltroTipoSetor(v, v)));
        if (valores.Any(v => v.Length == 0))
            opcoes.Add(new OpcaoFiltroTipoSetor(TextoSemInformacao, string.Empty));

        return opcoes;
    }

    /// <summary>
    /// Aplica o filtro de tipo, o de Tipo/Setor e o texto digitado.
    /// O texto procura no ticker e no nome da empresa, sem diferenciar maiúsculas, minúsculas e acentos
    /// (ex.: "itau" encontra "Banco Itaú").
    /// </summary>
    /// <returns>Os tickers que atendem ao filtro.</returns>
    public static IEnumerable<Ticker_Model> Filtrar(
        IEnumerable<Ticker_Model> tickers, int? tipo, string? tipoSetor, string texto)
    {
        var resultado = tickers;

        if (tipo.HasValue)
            resultado = resultado.Where(t => t.TipoAtivoId == tipo.Value);

        // Tipo/Setor: texto vazio filtra os ativos sem informação.
        if (tipoSetor is not null)
            resultado = resultado.Where(t => string.Equals(t.Tipo_Setor.Trim(), tipoSetor, StringComparison.OrdinalIgnoreCase));

        if (texto.Length > 0)
        {
            var comparacao = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
            resultado = resultado.Where(t =>
                CulturaBr.CompareInfo.IndexOf(t.Ticker, texto, comparacao) >= 0 ||
                CulturaBr.CompareInfo.IndexOf(t.Empresa, texto, comparacao) >= 0);
        }

        return resultado;
    }

    /// <summary>
    /// Ordena pela propriedade informada de <see cref="Ticker_Model"/> (ou pelo ticker, se ela não existir).
    /// Valores ausentes (<c>null</c>) são tratados como zero, igual ao que é exibido.
    /// </summary>
    public static List<Ticker_Model> Ordenar(IEnumerable<Ticker_Model> tickers, string ordenarPor, bool crescente)
    {
        var propriedade = typeof(Ticker_Model).GetProperty(ordenarPor) ?? typeof(Ticker_Model).GetProperty(nameof(Ticker_Model.Ticker))!;
        var comparador = Comparer<object?>.Create(CompararValores);

        var ordenados = crescente
            ? tickers.OrderBy(t => ObterValorOrdenacao(t, propriedade), comparador)
            : tickers.OrderByDescending(t => ObterValorOrdenacao(t, propriedade), comparador);

        // Em empate, mantém a ordem alfabética por ticker.
        return ordenados.ThenBy(t => t.Ticker, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>
    /// Obtém o valor de uma propriedade do ticker para ordenação (indicador ausente vale zero).
    /// </summary>
    private static object? ObterValorOrdenacao(Ticker_Model ticker, PropertyInfo propriedade)
    {
        var valor = propriedade.GetValue(ticker);
        return valor is null && propriedade.PropertyType == typeof(decimal?) ? 0m : valor;
    }

    /// <summary>
    /// Compara dois valores de ordenação: textos sem diferenciar maiúsculas e minúsculas, demais tipos pela ordem natural.
    /// </summary>
    private static int CompararValores(object? a, object? b) =>
        a is string textoA && b is string textoB
            ? string.Compare(textoA, textoB, StringComparison.OrdinalIgnoreCase)
            : System.Collections.Comparer.Default.Compare(a, b);
}
