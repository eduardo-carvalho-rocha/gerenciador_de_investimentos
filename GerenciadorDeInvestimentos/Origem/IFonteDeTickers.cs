using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// Um lugar de onde se importam tickers (site, planilha etc.). Uma fonte só lê: a gravação, o progresso e o
/// resumo são comuns a todas. Para acrescentar uma fonte, implemente esta interface e registre-a em
/// <see cref="CatalogoDeFontes"/>.
/// </summary>
public interface IFonteDeTickers
{
    /// <summary>
    /// Texto gravado em <see cref="Ticker_Model.Fonte"/> (ex.: "INVESTIDOR10"). Único e imutável, pois é persistido.
    /// </summary>
    string Codigo { get; }

    /// <summary>
    /// Nome exibido ao usuário (ex.: "Investidor10").
    /// </summary>
    string Nome { get; }

    /// <summary>
    /// Ids dos tipos de ativo que a fonte sabe importar (<see cref="Tipo_Ativo_Model.IdAcao"/>, <see cref="Tipo_Ativo_Model.IdFii"/>).
    /// </summary>
    IReadOnlyCollection<int> TiposAtendidos { get; }

    /// <summary>
    /// Verdadeiro quando a fonte sabe procurar um único ticker (<see cref="ConsultarAsync"/>).
    /// </summary>
    bool PermiteConsulta => false;

    /// <summary>
    /// Uso: informa quais dados a fonte fornece para um tipo de ativo; só eles substituem o que está gravado.
    /// Parâmetros: tipo (tipo de ativo).
    /// Retorno: nomes de propriedades de <see cref="Ticker_Model"/>.
    /// </summary>
    /// <param name="tipo">Id do tipo de ativo.</param>
    /// <returns>Os nomes das propriedades fornecidas. Código, tipo, fonte e data não precisam constar.</returns>
    IReadOnlyCollection<string> CamposFornecidos(int tipo);

    /// <summary>
    /// Uso: chamado na thread da tela antes de importar ou consultar, para a fonte pedir ao usuário o que precisar
    /// (ex.: o arquivo de uma planilha). Por padrão não pede nada.
    /// Parâmetros: dono (janela sobre a qual abrir diálogos).
    /// Retorno: falso se o usuário desistiu.
    /// </summary>
    /// <param name="dono">Janela dona dos diálogos; <c>null</c> quando não há tela.</param>
    /// <returns>Verdadeiro para prosseguir; falso para abandonar a operação.</returns>
    bool Preparar(IWin32Window? dono) => true;

    /// <summary>
    /// Uso: abre uma leitura de todos os ativos. Quem chama a descarta ao terminar.
    /// Retorno: uma leitura nova.
    /// </summary>
    /// <returns>A leitura, dona dos recursos usados (conexão, arquivo).</returns>
    ILeituraDeTickers AbrirLeitura();

    /// <summary>
    /// Uso: procura um único ticker; só é chamado quando <see cref="PermiteConsulta"/> é verdadeiro.
    /// Parâmetros: codigo (código de negociação), tipo (tipo de ativo), cancelamento.
    /// Retorno: os dados do ticker, ou <c>null</c> se a fonte não o tem.
    /// </summary>
    /// <param name="codigo">Código de negociação, já em maiúsculas.</param>
    /// <param name="tipo">Um dos <see cref="TiposAtendidos"/>.</param>
    /// <param name="cancelamento">Token para cancelar a consulta.</param>
    /// <returns>Os dados do ticker, ou <c>null</c> se a fonte não o tem.</returns>
    /// <exception cref="NotSupportedException">A fonte não permite consulta.</exception>
    /// <exception cref="HttpRequestException">Falha de rede.</exception>
    /// <exception cref="InvalidDataException">Os dados não têm o formato esperado.</exception>
    /// <exception cref="IOException">Falha ao ler um arquivo.</exception>
    /// <exception cref="OperationCanceledException">A consulta foi cancelada ou demorou demais.</exception>
    Task<Ticker_Model?> ConsultarAsync(string codigo, int tipo, CancellationToken cancelamento = default) =>
        throw new NotSupportedException($"A fonte {Nome} não consulta um ticker isolado.");
}

/// <summary>
/// Uma leitura em andamento de uma fonte, com os recursos que ela usa.
/// </summary>
public interface ILeituraDeTickers : IDisposable
{
    /// <summary>
    /// Uso: descobre quais ativos há na fonte. Os dados de cada um são lidos depois, por <see cref="ItemDeFonte.LerAsync"/>.
    /// Parâmetros: tipo (tipo de ativo), encontrados (andamento), cancelamento.
    /// Retorno: um item por ativo; vazio se não houver nenhum.
    /// </summary>
    /// <param name="tipo">Id de um dos tipos atendidos pela fonte.</param>
    /// <param name="encontrados">Opcional: recebe a quantidade de ativos encontrados até o momento.</param>
    /// <param name="cancelamento">Token para cancelar a leitura.</param>
    /// <returns>Os ativos a importar.</returns>
    /// <exception cref="HttpRequestException">Falha de rede (nada é importado).</exception>
    /// <exception cref="OperationCanceledException">A leitura foi cancelada.</exception>
    Task<IReadOnlyList<ItemDeFonte>> ListarAsync(
        int tipo, IProgress<int>? encontrados = null, CancellationToken cancelamento = default);
}

/// <summary>
/// Um ativo de uma fonte, ainda a ser lido.
/// </summary>
/// <param name="Ticker">Código de negociação, usado no progresso e nos erros.</param>
/// <param name="LerAsync">
/// Lê os dados do ativo. Lança <see cref="HttpRequestException"/>, <see cref="InvalidDataException"/> ou
/// <see cref="IOException"/> quando só este ativo falhou: a importação o registra e segue.
/// </param>
public sealed record ItemDeFonte(string Ticker, Func<CancellationToken, Task<Ticker_Model>> LerAsync);
