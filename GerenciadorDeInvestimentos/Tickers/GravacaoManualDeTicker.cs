using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;

namespace GerenciadorDeInvestimentos.Tickers;

/// <summary>
/// Grava no banco o ticker de "Adicionar manualmente": o digitado ou o encontrado em uma fonte.
/// </summary>
internal static class GravacaoManualDeTicker
{
    /// <summary>
    /// Uso: grava o ticker, confirmando a substituição se ele já existir.
    /// Falhas de banco são devolvidas como mensagem, sem lançar exceção.
    /// Parâmetros: ticker, confirmarSubstituicao, fonte.
    /// Retorno: se gravou e a mensagem de status.
    /// </summary>
    /// <param name="ticker">Ticker validado.</param>
    /// <param name="confirmarSubstituicao">Decide se um ticker que já existe deve ser substituído.</param>
    /// <param name="fonte">Fonte em que o ticker foi consultado; <c>null</c> quando foi digitado.</param>
    /// <returns>Se gravou, e a mensagem de status (<c>null</c> quando o usuário desistiu de substituir).</returns>
    public static (bool Gravou, string? Mensagem) Gravar(
        Ticker_Model ticker, Func<string, bool> confirmarSubstituicao, IFonteDeTickers? fonte = null)
    {
        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            ResultadoGravacaoTickerManual Executar(bool substituir) => fonte is not null
                ? CadastroManualDeTicker.GravarDaFonte(contexto, ticker, fonte, substituir)
                : CadastroManualDeTicker.Gravar(contexto, ticker, substituir);

            var resultado = Executar(false);
            if (resultado == ResultadoGravacaoTickerManual.JaExiste)
            {
                if (!confirmarSubstituicao(ticker.Ticker))
                    return (false, null);

                resultado = Executar(true);
            }

            var comoFoi = fonte is not null ? $"com os dados de {fonte.Nome}" : "manualmente";
            var feito = resultado == ResultadoGravacaoTickerManual.Criado ? "adicionado" : "atualizado";
            return (true, $"Ticker {ticker.Ticker} {feito} {comoFoi}.");
        }
        catch (Exception ex)
        {
            return (false, $"Não foi possível gravar o ticker: {ex.Message}");
        }
    }
}
