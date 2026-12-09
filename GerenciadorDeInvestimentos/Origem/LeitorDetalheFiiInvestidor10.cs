using HtmlAgilityPack;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// Lê a página de um FII no Investidor10 (ex.: "/fiis/kncr11/") e preenche um <see cref="Ticker_Model"/>.
/// Os FIIs só possuem quatro dados entre os usados pelo aplicativo — preço atual, liquidez diária,
/// P/VP e Dividend Yield; todos os demais indicadores ficam <c>null</c> (exibidos como zero).
/// Também lê o "Tipo de fundo", guardado em <see cref="Ticker_Model.Tipo_Setor"/>.
/// </summary>
public sealed class LeitorDetalheFiiInvestidor10
{
    /// <summary>
    /// Propriedades de <see cref="Ticker_Model"/> que este leitor preenche.
    /// </summary>
    public static IReadOnlyCollection<string> CamposLidos { get; } =
    [
        nameof(Ticker_Model.Empresa), nameof(Ticker_Model.Tipo_Setor),
        nameof(Ticker_Model.PrecoAtual), nameof(Ticker_Model.Liquidez_Diaria),
        nameof(Ticker_Model.VALUATION_P_VP), nameof(Ticker_Model.DIVIDENDOS_Dividend_Yield),
        nameof(Ticker_Model.FII_Vacancia)
    ];

    private readonly SiteInvestidor10Client _cliente;

    /// <summary>
    /// Cria o leitor.
    /// </summary>
    /// <param name="cliente">Cliente HTTP usado para baixar a página (controla intervalo e cancelamento).</param>
    public LeitorDetalheFiiInvestidor10(SiteInvestidor10Client cliente)
    {
        _cliente = cliente;
    }

    /// <summary>
    /// Baixa a página do FII e extrai os dados.
    /// </summary>
    /// <param name="item">FII (ticker e nome) obtido da lista.</param>
    /// <param name="cancelamento">Token para cancelar a leitura.</param>
    /// <returns>Um novo <see cref="Ticker_Model"/> com os dados lidos.</returns>
    /// <exception cref="HttpRequestException">Falha ao baixar a página (ex.: 404, bloqueio, rede).</exception>
    /// <exception cref="InvalidDataException">A página não tem os cartões de dados esperados.</exception>
    /// <exception cref="OperationCanceledException">A leitura foi cancelada.</exception>
    public async Task<Ticker_Model> LerAsync(ItemListaTicker item, CancellationToken cancelamento = default)
    {
        var documento = await _cliente.ObterPaginaAsync($"/fiis/{item.Ticker.ToLowerInvariant()}/", cancelamento);
        return ExtrairDados(documento, item);
    }

    /// <summary>
    /// Extrai os dados de uma página de FII já carregada. Os valores ficam em cartões
    /// (<c>div._card</c>) no topo da página; cada cartão é identificado pelo texto do seu título:
    /// "COTAÇÃO", "DY (12M)", "P/VP" e "LIQUIDEZ DIÁRIA".
    /// </summary>
    /// <param name="documento">Página já carregada.</param>
    /// <param name="item">FII (ticker e nome) obtido da lista.</param>
    /// <returns>Um novo <see cref="Ticker_Model"/> com os dados lidos.</returns>
    /// <exception cref="InvalidDataException">Nenhum cartão foi encontrado na página.</exception>
    public static Ticker_Model ExtrairDados(HtmlDocument documento, ItemListaTicker item)
    {
        var cartoes = documento.DocumentNode.SelectNodes(
            "//section[contains(@class,'cards-ticker--fii')]" +
            "//div[contains(concat(' ',normalize-space(@class),' '),' _card ')]");

        if (cartoes is null)
            throw new InvalidDataException($"Cartões de indicadores não encontrados na página do FII {item.Ticker}.");

        var modelo = new Ticker_Model
        {
            Ticker = item.Ticker,
            Empresa = item.Empresa,
            TipoAtivoId = Tipo_Ativo_Model.IdFii,
            Fonte = FonteTicker.Investidor10,
            AtualizadoEm = DateTime.Now
        };

        foreach (var cartao in cartoes)
        {
            var titulo = LerTexto(cartao.SelectSingleNode(".//div[contains(@class,'_card-header')]")).ToUpperInvariant();
            var valor = NumeroBrasileiroHelper.ParaDecimal(
                LerTexto(cartao.SelectSingleNode(".//div[contains(@class,'_card-body')]//span")));

            // Os títulos de cotação e DY trazem o ticker na frente (ex.: "KNCR11 COTAÇÃO"),
            // por isso a comparação é feita por "contém" e não por igualdade.
            if (titulo.Contains("COTAÇÃO"))
                modelo.PrecoAtual = valor;
            else if (titulo.Contains("DY (12M)"))
                modelo.DIVIDENDOS_Dividend_Yield = valor;
            else if (titulo == "P/VP")
                modelo.VALUATION_P_VP = valor;
            else if (titulo.Contains("LIQUIDEZ DIÁRIA"))
                modelo.Liquidez_Diaria = valor;
        }

        modelo.Tipo_Setor = LerTipoDeFundo(documento);
        modelo.FII_Vacancia = LerVacancia(documento);

        return modelo;
    }

    /// <summary>
    /// Lê o "Tipo de fundo" (ex.: "Fundo de Papel", "Fundo de Tijolo") da seção de informações do FII.
    /// Cada informação fica em uma célula (<c>div.cell</c>) com o nome em <c>span.name</c> e o valor em <c>div.value</c>.
    /// Se a célula não existir, devolve vazio (não é considerado erro).
    /// </summary>
    /// <param name="documento">Página do FII já carregada.</param>
    /// <returns>O tipo de fundo, ou texto vazio quando o site não informa.</returns>
    private static string LerTipoDeFundo(HtmlDocument documento)
    {
        var celulas = documento.DocumentNode.SelectNodes(
            "//div[contains(concat(' ',normalize-space(@class),' '),' cell ')]");

        if (celulas is null)
            return string.Empty;

        foreach (var celula in celulas)
        {
            var nome = LerTexto(celula.SelectSingleNode(".//span[contains(@class,'name')]"));
            if (!nome.Equals("TIPO DE FUNDO", StringComparison.OrdinalIgnoreCase))
                continue;

            return LerTexto(celula.SelectSingleNode(".//div[contains(@class,'value')]//span"));
        }

        return string.Empty;
    }

    /// <summary>
    /// Lê a "Vacância" (ex.: "2,70%") da seção de informações do FII, que usa a mesma estrutura de células do tipo de fundo.
    /// O nome é comparado só pelo início ("VAC") e pelo fim ("NCIA"), pois o acento do "Â" depende da codificação da página.
    /// </summary>
    /// <param name="documento">Página do FII já carregada.</param>
    /// <returns>A vacância em percentual, ou <c>null</c> quando o site não informa.</returns>
    private static decimal? LerVacancia(HtmlDocument documento)
    {
        var celulas = documento.DocumentNode.SelectNodes(
            "//div[contains(concat(' ',normalize-space(@class),' '),' cell ')]");

        if (celulas is null)
            return null;

        foreach (var celula in celulas)
        {
            var nome = LerTexto(celula.SelectSingleNode(".//span[contains(@class,'name')]")).ToUpperInvariant();
            if (!nome.StartsWith("VAC") || !nome.EndsWith("NCIA"))
                continue;

            return NumeroBrasileiroHelper.ParaDecimal(
                LerTexto(celula.SelectSingleNode(".//div[contains(@class,'value')]//span")));
        }

        return null;
    }

    /// <summary>
    /// Devolve o texto de um nó HTML, sem entidades e sem espaços nas pontas (vazio se o nó for nulo).
    /// </summary>
    /// <param name="no">Nó HTML (pode ser nulo).</param>
    private static string LerTexto(HtmlNode? no)
    {
        return no is null ? string.Empty : HtmlEntity.DeEntitize(no.InnerText).Trim();
    }
}
