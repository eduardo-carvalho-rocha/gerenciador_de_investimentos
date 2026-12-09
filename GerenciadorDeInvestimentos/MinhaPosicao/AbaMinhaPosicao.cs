using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.Configuracao;
using GerenciadorDeInvestimentos.Exportacao;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;
using GerenciadorDeInvestimentos.Tickers;

namespace GerenciadorDeInvestimentos.MinhaPosicao;

/// <summary>
/// Aba "Minha posição": cadastro, consulta e exportação das posições da carteira.
/// Os controles são criados no designer; nada é lido do banco antes de <see cref="Carregar"/>.
/// </summary>
public partial class AbaMinhaPosicao : UserControl
{
    /// <summary>Todas as posições lidas do banco (antes de filtro e ordenação).</summary>
    private List<LinhaDePosicao> _linhas = [];

    /// <summary>Coluna da ordenação (propriedade de <see cref="LinhaDePosicao"/>); <c>null</c> = ordem do banco.</summary>
    private string? _ordenarPor;

    private bool _ordemCrescente = true;

    /// <summary>Verdadeiro enquanto os filtros são preenchidos pelo código (ignora os eventos).</summary>
    private bool _preenchendo = true;

    public AbaMinhaPosicao()
    {
        InitializeComponent();
        MinhaPosicao_DataGridView.AutoGenerateColumns = false;
    }

    /// <summary>
    /// Prepara o filtro de tipo e lê as posições do banco.
    /// </summary>
    public void Carregar()
    {
        Filtro_Tipo_ComboBox.DisplayMember = nameof(OpcaoFiltroTipo.Texto);

        Recarregar();
    }

    /// <summary>
    /// Refaz o filtro de tipo com os tipos visíveis, mantendo o que estava escolhido quando ainda existe.
    /// </summary>
    /// <param name="tipos">Tipos visíveis, na ordem de criação.</param>
    private void AtualizarTipos(List<Tipo_Ativo_Model> tipos)
    {
        var filtro = TipoFiltrado;

        var opcoes = FiltroDeTickers.OpcoesDeTipo(tipos);
        Filtro_Tipo_ComboBox.DataSource = opcoes;
        Filtro_Tipo_ComboBox.SelectedIndex = Math.Max(0, opcoes.FindIndex(o => o.Tipo == filtro));
    }

    /// <summary>
    /// Relê o banco, mantendo filtros e ordenação: nomes e setores podem ter mudado na aba Tickers.
    /// </summary>
    public void Recarregar()
    {
        try
        {
            _linhas = CadastroDePosicao.Listar();
            AtualizarTipos(CadastroDeTipoAtivo.ListarVisiveis());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao ler as posições: {ex.Message}");
            return;
        }

        AtualizarOpcoesDeTipoSetor();
        Exibir();
    }

    #region Filtros, ordenação e exportação

    private int? TipoFiltrado => (Filtro_Tipo_ComboBox.SelectedItem as OpcaoFiltroTipo)?.Tipo;

    private string? TipoSetorFiltrado => (Filtro_TipoSetor_ComboBox.SelectedItem as OpcaoFiltroTipoSetor)?.Valor;

    /// <summary>
    /// Refaz as opções de Tipo/Setor com o que existe na carteira para o tipo filtrado, mantendo a seleção
    /// quando ela ainda existe.
    /// </summary>
    private void AtualizarOpcoesDeTipoSetor()
    {
        var selecionado = TipoSetorFiltrado;
        var opcoes = FiltroDeTickers.OpcoesDeTipoSetor(_linhas.Select(l => l.Ativo).ToList(), TipoFiltrado);

        _preenchendo = true;
        Filtro_TipoSetor_ComboBox.DisplayMember = nameof(OpcaoFiltroTipoSetor.Texto);
        Filtro_TipoSetor_ComboBox.DataSource = opcoes;
        Filtro_TipoSetor_ComboBox.SelectedIndex = Math.Max(0,
            opcoes.FindIndex(o => string.Equals(o.Valor, selecionado, StringComparison.OrdinalIgnoreCase)));
        _preenchendo = false;
    }

    /// <summary>Mostra as posições filtradas e ordenadas, numerando as linhas.</summary>
    private void Exibir()
    {
        var filtradas = FiltroEOrdemDePosicoes.Filtrar(
            _linhas, TipoFiltrado, TipoSetorFiltrado, Filtro_TextBox.Text.Trim());
        var exibidas = FiltroEOrdemDePosicoes.Ordenar(filtradas, _ordenarPor, _ordemCrescente);
        for (var i = 0; i < exibidas.Count; i++)
            exibidas[i].Numero = i + 1;

        MinhaPosicao_DataGridView.DataSource = exibidas;
        MinhaPosicao_DataGridView.ClearSelection();
        Exportar_Btn.Enabled = exibidas.Count > 0;

        foreach (DataGridViewColumn coluna in MinhaPosicao_DataGridView.Columns)
        {
            if (coluna.SortMode == DataGridViewColumnSortMode.Programmatic)
            {
                coluna.HeaderCell.SortGlyphDirection = coluna.DataPropertyName != _ordenarPor ? SortOrder.None
                    : _ordemCrescente ? SortOrder.Ascending : SortOrder.Descending;
            }
        }
    }

    /// <summary>Clique no cabeçalho: ordena pela coluna; clicar de novo inverte o sentido.</summary>
    private void MinhaPosicao_DataGridView_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        var coluna = MinhaPosicao_DataGridView.Columns[e.ColumnIndex];
        if (coluna.SortMode != DataGridViewColumnSortMode.Programmatic)
            return;

        _ordemCrescente = coluna.DataPropertyName != _ordenarPor || !_ordemCrescente;
        _ordenarPor = coluna.DataPropertyName;
        Exibir();
    }

    private void Filtro_TextBox_TextChanged(object? sender, EventArgs e) => Exibir();

    private void Filtro_Tipo_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        AtualizarOpcoesDeTipoSetor();
        Exibir();
    }

    private void Filtro_TipoSetor_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_preenchendo)
            Exibir();
    }

    /// <summary>Exporta o que está na tabela (filtros e ordenação aplicados).</summary>
    private void Exportar_Btn_Click(object? sender, EventArgs e) =>
        DialogoDeExportacao.Exportar(this, "Minha_posicao",
            caminho => GridParaExcel.Exportar(MinhaPosicao_DataGridView, caminho, "Minha posição"));

    #endregion

    private void MinhaPosicao_DataGridView_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || MinhaPosicao_DataGridView.Columns[e.ColumnIndex] != btnExcluir)
            return;

        var linha = (LinhaDePosicao)MinhaPosicao_DataGridView.Rows[e.RowIndex].DataBoundItem!;
        try
        {
            CadastroDePosicao.Excluir(linha.Posicao);
        }
        catch (Exception)
        {
            MessageBox.Show("Ocorreu um erro ao excluir");
            return;
        }

        // Adiado: o grid não pode ser repopulado durante o próprio evento de clique.
        BeginInvoke(Recarregar);
    }

    /// <summary>
    /// Dois cliques numa posição abrem a janela para corrigir o preço médio e a quantidade.
    /// </summary>
    /// <param name="sender">O grid.</param>
    /// <param name="e">Célula clicada; o cabeçalho (linha -1) e a lixeira são ignorados.</param>
    private void MinhaPosicao_DataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || MinhaPosicao_DataGridView.Columns[e.ColumnIndex] == btnExcluir
            || MinhaPosicao_DataGridView.Rows[e.RowIndex].DataBoundItem is not LinhaDePosicao linha)
            return;

        using var janela = new Frm_EditarPosicao(linha.Posicao);
        if (janela.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            if (!CadastroDePosicao.Atualizar(linha.Posicao.Id, janela.PrecoMedio, janela.Quantidade))
                MessageBox.Show(this, "A posição não existe mais.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Erro ao salvar no banco: {ex.Message}");
            return;
        }

        // Adiado: o grid não pode ser repopulado durante o próprio evento de clique.
        BeginInvoke(Recarregar);
    }

    private void MinhaPosicao_Btn_Click(object? sender, EventArgs e) => Cadastrar();

    /// <summary>
    /// Valida os campos e grava a posição digitada. Um código ainda não cadastrado abre antes o cadastro do ticker;
    /// desistir dele desiste também da posição.
    /// </summary>
    private void Cadastrar()
    {
        var codigo = MinhaPosicao_Ativo_TextBox.Text.Trim().ToUpperInvariant();

        if (codigo.Length < 5)
        {
            MessageBox.Show("Um ativo deve ter ao menos 5 caracteres (ex: PETR4)");
            return;
        }

        if (!decimal.TryParse(MinhaPosicao_Preco_textBox.Text, out var precoInformado) || precoInformado <= 0)
        {
            MessageBox.Show("Por favor, insira um preço válido.");
            return;
        }

        if (!int.TryParse(MinhaPosicao_Qtd_TextBox.Text, out var qtd))
        {
            MessageBox.Show("Por favor, insira uma quantidade válida.");
            return;
        }

        Ticker_Model? ticker;
        try
        {
            ticker = CadastroDePosicao.BuscarTicker(codigo) ?? CadastrarTicker(codigo);
            if (ticker is null)
                return;

            CadastroDePosicao.Gravar(ticker.Id, precoInformado, qtd);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao salvar no banco: {ex.Message}");
            return;
        }

        if (ticker.TipoAtivo is { Oculto: true } oculto)
            MessageBox.Show(this,
                $"A posição de {codigo} foi gravada, mas o tipo de ativo \"{oculto.Nome}\" está oculto: ela fica fora de "
                + "Consolidados e do Rebalanceamento.",
                "Tipo de ativo oculto", MessageBoxButtons.OK, MessageBoxIcon.Information);

        Recarregar();
        LimparCamposEntrada();
    }

    /// <summary>
    /// Abre o cadastro de um ticker que ainda não existe, o mesmo da aba Tickers, consultando a fonte escolhida lá.
    /// </summary>
    /// <param name="codigo">Código digitado na posição; a janela não deixa trocá-lo.</param>
    /// <returns>O ticker gravado, ou <c>null</c> se o usuário desistiu ou não foi possível cadastrar.</returns>
    private Ticker_Model? CadastrarTicker(string codigo)
    {
        if (!CadastroManualDeTicker.CodigoValido(codigo))
        {
            MessageBox.Show(this, $"\"{codigo}\" não é um código de ticker: use só letras e números (ex.: PETR4).");
            return null;
        }

        var tipos = CadastroDeTipoAtivo.ListarVisiveis();
        if (tipos.Count == 0)
        {
            MessageBox.Show(this, "Não há tipo de ativo disponível. Reexiba ou crie um na aba Configurações.");
            return null;
        }

        var fonte = CatalogoDeFontes.Obter(new ConfiguracaoTickersService().Carregar().Fonte) ?? CatalogoDeFontes.Padrao;

        using var janela = new Frm_TickerManual(fonte, tipos, codigo);
        if (janela.ShowDialog(this) != DialogResult.OK || janela.Ticker is null)
            return null;

        var (gravou, mensagem) = GravacaoManualDeTicker.Gravar(
            janela.Ticker, _ => false, janela.VeioDaFonte ? fonte : null);

        if (!gravou && mensagem is not null)
            MessageBox.Show(this, mensagem);

        return CadastroDePosicao.BuscarTicker(codigo);
    }

    /// <summary>
    /// Limpa os campos de texto do cadastro e devolve o foco ao campo Ativo.
    /// </summary>
    private void LimparCamposEntrada()
    {
        MinhaPosicao_Ativo_TextBox.Clear();
        MinhaPosicao_Preco_textBox.Clear();
        MinhaPosicao_Qtd_TextBox.Clear();
        MinhaPosicao_Ativo_TextBox.Focus();
    }

    /// <summary>
    /// ENTER nos campos de cadastro avança para o próximo (Ativo, Preço, Quantidade)
    /// e, no último, executa o cadastro.
    /// </summary>
    private void CamposEntrada_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar != (char)Keys.Enter)
            return;

        // Impede o "beep" do Windows ao apertar Enter no TextBox
        e.Handled = true;

        if (sender == MinhaPosicao_Ativo_TextBox)
            MinhaPosicao_Preco_textBox.Focus();
        else if (sender == MinhaPosicao_Preco_textBox)
            MinhaPosicao_Qtd_TextBox.Focus();
        else if (sender == MinhaPosicao_Qtd_TextBox)
            Cadastrar();
    }
}
