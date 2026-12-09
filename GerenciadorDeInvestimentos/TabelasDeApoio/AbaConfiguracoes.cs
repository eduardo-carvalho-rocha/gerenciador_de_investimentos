namespace GerenciadorDeInvestimentos.TabelasDeApoio;

/// <summary>
/// Aba "Configurações": à esquerda, o menu das tabelas que o usuário mantém; à direita, a tabela escolhida.
/// Os controles são criados no designer; nada é lido do banco antes de <see cref="Carregar"/>.
/// Uma tabela nova ganha um item no menu, um <see cref="PainelDeCadastroSimples"/> e uma classe que implementa
/// <see cref="ICadastroSimples"/>.
/// </summary>
public partial class AbaConfiguracoes : UserControl
{
    /// <summary>
    /// Os painéis, na mesma ordem dos itens do menu.
    /// </summary>
    private readonly PainelDeCadastroSimples[] _paineis;

    /// <summary>
    /// Monta os controles da aba e liga cada painel à sua tabela.
    /// </summary>
    public AbaConfiguracoes()
    {
        InitializeComponent();

        Configuracoes_Corretoras_Painel.Configurar(new CadastroSimplesDeCorretora());
        Configuracoes_TiposDeAtivo_Painel.Configurar(new CadastroSimplesDeTipoAtivo());
        Configuracoes_Custos_Painel.Configurar(new CadastroSimplesDeCusto());
        _paineis = [Configuracoes_Corretoras_Painel, Configuracoes_TiposDeAtivo_Painel, Configuracoes_Custos_Painel];
    }

    /// <summary>
    /// Lê as tabelas do banco e deixa o primeiro item do menu ("Corretora") selecionado.
    /// </summary>
    public void Carregar()
    {
        foreach (var painel in _paineis)
            painel.Carregar();

        Configuracoes_Menu_ListBox.SelectedIndex = 0;
    }

    /// <summary>
    /// Mostra só o painel da tabela escolhida no menu.
    /// </summary>
    /// <param name="sender">O menu.</param>
    /// <param name="e">Dados do evento.</param>
    private void Configuracoes_Menu_ListBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        for (var i = 0; i < _paineis.Length; i++)
            _paineis[i].Visible = i == Configuracoes_Menu_ListBox.SelectedIndex;
    }
}
