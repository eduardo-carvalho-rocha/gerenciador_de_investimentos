using System.Net;
using HtmlAgilityPack;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// Consulta um único ticker no Investidor10 ("/acoes/TICKER/" ou "/fiis/TICKER/"), com os mesmos leitores da importação.
/// </summary>
public static class ConsultaTickerInvestidor10
{
    /// <summary>Lê a página do ticker.</summary>
    /// <returns>Os dados do ticker, ou <c>null</c> se o site não tem esse código para esse tipo.</returns>
    /// <exception cref="HttpRequestException">Falha de rede, bloqueio ou erro do site.</exception>
    /// <exception cref="InvalidDataException">A página existe, mas não tem os dados esperados.</exception>
    /// <exception cref="OperationCanceledException">A consulta foi cancelada ou o site não respondeu a tempo.</exception>
    public static async Task<Ticker_Model?> BuscarAsync(
        string codigo, int tipo, CancellationToken cancelamento = default)
    {
        var secao = tipo == Tipo_Ativo_Model.IdFii ? "fiis" : "acoes";

        using var cliente = new SiteInvestidor10Client();
        HtmlAgilityPack.HtmlDocument pagina;
        try
        {
            pagina = await cliente.ObterPaginaAsync($"/{secao}/{codigo.ToLowerInvariant()}/", cancelamento);
        }
        // O site responde 410 (ou 404) quando o código não existe naquela seção.
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone)
        {
            return null;
        }

        return ExtrairDados(pagina, codigo, tipo);
    }

    /// <summary>Extrai os dados de uma página já carregada, inclusive o nome (na importação ele vem da lista).</summary>
    public static Ticker_Model ExtrairDados(HtmlAgilityPack.HtmlDocument pagina, string codigo, int tipo)
    {
        var nome = pagina.DocumentNode.SelectSingleNode("//h2[contains(@class,'name-company')]");
        var empresa = nome is null ? string.Empty : HtmlEntity.DeEntitize(nome.InnerText).Trim();
        var item = new ItemListaTicker(codigo.ToUpperInvariant(), empresa, tipo);

        return tipo == Tipo_Ativo_Model.IdFii
            ? LeitorDetalheFiiInvestidor10.ExtrairDados(pagina, item)
            : LeitorDetalheAcaoInvestidor10.ExtrairDados(pagina, item);
    }
}
