using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// O site Investidor10 como fonte de tickers.
/// </summary>
public sealed class FonteInvestidor10 : IFonteDeTickers
{
    /// <inheritdoc />
    public string Codigo => FonteTicker.Investidor10;

    /// <inheritdoc />
    public string Nome => "Investidor10";

    /// <inheritdoc />
    public IReadOnlyCollection<int> TiposAtendidos { get; } = [Tipo_Ativo_Model.IdAcao, Tipo_Ativo_Model.IdFii];

    /// <inheritdoc />
    public bool PermiteConsulta => true;

    /// <summary>
    /// Uso: informa os dados que o site fornece para o tipo.
    /// Parâmetros: tipo (ação ou FII).
    /// Retorno: nomes de propriedades de <see cref="Ticker_Model"/>.
    /// </summary>
    /// <param name="tipo">Ação ou FII.</param>
    /// <returns>Os campos lidos pelo leitor de detalhe daquele tipo.</returns>
    public IReadOnlyCollection<string> CamposFornecidos(int tipo) => tipo == Tipo_Ativo_Model.IdFii
        ? LeitorDetalheFiiInvestidor10.CamposLidos
        : LeitorDetalheAcaoInvestidor10.CamposLidos;

    /// <summary>
    /// Uso: abre uma leitura do site, com um único cliente HTTP para controlar o intervalo entre requisições.
    /// Retorno: a leitura.
    /// </summary>
    /// <returns>Uma leitura nova.</returns>
    public ILeituraDeTickers AbrirLeitura() => new Leitura();

    /// <inheritdoc />
    public Task<Ticker_Model?> ConsultarAsync(
        string codigo, int tipo, CancellationToken cancelamento = default) =>
        ConsultaTickerInvestidor10.BuscarAsync(codigo, tipo, cancelamento);

    /// <summary>
    /// Leitura do site: primeiro a lista de ativos, depois a página de cada um.
    /// </summary>
    private sealed class Leitura : ILeituraDeTickers
    {
        private readonly SiteInvestidor10Client _cliente = new();

        /// <summary>
        /// Uso: lê a lista do site e prepara a leitura da página de cada ativo.
        /// Parâmetros: tipo, encontrados (andamento), cancelamento.
        /// Retorno: os ativos listados.
        /// </summary>
        /// <param name="tipo">Ação ou FII.</param>
        /// <param name="encontrados">Opcional: recebe a quantidade encontrada até o momento.</param>
        /// <param name="cancelamento">Token para cancelar.</param>
        /// <returns>Os ativos, na ordem do site.</returns>
        /// <exception cref="HttpRequestException">Falha ao baixar a lista.</exception>
        /// <exception cref="OperationCanceledException">A leitura foi cancelada.</exception>
        public async Task<IReadOnlyList<ItemDeFonte>> ListarAsync(
            int tipo, IProgress<int>? encontrados = null, CancellationToken cancelamento = default)
        {
            var lista = await new LeitorListaTickersInvestidor10(_cliente).LerAsync(tipo, encontrados, cancelamento);
            var leitorFii = new LeitorDetalheFiiInvestidor10(_cliente);
            var leitorAcao = new LeitorDetalheAcaoInvestidor10(_cliente);

            return lista
                .Select(item => new ItemDeFonte(item.Ticker, token => item.TipoAtivoId == Tipo_Ativo_Model.IdFii
                    ? leitorFii.LerAsync(item, token)
                    : leitorAcao.LerAsync(item, token)))
                .ToList();
        }

        /// <summary>
        /// Uso: libera o cliente HTTP.
        /// </summary>
        public void Dispose() => _cliente.Dispose();
    }
}
