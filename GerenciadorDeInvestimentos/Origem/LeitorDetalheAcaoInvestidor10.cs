using HtmlAgilityPack;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;
using System.Globalization;
using System.Text;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// Lê a página de uma ação no Investidor10 (ex.: "/acoes/petr4/") e preenche um <see cref="Ticker_Model"/>
/// com o preço atual, a liquidez média diária e os indicadores fundamentalistas
/// (grupos Valuation, Eficiência, Rentabilidade, Dividendos e Endividamento).
/// O grupo Crescimento não é lido, pois não faz parte do modelo.
/// </summary>
public sealed class LeitorDetalheAcaoInvestidor10
{
    /// <summary>
    /// Associa o rótulo normalizado de cada indicador (ver <see cref="NormalizarRotulo"/>) à propriedade
    /// do <see cref="Ticker_Model"/> que recebe o valor. Cobre grafias alternativas do mesmo rótulo.
    /// </summary>
    private static readonly Dictionary<string, string> Indicadores = new()
    {
        // Valuation
        ["pvp"] = nameof(Ticker_Model.VALUATION_P_VP),
        ["pl"] = nameof(Ticker_Model.VALUATION_P_L),
        ["preceitapsr"] = nameof(Ticker_Model.VALUATION_P_Receita),
        ["preceita"] = nameof(Ticker_Model.VALUATION_P_Receita),
        ["psr"] = nameof(Ticker_Model.VALUATION_P_Receita),
        ["evebitda"] = nameof(Ticker_Model.VALUATION_EV_EBITDA),
        ["evebit"] = nameof(Ticker_Model.VALUATION_EV_EBIT),
        ["pebitda"] = nameof(Ticker_Model.VALUATION_P_EBITDA),
        ["pebit"] = nameof(Ticker_Model.VALUATION_P_EBIT),
        ["pativo"] = nameof(Ticker_Model.VALUATION_P_Ativo),
        ["pativocircliq"] = nameof(Ticker_Model.VALUATION_P_Ativo_Circ_Liq),
        ["pativocirculanteliquido"] = nameof(Ticker_Model.VALUATION_P_Ativo_Circ_Liq),
        ["pcapgiro"] = nameof(Ticker_Model.VALUATION_P_Cap_Giro),
        ["pcapitaldegiro"] = nameof(Ticker_Model.VALUATION_P_Cap_Giro),
        ["lpa"] = nameof(Ticker_Model.VALUATION_LPA),
        ["vpa"] = nameof(Ticker_Model.VALUATION_VPA),

        // Eficiência
        ["margembruta"] = nameof(Ticker_Model.EFICIENCIA_Margem_Bruta),
        ["margemebitda"] = nameof(Ticker_Model.EFICIENCIA_Margem_EBITDA),
        ["margemebit"] = nameof(Ticker_Model.EFICIENCIA_Margem_EBIT),
        ["margemliquida"] = nameof(Ticker_Model.EFICIENCIA_Margem_Liquida),
        ["giroativos"] = nameof(Ticker_Model.EFICIENCIA_Giro_de_Ativos),
        ["girodeativos"] = nameof(Ticker_Model.EFICIENCIA_Giro_de_Ativos),

        // Rentabilidade
        ["roe"] = nameof(Ticker_Model.RENTABILIDADE_ROE),
        ["roa"] = nameof(Ticker_Model.RENTABILIDADE_ROA),
        ["roic"] = nameof(Ticker_Model.RENTABILIDADE_ROIC),

        // Dividendos
        ["dividendyield"] = nameof(Ticker_Model.DIVIDENDOS_Dividend_Yield),
        ["payout"] = nameof(Ticker_Model.DIVIDENDOS_Payout),

        // Endividamento
        ["liquidezcorrente"] = nameof(Ticker_Model.ENDIVIDAMENTO_Liquidez_Corrente),
        ["dividaliquidaebitda"] = nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Liquida_EBITDA),
        ["dividaliquidaebit"] = nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Liquida_EBIT),
        ["dividaliquidapatrimonio"] = nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Liquida_Patrimonio),
        ["dividabrutapatrimonio"] = nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Bruta_Por_Patrimonio),
        ["patrimonioativos"] = nameof(Ticker_Model.ENDIVIDAMENTO_Patrimonio_Por_Ativos),
        ["passivosativos"] = nameof(Ticker_Model.ENDIVIDAMENTO_Passivos_Ativos),
    };

    /// <summary>
    /// Propriedades de <see cref="Ticker_Model"/> que este leitor preenche.
    /// </summary>
    public static IReadOnlyCollection<string> CamposLidos { get; } =
    [
        nameof(Ticker_Model.Empresa), nameof(Ticker_Model.Tipo_Setor),
        nameof(Ticker_Model.PrecoAtual), nameof(Ticker_Model.Liquidez_Diaria),
        .. Indicadores.Values.Distinct()
    ];

    private readonly SiteInvestidor10Client _cliente;

    /// <summary>
    /// Cria o leitor.
    /// </summary>
    /// <param name="cliente">Cliente HTTP usado para baixar a página (controla intervalo e cancelamento).</param>
    public LeitorDetalheAcaoInvestidor10(SiteInvestidor10Client cliente)
    {
        _cliente = cliente;
    }

    /// <summary>
    /// Baixa a página da ação e extrai os dados.
    /// </summary>
    /// <param name="item">Ação (ticker e nome) obtida da lista.</param>
    /// <param name="cancelamento">Token para cancelar a leitura.</param>
    /// <returns>Um novo <see cref="Ticker_Model"/> com os dados lidos.</returns>
    /// <exception cref="HttpRequestException">Falha ao baixar a página (ex.: 404, bloqueio, rede).</exception>
    /// <exception cref="InvalidDataException">A página não tem preço nem indicadores.</exception>
    /// <exception cref="OperationCanceledException">A leitura foi cancelada.</exception>
    public async Task<Ticker_Model> LerAsync(ItemListaTicker item, CancellationToken cancelamento = default)
    {
        var documento = await _cliente.ObterPaginaAsync($"/acoes/{item.Ticker.ToLowerInvariant()}/", cancelamento);
        return ExtrairDados(documento, item);
    }

    /// <summary>
    /// Extrai os dados de uma página de ação já carregada.
    /// <list type="bullet">
    /// <item>Preço atual: cartão "COTAÇÃO" no topo da página.</item>
    /// <item>Liquidez média diária: célula "Liquidez Média Diária" da seção de informações.</item>
    /// <item>Setor: célula "Setor" da seção de informações da empresa (guardado em <see cref="Ticker_Model.Tipo_Setor"/>).</item>
    /// <item>Indicadores: cartões (<c>article.indicator-card</c>) do bloco <c>.indicator-groups</c>.</item>
    /// </list>
    /// Qualquer dado numérico ausente permanece <c>null</c> e o setor ausente fica vazio.
    /// </summary>
    /// <param name="documento">Página já carregada.</param>
    /// <param name="item">Ação (ticker e nome) obtida da lista.</param>
    /// <returns>Um novo <see cref="Ticker_Model"/> com os dados lidos.</returns>
    /// <exception cref="InvalidDataException">Nem o preço nem nenhum indicador foram encontrados.</exception>
    public static Ticker_Model ExtrairDados(HtmlDocument documento, ItemListaTicker item)
    {
        var raiz = documento.DocumentNode;

        var modelo = new Ticker_Model
        {
            Ticker = item.Ticker,
            Empresa = item.Empresa,
            TipoAtivoId = Tipo_Ativo_Model.IdAcao,
            Fonte = FonteTicker.Investidor10,
            AtualizadoEm = DateTime.Now
        };

        // Preço atual: primeiro valor do corpo do cartão de cotação.
        var precoTexto = LerTexto(raiz.SelectSingleNode(
            "//div[contains(concat(' ',normalize-space(@class),' '),' cotacao ')]" +
            "//div[contains(@class,'_card-body')]//span"));
        modelo.PrecoAtual = NumeroBrasileiroHelper.ParaDecimal(precoTexto);

        // Liquidez média diária: prefere o valor completo (ex.: "R$ 3.170.390.000");
        // se não existir, usa o valor resumido (ex.: "R$ 3,17 Bilhões").
        var celulaLiquidez = raiz.SelectSingleNode(
            "//div[contains(@class,'cell')][span[contains(@class,'title')][contains(normalize-space(.),'Liquidez Média Diária')]]");
        if (celulaLiquidez is not null)
        {
            var detalhe = LerTexto(celulaLiquidez.SelectSingleNode(".//div[contains(@class,'detail-value')]"));
            var resumo = LerTexto(celulaLiquidez.SelectSingleNode(".//div[contains(@class,'simple-value')]"));
            modelo.Liquidez_Diaria = NumeroBrasileiroHelper.ParaDecimal(detalhe)
                                     ?? NumeroBrasileiroHelper.ParaDecimal(resumo);
        }

        modelo.Tipo_Setor = LerSetor(raiz);

        // Indicadores: cada cartão tem o rótulo em ".indicator-card-title" e o valor em ".indicator-card-value".
        var cartoes = raiz.SelectNodes("//div[contains(@class,'indicator-groups')]//article[contains(@class,'indicator-card')]");
        var indicadoresLidos = 0;
        if (cartoes is not null)
        {
            foreach (var cartao in cartoes)
            {
                var rotulo = NormalizarRotulo(LerTexto(cartao.SelectSingleNode(".//div[contains(@class,'indicator-card-title')]")));
                if (!Indicadores.TryGetValue(rotulo, out var propriedade))
                    continue; // Indicador que não faz parte do modelo (ex.: grupo Crescimento).

                var valor = NumeroBrasileiroHelper.ParaDecimal(
                    LerTexto(cartao.SelectSingleNode(".//div[contains(@class,'indicator-card-value')]//span")));
                typeof(Ticker_Model).GetProperty(propriedade)!.SetValue(modelo, valor);
                indicadoresLidos++;
            }
        }

        if (modelo.PrecoAtual is null && indicadoresLidos == 0)
            throw new InvalidDataException($"Preço e indicadores não encontrados na página da ação {item.Ticker}.");

        return modelo;
    }

    /// <summary>
    /// Lê o "Setor" (ex.: "Financeiro", "Petróleo, Gás e Biocombustíveis") da seção de informações da empresa.
    /// A célula (<c>div.cell</c>) tem o rótulo em <c>span.title</c> e o valor em <c>span.value</c>.
    /// Só vale o rótulo exatamente "Setor": "Subsetor" e "Segmento" são ignorados, assim como os rótulos
    /// de comparação dos indicadores (<c>indicator-card-comparison-label</c>), que não ficam em uma célula.
    /// Se a célula não existir, devolve vazio (não é considerado erro).
    /// </summary>
    /// <param name="raiz">Nó raiz da página já carregada.</param>
    /// <returns>O setor, ou texto vazio quando o site não informa.</returns>
    private static string LerSetor(HtmlNode raiz)
    {
        var celula = raiz.SelectSingleNode(
            "//div[contains(concat(' ',normalize-space(@class),' '),' cell ')]" +
            "[.//span[contains(concat(' ',normalize-space(@class),' '),' title ')][normalize-space(.)='Setor']]");

        return celula is null
            ? string.Empty
            : LerTexto(celula.SelectSingleNode(".//span[contains(concat(' ',normalize-space(@class),' '),' value ')]"));
    }

    /// <summary>
    /// Normaliza o rótulo de um indicador para comparação: minúsculas, sem acentos e
    /// somente letras e números (ex.: "Dívida Líquida / EBITDA" vira "dividaliquidaebitda").
    /// </summary>
    /// <param name="rotulo">Rótulo como aparece na página.</param>
    private static string NormalizarRotulo(string rotulo)
    {
        var decomposto = rotulo.Normalize(NormalizationForm.FormD);
        var resultado = new StringBuilder(decomposto.Length);

        foreach (var caractere in decomposto)
        {
            // Descarta os acentos (marcas de combinação) e qualquer caractere que não seja letra ou número.
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsLetterOrDigit(caractere))
                resultado.Append(char.ToLowerInvariant(caractere));
        }

        return resultado.ToString();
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
