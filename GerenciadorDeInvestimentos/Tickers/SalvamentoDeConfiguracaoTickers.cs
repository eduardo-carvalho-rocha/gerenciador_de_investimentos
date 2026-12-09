using GerenciadorDeInvestimentos.Configuracao;

namespace GerenciadorDeInvestimentos.Tickers;

/// <summary>
/// Quando gravar a configuração da aba Tickers (basedados\configuracoes.json): na hora, ou depois de uma
/// pausa, para não gravar a cada pixel arrastado.
/// </summary>
internal sealed class SalvamentoDeConfiguracaoTickers : IDisposable
{
    /// <summary>
    /// Intervalo (em milissegundos) que o aplicativo espera, sem novas alterações de largura ou posição de coluna,
    /// antes de gravar a configuração.
    /// </summary>
    private const int AtrasoMs = 500;

    private readonly ConfiguracaoTickersService _servico = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = AtrasoMs };
    private readonly Func<ConfiguracaoTickers> _construir;
    private readonly Action<string> _avisar;

    /// <param name="construir">Monta a configuração a partir do estado atual da tela.</param>
    /// <param name="avisar">Mostra um aviso discreto quando a gravação falha.</param>
    public SalvamentoDeConfiguracaoTickers(Func<ConfiguracaoTickers> construir, Action<string> avisar)
    {
        _construir = construir;
        _avisar = avisar;
        _timer.Tick += (_, _) => SalvarAgora();
    }

    /// <summary>
    /// Falso enquanto os controles são montados pelo código: os eventos disparados nessa hora não geram gravação.
    /// </summary>
    public bool Ativo { get; set; }

    public ConfiguracaoTickers Carregar() => _servico.Carregar();

    /// <summary>
    /// Agenda a gravação para depois do intervalo de espera. Cada nova chamada reinicia a contagem, então uma
    /// sequência de alterações (como arrastar a borda de uma coluna) resulta em uma única gravação.
    /// </summary>
    public void Agendar()
    {
        if (!Ativo)
            return;

        _timer.Stop();
        _timer.Start();
    }

    /// <summary>
    /// Grava a configuração atual, cancelando a gravação agendada (esta já leva o estado mais recente).
    /// Uma falha de gravação (pasta sem permissão, disco cheio...) não interrompe o uso: o erro vira um aviso.
    /// </summary>
    public void SalvarAgora()
    {
        if (!Ativo)
            return;

        _timer.Stop();

        try
        {
            _servico.Salvar(_construir());
        }
        catch (Exception ex)
        {
            _avisar($"Não foi possível salvar a configuração: {ex.Message}");
        }
    }

    /// <summary>Se há gravação agendada (o usuário mexeu nas colunas e fechou em seguida), grava agora.</summary>
    public void SalvarPendente()
    {
        if (_timer.Enabled)
            SalvarAgora();
    }

    public void Dispose() => _timer.Dispose();
}
