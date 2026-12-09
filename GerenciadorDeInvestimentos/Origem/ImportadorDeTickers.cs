using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// Andamento da importação, usado para atualizar a barra de progresso da tela.
/// </summary>
/// <param name="Fase">Texto descrevendo a etapa atual (ex.: "Lendo a lista de FIIs").</param>
/// <param name="Atual">Quantidade de ativos já processados.</param>
/// <param name="Total">Total de ativos a processar (0 enquanto a lista ainda está sendo lida).</param>
/// <param name="Ticker">Ticker processado por último (vazio quando não se aplica).</param>
public sealed record ProgressoImportacao(string Fase, int Atual, int Total, string Ticker);

/// <summary>
/// Falha ocorrida ao importar um ticker específico.
/// </summary>
/// <param name="Ticker">Ticker que não pôde ser importado.</param>
/// <param name="Mensagem">Motivo da falha.</param>
public sealed record ErroImportacao(string Ticker, string Mensagem);

/// <summary>
/// Resultado final de uma importação, exibido ao usuário ao término.
/// </summary>
public sealed class ResumoImportacao
{
    /// <summary>
    /// Quantidade de ativos que a importação pretendia processar.
    /// </summary>
    public int Total { get; init; }

    /// <summary>
    /// Quantidade de tickers novos, inseridos no banco.
    /// </summary>
    public int Inseridos { get; set; }

    /// <summary>
    /// Quantidade de tickers que já existiam e foram atualizados.
    /// </summary>
    public int Atualizados { get; set; }

    /// <summary>
    /// Tickers que foram pulados por erro, com o motivo.
    /// </summary>
    public List<ErroImportacao> Erros { get; } = new();

    /// <summary>
    /// Indica que o usuário cancelou a importação antes do fim (o que já foi lido permanece salvo).
    /// </summary>
    public bool Cancelada { get; set; }

    /// <summary>
    /// Texto pronto para exibir ao usuário com o resultado da importação.
    /// </summary>
    /// <param name="maximoErros">Quantidade máxima de tickers com erro listados (os demais viram "e mais N").</param>
    public string ParaTexto(int maximoErros = 15)
    {
        var texto = $"{(Cancelada ? "Importação cancelada." : "Importação concluída.")}\n" +
                    $"Inseridos: {Inseridos}\nAtualizados: {Atualizados}\nCom erro: {Erros.Count}\nTotal previsto: {Total}";

        if (Erros.Count > 0)
        {
            texto += "\n\nTickers com erro:\n" + string.Join("\n", Erros.Take(maximoErros).Select(e => $"- {e.Ticker}: {e.Mensagem}"));
            if (Erros.Count > maximoErros)
                texto += $"\n... e mais {Erros.Count - maximoErros}";
        }

        return texto;
    }
}

/// <summary>
/// Importa ações ou FIIs de qualquer <see cref="IFonteDeTickers"/> para a tabela de tickers: lista os ativos,
/// lê cada um e grava conforme <see cref="GravacaoDeFonte"/>. Um ativo com falha é pulado e registrado no resumo,
/// e a importação continua.
/// </summary>
public sealed class ImportadorDeTickers
{
    private readonly IFonteDeTickers _fonte;
    private readonly Func<GerenciadorDeInvestimentos_DBContext> _criarContexto;

    /// <summary>
    /// Cria o importador.
    /// </summary>
    /// <param name="fonte">De onde ler.</param>
    /// <param name="criarContexto">Opcional: cria o contexto do banco; o padrão é o banco do programa.</param>
    public ImportadorDeTickers(IFonteDeTickers fonte, Func<GerenciadorDeInvestimentos_DBContext>? criarContexto = null)
    {
        _fonte = fonte;
        _criarContexto = criarContexto ?? (() => new GerenciadorDeInvestimentos_DBContext());
    }

    /// <summary>
    /// Uso: importa todos os ativos do tipo informado. Cada ativo é gravado assim que lido,
    /// então um cancelamento não perde o que já foi importado.
    /// Parâmetros: tipo, progresso, cancelamento.
    /// Retorno: o resumo da importação.
    /// </summary>
    /// <param name="tipo">Um dos tipos atendidos pela fonte (<see cref="IFonteDeTickers.TiposAtendidos"/>); o nome aparece nas mensagens.</param>
    /// <param name="progresso">Opcional: recebe o andamento da importação.</param>
    /// <param name="cancelamento">Token para cancelar; o que já foi importado permanece salvo.</param>
    /// <returns>O resumo da importação.</returns>
    /// <exception cref="HttpRequestException">Falha ao listar os ativos (nada é importado).</exception>
    public async Task<ResumoImportacao> ImportarAsync(
        Tipo_Ativo_Model tipo,
        IProgress<ProgressoImportacao>? progresso = null,
        CancellationToken cancelamento = default)
    {
        var nomeTipo = tipo.Nome;
        progresso?.Report(new ProgressoImportacao($"Lendo a lista de {nomeTipo}...", 0, 0, string.Empty));

        using var leitura = _fonte.AbrirLeitura();

        IReadOnlyList<ItemDeFonte> itens;
        try
        {
            var lista = new Progress<int>(qtd =>
                progresso?.Report(new ProgressoImportacao($"Lendo a lista de {nomeTipo}... ({qtd} encontrados)", 0, 0, string.Empty)));
            itens = await leitura.ListarAsync(tipo.Id, lista, cancelamento);
        }
        catch (OperationCanceledException) when (cancelamento.IsCancellationRequested)
        {
            // Cancelado ainda durante a leitura da lista: nada foi importado.
            return new ResumoImportacao { Cancelada = true };
        }

        return await ImportarItensAsync(itens, progresso, cancelamento);
    }

    /// <summary>
    /// Uso: lê e grava cada item, inserindo ou atualizando pelo código do ticker.
    /// Parâmetros: itens, progresso, cancelamento.
    /// Retorno: o resumo da importação.
    /// </summary>
    /// <param name="itens">Ativos a importar.</param>
    /// <param name="progresso">Opcional: recebe o andamento da importação.</param>
    /// <param name="cancelamento">Token para cancelar a importação.</param>
    /// <returns>O resumo da importação.</returns>
    private async Task<ResumoImportacao> ImportarItensAsync(
        IReadOnlyList<ItemDeFonte> itens,
        IProgress<ProgressoImportacao>? progresso,
        CancellationToken cancelamento)
    {
        var resumo = new ResumoImportacao { Total = itens.Count };

        using var contexto = _criarContexto();

        // Carrega os tickers já existentes de uma vez (poucas centenas de linhas) para decidir entre inserir e atualizar.
        var existentes = await contexto.Ticker_Model.ToDictionaryAsync(
            t => t.Ticker, StringComparer.OrdinalIgnoreCase, cancelamento);

        for (var i = 0; i < itens.Count; i++)
        {
            var item = itens[i];
            progresso?.Report(new ProgressoImportacao($"Importando {item.Ticker}...", i, itens.Count, item.Ticker));

            try
            {
                cancelamento.ThrowIfCancellationRequested();

                var lido = await item.LerAsync(cancelamento);

                existentes.TryGetValue(lido.Ticker.Trim(), out var atual);
                var gravado = GravacaoDeFonte.Aplicar(contexto, atual, lido, _fonte, DateTime.Now);
                await contexto.SaveChangesAsync(cancelamento);

                existentes[gravado.Ticker] = gravado;
                if (atual is null)
                    resumo.Inseridos++;
                else
                    resumo.Atualizados++;
            }
            catch (OperationCanceledException) when (cancelamento.IsCancellationRequested)
            {
                resumo.Cancelada = true;
                break;
            }
            catch (Exception ex) when (ex is HttpRequestException or InvalidDataException or IOException or TaskCanceledException)
            {
                // Falha de rede, dado inválido ou tempo esgotado: pula o ticker e segue com os próximos.
                resumo.Erros.Add(new ErroImportacao(item.Ticker, ex.Message));
            }
        }

        progresso?.Report(new ProgressoImportacao(
            resumo.Cancelada ? "Importação cancelada." : "Importação concluída.",
            resumo.Inseridos + resumo.Atualizados + resumo.Erros.Count, itens.Count, string.Empty));

        return resumo;
    }
}
