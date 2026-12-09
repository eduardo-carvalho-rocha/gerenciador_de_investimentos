using HtmlAgilityPack;
using GerenciadorDeInvestimentos.Model;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// Item da lista de ativos do Investidor10: código de negociação e nome da empresa/fundo.
/// </summary>
/// <param name="Ticker">Código de negociação (ex.: PETR4, KNCR11).</param>
/// <param name="Empresa">Nome da empresa (ação) ou do fundo (FII).</param>
/// <param name="TipoAtivoId">Id do tipo do ativo: <see cref="Model.Tipo_Ativo_Model.IdAcao"/> ou <see cref="Model.Tipo_Ativo_Model.IdFii"/>.</param>
public sealed record ItemListaTicker(string Ticker, string Empresa, int TipoAtivoId);

/// <summary>
/// Lê a lista completa de ações ou de FIIs das páginas "/acoes/" e "/fiis/" do Investidor10,
/// percorrendo todas as páginas (80 ativos por página).
/// </summary>
public sealed class LeitorListaTickersInvestidor10
{
    /// <summary>
    /// Limite de segurança de páginas lidas, para evitar laço infinito se o site mudar o comportamento.
    /// </summary>
    private const int MaximoPaginas = 100;

    private readonly SiteInvestidor10Client _cliente;

    /// <summary>
    /// Cria o leitor.
    /// </summary>
    /// <param name="cliente">Cliente HTTP usado para baixar as páginas (controla intervalo e cancelamento).</param>
    public LeitorListaTickersInvestidor10(SiteInvestidor10Client cliente)
    {
        _cliente = cliente;
    }

    /// <summary>
    /// Lê todas as páginas da lista do tipo informado até uma página não trazer nenhum ticker novo
    /// (o site não informa o total de páginas).
    /// </summary>
    /// <param name="tipo">Id do tipo a listar: <see cref="Model.Tipo_Ativo_Model.IdAcao"/> ou <see cref="Model.Tipo_Ativo_Model.IdFii"/>.</param>
    /// <param name="paginaLida">Opcional: chamado a cada página lida, com o total de tickers acumulado até o momento.</param>
    /// <param name="cancelamento">Token para cancelar a leitura.</param>
    /// <returns>Os tickers sem repetição, na ordem em que aparecem no site.</returns>
    /// <exception cref="HttpRequestException">Falha ao baixar alguma página da lista.</exception>
    /// <exception cref="OperationCanceledException">A leitura foi cancelada.</exception>
    public async Task<IReadOnlyList<ItemListaTicker>> LerAsync(
        int tipo,
        IProgress<int>? paginaLida = null,
        CancellationToken cancelamento = default)
    {
        var caminho = tipo == Tipo_Ativo_Model.IdFii ? "/fiis/" : "/acoes/";

        // O dicionário evita tickers repetidos; a lista guarda a ordem em que aparecem no site.
        var encontrados = new Dictionary<string, ItemListaTicker>(StringComparer.OrdinalIgnoreCase);
        var ordem = new List<ItemListaTicker>();

        for (var pagina = 1; pagina <= MaximoPaginas; pagina++)
        {
            var documento = await _cliente.ObterPaginaAsync($"{caminho}?page={pagina}", cancelamento);

            var novos = 0;
            foreach (var item in ExtrairItens(documento, tipo))
            {
                if (encontrados.TryAdd(item.Ticker, item))
                {
                    ordem.Add(item);
                    novos++;
                }
            }

            paginaLida?.Report(ordem.Count);

            // Página sem nenhum ticker novo: acabaram as páginas.
            if (novos == 0)
                break;
        }

        return ordem;
    }

    /// <summary>
    /// Extrai os pares ticker/empresa de uma página da lista.
    /// Cada linha da tabela tem, na primeira célula, um link com dois textos:
    /// o primeiro é o ticker e o segundo é o nome da empresa.
    /// </summary>
    /// <param name="documento">Página já carregada.</param>
    /// <param name="tipo">Id do tipo de ativo da lista.</param>
    private static IEnumerable<ItemListaTicker> ExtrairItens(HtmlDocument documento, int tipo)
    {
        var links = documento.DocumentNode.SelectNodes("//tr/td[contains(@class,'sticky')]//a");
        if (links is null)
            yield break;

        foreach (var link in links)
        {
            var textos = link.SelectNodes(".//span");
            var ticker = LimparTexto(textos?.ElementAtOrDefault(0)?.InnerText);
            if (ticker.Length == 0)
                continue;

            // O nome fica no segundo texto; se faltar, usa o atributo "title" do link.
            var empresa = LimparTexto(textos?.ElementAtOrDefault(1)?.InnerText);
            if (empresa.Length == 0)
                empresa = LimparTexto(link.GetAttributeValue("title", string.Empty));

            yield return new ItemListaTicker(ticker.ToUpperInvariant(), empresa, tipo);
        }
    }

    /// <summary>
    /// Decodifica entidades HTML (ex.: "&amp;amp;") e remove espaços das pontas.
    /// </summary>
    /// <param name="texto">Texto bruto lido do HTML (pode ser nulo).</param>
    private static string LimparTexto(string? texto)
    {
        return string.IsNullOrWhiteSpace(texto) ? string.Empty : HtmlEntity.DeEntitize(texto).Trim();
    }
}
