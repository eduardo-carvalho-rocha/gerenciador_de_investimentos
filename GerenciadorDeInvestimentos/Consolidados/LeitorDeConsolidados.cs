using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;

namespace GerenciadorDeInvestimentos.Consolidados;

/// <summary>
/// Lê do banco os tipos de ativo e as posições, com o preço de cada ticker, e os consolida.
/// </summary>
public static class LeitorDeConsolidados
{
    /// <summary>
    /// Consolida a carteira gravada. Cada posição conta no tipo de ativo do ticker dela.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <returns>O resultado de <see cref="CalculoDeConsolidados.Calcular"/>.</returns>
    public static ResultadoConsolidado Ler(GerenciadorDeInvestimentos_DBContext contexto)
    {
        var tipos = contexto.Tipo_Ativo_Model.AsNoTracking().ToList();

        var posicoes = contexto.PosicaoAtual_Model.AsNoTracking()
            .Include(p => p.Ticker)
            .AsEnumerable()
            .Select(p => new PosicaoConsolidavel(p.TickerCodigo, p.Ticker!.TipoAtivoId, p.Qtd, p.Ticker.PrecoAtual))
            .ToList();

        return CalculoDeConsolidados.Calcular(tipos, posicoes);
    }
}
