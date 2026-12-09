using System.Globalization;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Tickers;

namespace GerenciadorDeInvestimentos.MinhaPosicao;

/// <summary>
/// Filtro e ordenação das posições, sem depender dos controles da tela.
/// </summary>
internal static class FiltroEOrdemDePosicoes
{
    private static readonly StringComparer Alfabetica = StringComparer.Create(new CultureInfo("pt-BR"), ignoreCase: true);

    /// <summary>Mesmas regras da aba Tickers (busca em ticker e nome, sem diferenciar acentos).</summary>
    public static IEnumerable<LinhaDePosicao> Filtrar(
        IReadOnlyCollection<LinhaDePosicao> linhas, int? tipo, string? tipoSetor, string texto)
    {
        var aceitos = FiltroDeTickers.Filtrar(linhas.Select(l => l.Ativo), tipo, tipoSetor, texto).ToHashSet();
        return linhas.Where(l => aceitos.Contains(l.Ativo));
    }

    /// <param name="linhas">Linhas já filtradas.</param>
    /// <param name="ordenarPor">Propriedade de <see cref="LinhaDePosicao"/>; <c>null</c> mantém a ordem do banco.</param>
    /// <param name="crescente">Sentido da ordenação.</param>
    public static List<LinhaDePosicao> Ordenar(IEnumerable<LinhaDePosicao> linhas, string? ordenarPor, bool crescente)
    {
        if (ordenarPor is null)
            return linhas.ToList();

        var propriedade = typeof(LinhaDePosicao).GetProperty(ordenarPor)!;
        object? Chave(LinhaDePosicao linha)
        {
            return propriedade.GetValue(linha);
        }

        var comparador = Comparer<object?>.Create((a, b) => a is string textoA && b is string textoB
            ? Alfabetica.Compare(textoA, textoB)
            : System.Collections.Comparer.Default.Compare(a, b));

        var ordenadas = crescente
            ? linhas.OrderBy(Chave, comparador)
            : linhas.OrderByDescending(Chave, comparador);

        // Em empate, mantém a ordem alfabética por ticker.
        return ordenadas.ThenBy(l => l.AcaoTicker, Alfabetica).ToList();
    }
}
