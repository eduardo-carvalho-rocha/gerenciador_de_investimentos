using HtmlAgilityPack;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;
using System.Net;
using System.Net.Http.Headers;

namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// Cliente HTTP responsável por baixar páginas do site Investidor10.
/// Identifica o aplicativo no <c>User-Agent</c>, aguarda um intervalo aleatório entre as requisições
/// (para não sobrecarregar o site nem ser bloqueado) e aceita cancelamento pelo usuário.
/// </summary>
public sealed class SiteInvestidor10Client : IDisposable
{
    /// <summary>
    /// Endereço base do site.
    /// </summary>
    public const string UrlBase = "https://investidor10.com.br";

    /// <summary>
    /// Identificação do aplicativo enviada ao site em cada requisição.
    /// </summary>
    private const string UserAgent = "GerenciadorDeInvestimentos/1.0 (aplicativo pessoal de analise de ativos)";

    /// <summary>
    /// Tempo máximo de espera por uma resposta do site.
    /// </summary>
    private static readonly TimeSpan TempoLimiteRequisicao = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Quantidade máxima de redirecionamentos seguidos por requisição.
    /// </summary>
    private const int MaximoRedirecionamentos = 5;

    private readonly HttpClient _http;
    private readonly TimeSpan _intervaloMinimo;
    private readonly TimeSpan _intervaloMaximo;

    /// <summary>
    /// Indica se já foi feita alguma requisição; a primeira não precisa esperar o intervalo.
    /// </summary>
    private bool _primeiraRequisicaoFeita;

    /// <summary>
    /// Cria o cliente.
    /// </summary>
    /// <param name="intervaloMinimo">Menor espera entre duas requisições. Padrão: 1 segundo.</param>
    /// <param name="intervaloMaximo">Maior espera entre duas requisições. Padrão: 5 segundos.</param>
    /// <exception cref="ArgumentException">O intervalo máximo é menor que o mínimo.</exception>
    public SiteInvestidor10Client(TimeSpan? intervaloMinimo = null, TimeSpan? intervaloMaximo = null)
    {
        _intervaloMinimo = intervaloMinimo ?? TimeSpan.FromSeconds(1);
        _intervaloMaximo = intervaloMaximo ?? TimeSpan.FromSeconds(5);

        if (_intervaloMaximo < _intervaloMinimo)
            throw new ArgumentException("O intervalo máximo não pode ser menor que o mínimo.", nameof(intervaloMaximo));

        // Descompacta automaticamente respostas gzip/deflate/brotli.
        // Os redirecionamentos são seguidos manualmente (ver ObterRespostaAsync), pois o site
        // redireciona "/fiis?page=2" para "http://.../fiis/?page=2" (sem TLS) e o .NET não segue esse rebaixamento.
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.All,
            AllowAutoRedirect = false
        };

        _http = new HttpClient(handler) { Timeout = TempoLimiteRequisicao };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
        _http.DefaultRequestHeaders.Accept.ParseAdd("text/html");
        _http.DefaultRequestHeaders.AcceptLanguage.Add(new StringWithQualityHeaderValue("pt-BR"));
    }

    /// <summary>
    /// Baixa uma página e a devolve já carregada em um <see cref="HtmlDocument"/>.
    /// Antes de cada requisição (exceto a primeira) espera um intervalo aleatório.
    /// </summary>
    /// <param name="url">Endereço completo ou caminho relativo ao site (ex.: "/fiis/?page=2").</param>
    /// <param name="cancelamento">Token usado para cancelar a operação, inclusive durante a espera.</param>
    /// <returns>O documento HTML da página.</returns>
    /// <exception cref="HttpRequestException">Falha de rede ou resposta com erro (ex.: 403, 404, 500).</exception>
    /// <exception cref="OperationCanceledException">A operação foi cancelada.</exception>
    public async Task<HtmlDocument> ObterPaginaAsync(string url, CancellationToken cancelamento = default)
    {
        await AguardarIntervaloAsync(cancelamento);

        var endereco = url.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? url : UrlBase + url;

        using var resposta = await ObterRespostaAsync(endereco, cancelamento);
        resposta.EnsureSuccessStatusCode();

        var html = await resposta.Content.ReadAsStringAsync(cancelamento);

        var documento = new HtmlDocument();
        documento.LoadHtml(html);
        return documento;
    }

    /// <summary>
    /// Faz o GET seguindo manualmente os redirecionamentos (no máximo <see cref="MaximoRedirecionamentos"/>).
    /// Quando o destino for "http" no próprio domínio do site, ele é promovido para "https".
    /// </summary>
    /// <param name="endereco">Endereço completo da requisição.</param>
    /// <param name="cancelamento">Token de cancelamento.</param>
    /// <returns>A resposta final (o chamador deve descartá-la).</returns>
    /// <exception cref="HttpRequestException">Redirecionamento inválido, para outro domínio ou em excesso.</exception>
    private async Task<HttpResponseMessage> ObterRespostaAsync(string endereco, CancellationToken cancelamento)
    {
        var uri = new Uri(endereco);

        for (var tentativa = 0; tentativa <= MaximoRedirecionamentos; tentativa++)
        {
            var resposta = await _http.GetAsync(uri, cancelamento);

            // Qualquer resposta que não seja redirecionamento (3xx com destino) é a resposta final.
            var destino = resposta.Headers.Location;
            if ((int)resposta.StatusCode is < 300 or >= 400 || destino is null)
                return resposta;

            resposta.Dispose();

            var proximo = destino.IsAbsoluteUri ? destino : new Uri(uri, destino);

            // Por segurança, só segue redirecionamentos dentro do domínio do Investidor10.
            if (!proximo.Host.Equals(uri.Host, StringComparison.OrdinalIgnoreCase))
                throw new HttpRequestException($"Redirecionamento para outro domínio bloqueado: {proximo.Host}");

            uri = new UriBuilder(proximo) { Scheme = Uri.UriSchemeHttps, Port = -1 }.Uri;
        }

        throw new HttpRequestException("Redirecionamentos em excesso.");
    }

    /// <summary>
    /// Espera um tempo aleatório entre o intervalo mínimo e o máximo.
    /// Não espera na primeira requisição.
    /// </summary>
    /// <param name="cancelamento">Token que interrompe a espera.</param>
    private async Task AguardarIntervaloAsync(CancellationToken cancelamento)
    {
        if (!_primeiraRequisicaoFeita)
        {
            _primeiraRequisicaoFeita = true;
            return;
        }

        var faixaMs = (_intervaloMaximo - _intervaloMinimo).TotalMilliseconds;
        var esperaMs = _intervaloMinimo.TotalMilliseconds + Random.Shared.NextDouble() * faixaMs;

        await Task.Delay(TimeSpan.FromMilliseconds(esperaMs), cancelamento);
    }

    /// <summary>
    /// Libera os recursos do <see cref="HttpClient"/>.
    /// </summary>
    public void Dispose() => _http.Dispose();
}
