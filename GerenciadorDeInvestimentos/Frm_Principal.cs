using GerenciadorDeInvestimentos.Consolidados;
using GerenciadorDeInvestimentos.MinhaPosicao;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.NotaDeCorretagem;
using GerenciadorDeInvestimentos.Rebalanceamento;
using GerenciadorDeInvestimentos.Tickers;
using System.Globalization;

namespace GerenciadorDeInvestimentos;

/// <summary>
/// Janela principal: só reúne as abas (montadas no designer) e avisa cada uma do que acontece com a janela.
/// </summary>
public partial class Frm_Principal : Form
{
    /// <summary>
    /// Monta as abas, abre em "Tickers" e carrega os dados de cada uma.
    /// </summary>
    public Frm_Principal()
    {
        InitializeComponent();
        Icon = IconeDoPrograma.Obter();

        // "Configurações" vem antes no controle, mas o programa continua abrindo em "Tickers".
        tabControl1.SelectedTab = Tickers_Tab;

        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");

        abaRebalanceamento.Carregar();
        abaTickers.Carregar();
        abaMinhaPosicao.Carregar();
        abaNotaCorretagem.Carregar();
        abaConfiguracoes.Carregar();
        abaConsolidados.Carregar();
    }

    /// <summary>
    /// Recarrega a aba em que o usuário entra (menos "Configurações"): preços, nomes, posições e tipos de
    /// ativo podem ter mudado nas outras.
    /// </summary>
    /// <param name="sender">O controle de abas.</param>
    /// <param name="e">Dados do evento.</param>
    private void TabControl1_SelectedIndexChanged(object? sender, EventArgs e)
    {
        foreach (var controle in tabControl1.SelectedTab?.Controls.Cast<Control>() ?? [])
        {
            if (controle is AbaConsolidados consolidados)
                consolidados.Recarregar();
            else if (controle is AbaRebalanceamento rebalanceamento)
                rebalanceamento.Recarregar();
            else if (controle is AbaTickers tickers)
                tickers.Recarregar();
            else if (controle is AbaMinhaPosicao posicao)
                posicao.Recarregar();
            else if (controle is AbaNotaCorretagem notas)
                notas.Recarregar();
        }
    }

    /// <summary>
    /// Avisa a aba Tickers de que a janela está fechando.
    /// </summary>
    /// <param name="sender">A janela.</param>
    /// <param name="e">Dados do evento.</param>
    private void Frm_Principal_FormClosing(object? sender, FormClosingEventArgs e) => abaTickers.Encerrar();
}
