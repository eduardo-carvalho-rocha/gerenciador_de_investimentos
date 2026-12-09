using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Rebalanceamento;

/// <summary>
/// Lê do banco as posições e as recomendações de um tipo de ativo, cruzadas pelo código do ticker.
/// </summary>
public static class LeitorDeAtivosRebalanceamento
{
    /// <summary>
    /// Uso: monta a entrada do cálculo com os tickers de um tipo que têm posição ou são recomendados.
    /// Parâmetros: contexto, tipo (id do tipo de ativo). Retorno: um ativo por código, ou lista vazia.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="tipo">Id do tipo de ativo.</param>
    /// <returns>Os ativos do tipo; lista vazia se não houver posição nem recomendado.</returns>
    public static IReadOnlyList<AtivoRebalanceamento> Ler(
        GerenciadorDeInvestimentos_DBContext contexto, int tipo = Tipo_Ativo_Model.IdAcao)
    {
        var posicoes = contexto.PosicaoAtual_Model.AsNoTracking()
            .Include(p => p.Ticker)
            .Where(p => p.Ticker!.TipoAtivoId == tipo)
            .ToList()
            .GroupBy(p => Codigo(p.TickerCodigo))
            .ToDictionary(g => g.Key, g => g.ToList());

        var recomendados = contexto.Recomendado_Model.AsNoTracking()
            .Include(r => r.Ticker)
            .Where(r => r.Ticker.TipoAtivoId == tipo)
            .ToList()
            .ToDictionary(r => Codigo(r.Ticker.Ticker), r => r.TickerId);

        var tickers = contexto.Ticker_Model.AsNoTracking()
            .ToList()
            .GroupBy(t => Codigo(t.Ticker))
            .ToDictionary(g => g.Key, g => g.First());

        return posicoes.Keys.Union(recomendados.Keys)
            .Select(codigo =>
            {
                var posicao = posicoes.GetValueOrDefault(codigo);
                var ticker = tickers.GetValueOrDefault(codigo);
                var qtd = posicao?.Sum(p => p.Qtd) ?? 0;
                // Mais de um registro do mesmo ticker: preço médio ponderado pela quantidade.
                var precoMedio = posicao is null ? 0
                    : qtd != 0 ? posicao.Sum(p => p.PrecoMedio * p.Qtd) / qtd
                    : posicao[0].PrecoMedio;

                return new AtivoRebalanceamento(
                    codigo,
                    ticker?.Empresa ?? string.Empty,
                    ticker?.PrecoAtual,
                    recomendados.TryGetValue(codigo, out var id) ? id : null,
                    posicao is not null,
                    precoMedio,
                    qtd,
                    ticker?.AtualizadoEm);
            })
            .ToList();
    }

    private static string Codigo(string ticker) => ticker.Trim().ToUpperInvariant();
}
