using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;

namespace GerenciadorDeInvestimentos.Tickers;

/// <summary>
/// A importação de uma fonte e o seu acompanhamento na tela (botões, barra de progresso e status):
/// no máximo uma por vez, e pode ser cancelada.
/// </summary>
internal sealed class ImportacaoDeTickers
{
    private readonly ProgressBar _barra;
    private readonly Label _status;
    private readonly Button _cancelar;
    private readonly Control[] _bloqueados;
    private CancellationTokenSource? _cancelamento;

    /// <summary>
    /// Cria o acompanhamento da importação sobre os controles da aba.
    /// </summary>
    /// <param name="barra">Mostra o andamento.</param>
    /// <param name="status">Recebe a fase atual e o resultado.</param>
    /// <param name="cancelar">Botão habilitado só durante a importação.</param>
    /// <param name="bloqueados">Controles desabilitados durante a importação.</param>
    public ImportacaoDeTickers(ProgressBar barra, Label status, Button cancelar, params Control[] bloqueados)
    {
        _barra = barra;
        _status = status;
        _cancelar = cancelar;
        _bloqueados = bloqueados;
    }

    public bool EmAndamento => _cancelamento is not null;

    /// <summary>
    /// Uso: importa todos os ativos do tipo informado e, ao final, exibe o resumo (inseridos, atualizados e
    /// tickers com erro) ou a falha. Quem chama deve conferir antes <see cref="EmAndamento"/>.
    /// Parâmetros: fonte, tipo.
    /// </summary>
    /// <param name="fonte">De onde importar.</param>
    /// <param name="tipo">Um dos tipos atendidos pela fonte.</param>
    public async Task ExecutarAsync(IFonteDeTickers fonte, Tipo_Ativo_Model tipo)
    {
        var cancelamento = new CancellationTokenSource();
        _cancelamento = cancelamento;
        DefinirEmExecucao(true);

        try
        {
            // A fonte pode precisar de algo do usuário (ex.: um arquivo); se ele desistir, nada é feito.
            if (!fonte.Preparar(_barra.FindForm()))
                return;

            var importador = new ImportadorDeTickers(fonte);

            // Progress<T> criado na thread da tela: as atualizações chegam já na thread correta.
            var progresso = new Progress<ProgressoImportacao>(AtualizarProgresso);

            var resumo = await importador.ImportarAsync(tipo, progresso, cancelamento.Token);

            _status.Text = resumo.Cancelada ? "Importação cancelada." : "Importação concluída.";
            MessageBox.Show(resumo.ParaTexto(), "Importação de tickers", MessageBoxButtons.OK,
                resumo.Erros.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            // Falha ao ler a lista de ativos (rede, bloqueio, arquivo ilegível etc.): nada foi importado.
            _status.Text = "Falha na importação.";
            MessageBox.Show($"Não foi possível importar:\n{ex.Message}", "Importação de tickers",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            cancelamento.Dispose();
            _cancelamento = null;
            DefinirEmExecucao(false);
        }
    }

    /// <summary>Solicita o cancelamento. O que já foi importado permanece salvo.</summary>
    public void Cancelar()
    {
        if (_cancelamento is null)
            return;

        _cancelar.Enabled = false;
        _status.Text = "Cancelando...";
        _cancelamento.Cancel();
    }

    /// <summary>
    /// Atualiza a barra de progresso e o status. Enquanto o total é desconhecido (lendo a lista),
    /// a barra fica em modo indeterminado.
    /// </summary>
    private void AtualizarProgresso(ProgressoImportacao progresso)
    {
        // Atualizações atrasadas que cheguem depois do fim da importação são ignoradas.
        if (_cancelamento is null)
            return;

        if (progresso.Total > 0)
        {
            _barra.Style = ProgressBarStyle.Continuous;
            _barra.Maximum = progresso.Total;
            _barra.Value = Math.Min(progresso.Atual, progresso.Total);
            _status.Text = $"{progresso.Fase} ({progresso.Atual}/{progresso.Total})";
        }
        else
        {
            _barra.Style = ProgressBarStyle.Marquee;
            _status.Text = progresso.Fase;
        }
    }

    /// <summary>
    /// Durante a importação, os controles de importar ficam desabilitados e o Cancelar habilitado; depois, o inverso.
    /// </summary>
    private void DefinirEmExecucao(bool emExecucao)
    {
        foreach (var controle in _bloqueados)
            controle.Enabled = !emExecucao;
        _cancelar.Enabled = emExecucao;

        if (emExecucao)
        {
            _barra.Style = ProgressBarStyle.Marquee;
        }
        else
        {
            _barra.Style = ProgressBarStyle.Continuous;
            _barra.Value = 0;
        }
    }
}
