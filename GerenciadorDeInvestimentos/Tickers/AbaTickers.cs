using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.Configuracao;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Exportacao;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;

namespace GerenciadorDeInvestimentos.Tickers;

/// <summary>
/// Aba "Tickers": fonte e importação, grid, filtros, campos exibidos e configuração salva.
/// Os controles são criados no designer; nada é lido do banco antes de <see cref="Carregar"/>.
/// </summary>
public partial class AbaTickers : UserControl
{
    private readonly GridDeTickers _grid;
    private readonly SalvamentoDeConfiguracaoTickers _salvamento;
    private readonly ImportacaoDeTickers _importacao;

    /// <summary>
    /// Os tipos de ativo visíveis, na ordem de criação: alimentam o filtro, os botões de importação e o cadastro.
    /// </summary>
    private List<Tipo_Ativo_Model> _tipos = new();

    /// <summary>
    /// Todos os tickers lidos do banco (antes de filtro e ordenação).
    /// </summary>
    private List<Ticker_Model> _tickersCarregados = new();

    /// <summary>
    /// Valor de Tipo/Setor desejado no filtro (<c>null</c> = Tudo; vazio = Sem informação).
    /// Guardado à parte porque a lista de opções só existe depois que os tickers são lidos do banco.
    /// </summary>
    private string? _filtroTipoSetor;

    /// <summary>
    /// Indica que a lista de opções do filtro de Tipo/Setor está sendo refeita pelo código,
    /// para o evento de seleção não tratar isso como uma escolha do usuário.
    /// </summary>
    private bool _refazendoOpcoesTipoSetor;

    /// <summary>
    /// Cria os controles e as classes de apoio, sem ler banco nem configuração.
    /// </summary>
    public AbaTickers()
    {
        InitializeComponent();
        _grid = new GridDeTickers(Tickers_DataGridView);
        _salvamento = new SalvamentoDeConfiguracaoTickers(ConstruirConfiguracao, texto => Tickers_Status_Label.Text = texto);
        _importacao = new ImportacaoDeTickers(
            Tickers_Progresso_ProgressBar, Tickers_Status_Label, Tickers_Cancelar_Btn,
            Tickers_Importar_Flow, Tickers_AdicionarManual_Btn, Tickers_Fonte_ComboBox);
        Disposed += (_, _) => _salvamento.Dispose();
    }

    /// <summary>Fonte escolhida na lista; a padrão enquanto a lista não foi preenchida.</summary>
    private IFonteDeTickers FonteEscolhida =>
        Tickers_Fonte_ComboBox.SelectedItem as IFonteDeTickers ?? CatalogoDeFontes.Padrao;

    private int? TipoFiltrado => (Tickers_FiltroTipo_ComboBox.SelectedItem as OpcaoFiltroTipo)?.Tipo;

    private string? TipoSetorFiltrado => (Tickers_FiltroTipoSetor_ComboBox.SelectedItem as OpcaoFiltroTipoSetor)?.Valor;

    /// <summary>
    /// Aplica a configuração salva (colunas, ordenação, filtros e fonte) e lê os tickers do banco.
    /// </summary>
    public void Carregar()
    {
        var configuracao = _salvamento.Carregar();
        LerTipos();
        ConfigurarFontes(configuracao.Fonte);
        _grid.Aplicar(configuracao);
        ConfigurarFiltroDeTipo(configuracao.FiltroTipo);
        _filtroTipoSetor = configuracao.FiltroTipoSetor;
        ListaDeCamposDeTickers.Preencher(Tickers_Campos_TreeView, _grid.Contem);
        CarregarDados(exibirTotalNoStatus: true);

        // A partir daqui, alterações feitas pelo usuário passam a ser salvas na configuração.
        _salvamento.Ativo = true;
    }

    /// <summary>
    /// Chamado ao entrar na aba: os tipos de ativo (nomes e ocultos) e os tickers podem ter mudado em outra aba.
    /// Refaz o filtro de tipo e os botões de importação e relê os tickers; o que o usuário escolheu é mantido
    /// quando ainda existe. Não faz nada durante uma importação.
    /// </summary>
    public void Recarregar()
    {
        if (_importacao.EmAndamento)
            return;

        var gravando = _salvamento.Ativo;
        var filtro = TipoFiltrado;

        // A lista de opções é refeita pelo código: nada disso deve ser gravado como escolha do usuário.
        _salvamento.Ativo = false;
        try
        {
            LerTipos();
            ConfigurarFiltroDeTipo(filtro);
            AtualizarBotoesDeImportacao();
            CarregarDados();
        }
        finally
        {
            _salvamento.Ativo = gravando;
        }

        // O tipo filtrado pode ter sido ocultado: a aba volta a "Tudo", e isso passa a valer na configuração.
        if (gravando && TipoFiltrado != filtro)
            _salvamento.SalvarAgora();
    }

    /// <summary>
    /// Lê os tipos de ativo visíveis. Em caso de falha, a lista fica vazia e o motivo vai para o status.
    /// </summary>
    private void LerTipos()
    {
        try
        {
            _tipos = CadastroDeTipoAtivo.ListarVisiveis();
        }
        catch (Exception ex)
        {
            _tipos = new List<Tipo_Ativo_Model>();
            Tickers_Status_Label.Text = $"Não foi possível carregar os tipos de ativo: {ex.Message}";
        }
    }

    /// <summary>
    /// Chamado ao fechar o formulário: grava o que estiver pendente e cancela a importação em andamento.
    /// </summary>
    public void Encerrar()
    {
        _salvamento.SalvarPendente();
        _importacao.Cancelar();
    }

    #region Configuração

    /// <summary>
    /// Monta a configuração a partir do estado atual da aba: colunas de indicadores, ordenação, filtros e fonte.
    /// </summary>
    private ConfiguracaoTickers ConstruirConfiguracao() => new()
    {
        Colunas = _grid.ColunasConfiguradas(),
        OrdenarPor = _grid.OrdenarPor,
        OrdemCrescente = _grid.OrdemCrescente,
        FiltroTipo = TipoFiltrado,
        FiltroTipoSetor = TipoSetorFiltrado,
        Fonte = FonteEscolhida.Codigo
    };

    /// <summary>
    /// Clique em "Restaurar padrão": volta às colunas iniciais, à ordenação crescente por ticker, aos filtros
    /// "Tudo" e à primeira fonte, atualiza o grid e a lista de campos e grava a configuração restaurada.
    /// O texto digitado na busca é mantido.
    /// </summary>
    /// <param name="sender">Botão "Restaurar padrão".</param>
    /// <param name="e">Dados do evento.</param>
    private void Tickers_RestaurarPadrao_Btn_Click(object? sender, EventArgs e)
    {
        var padrao = ConfiguracaoTickers.Padrao();

        // Suspende a gravação enquanto os controles são refeitos, para gravar uma única vez no final.
        _salvamento.Ativo = false;
        try
        {
            // Durante uma importação a lista está bloqueada e a fonte em uso não é trocada.
            if (!_importacao.EmAndamento)
                ConfigurarFontes(padrao.Fonte);
            _grid.Aplicar(padrao);
            _filtroTipoSetor = padrao.FiltroTipoSetor;
            ConfigurarFiltroDeTipo(padrao.FiltroTipo);
            AtualizarOpcoesDeTipoSetor();
            ListaDeCamposDeTickers.Preencher(Tickers_Campos_TreeView, _grid.Contem);
            AtualizarGrid();
        }
        finally
        {
            _salvamento.Ativo = true;
        }

        _salvamento.SalvarAgora();
    }

    #endregion

    #region Grid e campos

    // O designer já liga estes dois eventos antes de o construtor criar o salvamento.
    private void Tickers_DataGridView_ColumnDisplayIndexChanged(object? sender, DataGridViewColumnEventArgs e) =>
        _salvamento?.Agendar();

    private void Tickers_DataGridView_ColumnWidthChanged(object? sender, DataGridViewColumnEventArgs e) =>
        _salvamento?.Agendar();

    /// <summary>
    /// Acontece sempre que o grid recebe uma nova lista (carga, busca ou filtro): o botão "Exportar Excel"
    /// só fica habilitado quando há linhas.
    /// </summary>
    private void Tickers_DataGridView_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        Tickers_ExportarExcel_Btn.Enabled = Tickers_DataGridView.RowCount > 0;
        _grid?.AtualizarSetaOrdenacao();
    }

    /// <summary>
    /// Clique no cabeçalho de uma coluna: ordena por ela; clicar de novo na mesma coluna inverte o sentido.
    /// </summary>
    private void Tickers_DataGridView_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        _grid.AlternarOrdenacao(e.ColumnIndex);
        AtualizarGrid();
        _salvamento.SalvarAgora();
    }

    /// <summary>
    /// Marcação feita pelo usuário na lista de campos: acrescenta ou remove as colunas e grava uma única vez.
    /// Alterações feitas pelo próprio código (ação "Unknown") são ignoradas, evitando laços.
    /// </summary>
    private void Tickers_Campos_TreeView_AfterCheck(object? sender, TreeViewEventArgs e)
    {
        if (e.Action == TreeViewAction.Unknown || e.Node is null)
            return;

        ListaDeCamposDeTickers.AplicarMarcacao(e.Node, AplicarSelecaoColuna);
        _salvamento.SalvarAgora();
    }

    private void AplicarSelecaoColuna(ColunaTicker campo, bool exibir)
    {
        if (exibir)
            _grid.Adicionar(campo);
        else if (_grid.Remover(campo.Propriedade))
            AtualizarGrid();
    }

    /// <summary>
    /// Exporta o que está no grid (colunas escolhidas, busca, filtros e ordenação).
    /// </summary>
    private void Tickers_ExportarExcel_Btn_Click(object? sender, EventArgs e) =>
        DialogoDeExportacao.Exportar(this, "Tickers",
            caminho => GridParaExcel.Exportar(Tickers_DataGridView, caminho, "Tickers"));

    #endregion

    #region Filtros e dados

    /// <summary>
    /// Preenche o filtro de tipo com "Tudo" e os tipos visíveis, selecionando a opção informada
    /// (<c>null</c>, ou um tipo que não está na lista, seleciona "Tudo").
    /// </summary>
    /// <param name="tipoSelecionado">Id do tipo a selecionar.</param>
    private void ConfigurarFiltroDeTipo(int? tipoSelecionado)
    {
        var opcoes = FiltroDeTickers.OpcoesDeTipo(_tipos);
        Tickers_FiltroTipo_ComboBox.DisplayMember = nameof(OpcaoFiltroTipo.Texto);
        Tickers_FiltroTipo_ComboBox.DataSource = opcoes;
        Tickers_FiltroTipo_ComboBox.SelectedIndex = Math.Max(0, opcoes.FindIndex(o => o.Tipo == tipoSelecionado));
    }

    /// <summary>
    /// Refaz a lista do filtro de Tipo/Setor para o tipo filtrado. Mantém a seleção atual quando ela ainda
    /// existe; caso contrário, seleciona "Tudo". Não aplica o filtro nem grava a configuração.
    /// </summary>
    private void AtualizarOpcoesDeTipoSetor()
    {
        var opcoes = FiltroDeTickers.OpcoesDeTipoSetor(_tickersCarregados, TipoFiltrado);

        _refazendoOpcoesTipoSetor = true;
        try
        {
            Tickers_FiltroTipoSetor_ComboBox.DataSource = opcoes;
            Tickers_FiltroTipoSetor_ComboBox.DisplayMember = nameof(OpcaoFiltroTipoSetor.Texto);
            var indice = opcoes.FindIndex(o => string.Equals(o.Valor, _filtroTipoSetor, StringComparison.OrdinalIgnoreCase));
            Tickers_FiltroTipoSetor_ComboBox.SelectedIndex = Math.Max(0, indice);
        }
        finally
        {
            _refazendoOpcoesTipoSetor = false;
        }

        // O valor desejado passa a ser o que realmente ficou selecionado.
        _filtroTipoSetor = TipoSetorFiltrado;
    }

    /// <summary>Reaplica o filtro e a ordenação aos tickers carregados.</summary>
    private void AtualizarGrid() =>
        _grid.Exibir(FiltroDeTickers.Filtrar(
            _tickersCarregados, TipoFiltrado, TipoSetorFiltrado, Tickers_Filtro_TextBox.Text.Trim()));

    /// <summary>
    /// Reaplica o filtro e informa no status quantos tickers estão sendo exibidos
    /// (exceto durante uma importação, que usa o status para o andamento).
    /// </summary>
    private void AplicarFiltro()
    {
        AtualizarGrid();

        if (!_importacao.EmAndamento)
            Tickers_Status_Label.Text = $"{Tickers_DataGridView.RowCount} de {_tickersCarregados.Count} tickers";
    }

    private void Tickers_Filtro_TextBox_TextChanged(object? sender, EventArgs e) => AplicarFiltro();

    private void Tickers_FiltroTipo_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // As opções de Tipo/Setor dependem do tipo escolhido; se o valor selecionado deixar de existir, volta para "Tudo".
        AtualizarOpcoesDeTipoSetor();
        AplicarFiltro();
        _salvamento.SalvarAgora();
    }

    private void Tickers_FiltroTipoSetor_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_refazendoOpcoesTipoSetor)
            return;

        _filtroTipoSetor = TipoSetorFiltrado;
        AplicarFiltro();
        _salvamento.SalvarAgora();
    }

    /// <summary>
    /// Lê todos os tickers do banco e atualiza o grid. Em caso de falha (ex.: banco ainda sem a tabela),
    /// o grid permanece como está e o motivo é exibido no status.
    /// </summary>
    /// <param name="exibirTotalNoStatus">Se verdadeiro, mostra no status quantos tickers foram carregados.</param>
    private void CarregarDados(bool exibirTotalNoStatus = false)
    {
        try
        {
            using var context = new GerenciadorDeInvestimentos_DBContext();
            _tickersCarregados = context.Ticker_Model.AsNoTracking().Include(t => t.TipoAtivo).ToList();
            AtualizarOpcoesDeTipoSetor();
            AtualizarGrid();

            if (exibirTotalNoStatus)
                Tickers_Status_Label.Text = $"{_tickersCarregados.Count} tickers carregados";
        }
        catch (Exception ex)
        {
            Tickers_Status_Label.Text = $"Não foi possível carregar os tickers: {ex.Message}";
        }
    }

    #endregion

    #region Fonte

    /// <summary>
    /// Preenche a lista de fontes e seleciona a informada.
    /// </summary>
    /// <param name="codigo">Código da fonte; um código desconhecido seleciona a primeira.</param>
    private void ConfigurarFontes(string codigo)
    {
        var fontes = CatalogoDeFontes.Todas.ToList();
        Tickers_Fonte_ComboBox.DisplayMember = nameof(IFonteDeTickers.Nome);
        Tickers_Fonte_ComboBox.DataSource = fontes;
        Tickers_Fonte_ComboBox.SelectedIndex = Math.Max(0, fontes.FindIndex(f => f.Codigo == codigo));
        AtualizarBotoesDeImportacao();
    }

    /// <summary>
    /// Refaz os botões de importação: um "Importar {tipo}" para cada tipo visível que a fonte escolhida atende.
    /// </summary>
    private void AtualizarBotoesDeImportacao()
    {
        foreach (var antigo in Tickers_Importar_Flow.Controls.Cast<Control>().ToList())
        {
            Tickers_Importar_Flow.Controls.Remove(antigo);
            antigo.Dispose();
        }

        foreach (var tipo in _tipos.Where(t => FonteEscolhida.TiposAtendidos.Contains(t.Id)))
        {
            var botao = new Button
            {
                Text = $"Importar {tipo.Nome}",
                Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(184, 38),
                UseVisualStyleBackColor = true
            };
            botao.Click += async (_, _) => await ImportarAsync(tipo);
            Tickers_Importar_Flow.Controls.Add(botao);
        }
    }

    /// <summary>
    /// Troca de fonte: ajusta os botões de importação e grava a escolha.
    /// </summary>
    /// <param name="sender">Lista de fontes.</param>
    /// <param name="e">Dados do evento.</param>
    private void Tickers_Fonte_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_importacao.EmAndamento)
            return;

        AtualizarBotoesDeImportacao();
        _salvamento.SalvarAgora();
    }

    #endregion

    #region Cadastro manual

    /// <summary>
    /// Abre a janela que consulta o ticker na fonte escolhida (ou, se ele não existir lá, recebe os dados digitados),
    /// grava o resultado e recarrega o grid.
    /// </summary>
    /// <param name="sender">Botão "Adicionar manualmente".</param>
    /// <param name="e">Dados do evento.</param>
    private void Tickers_AdicionarManual_Btn_Click(object? sender, EventArgs e)
    {
        if (_tipos.Count == 0)
        {
            MessageBox.Show(this, "Não há tipo de ativo disponível. Reexiba ou crie um na aba Configurações.");
            return;
        }

        var fonte = FonteEscolhida;
        using var janela = new Frm_TickerManual(fonte, _tipos);
        if (janela.ShowDialog(this) != DialogResult.OK || janela.Ticker is null)
            return;

        var primeiraVisivel = Tickers_DataGridView.FirstDisplayedScrollingRowIndex;
        if (janela.VeioDaFonte)
            Gravar(janela.Ticker, ticker => ConfirmarAtualizacaoPelaFonte(ticker, fonte), fonte);
        else
            Gravar(janela.Ticker, ConfirmarSubstituicao);
        VoltarPara(janela.Ticker.Ticker, primeiraVisivel);
    }

    /// <summary>
    /// Pergunta se um ticker que já existe deve receber os dados lidos da fonte.
    /// </summary>
    /// <param name="ticker">Código do ticker.</param>
    /// <param name="fonte">Fonte consultada.</param>
    /// <returns>Verdadeiro se o usuário confirmou.</returns>
    private bool ConfirmarAtualizacaoPelaFonte(string ticker, IFonteDeTickers fonte) =>
        MessageBox.Show(this,
            $"O ticker {ticker} já existe. Atualizar com os dados de {fonte.Nome}?",
            "Adicionar manualmente", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Duplo clique numa linha: abre a janela preenchida para atualizar o ticker.</summary>
    private void Tickers_DataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        // Ignora o cabeçalho; durante a importação o cadastro manual fica bloqueado, como o botão.
        if (e.RowIndex < 0 || _importacao.EmAndamento
            || Tickers_DataGridView.Rows[e.RowIndex].DataBoundItem is not Ticker_Model ticker)
            return;

        using var janela = new Frm_TickerManual(ticker, _tipos);
        if (janela.ShowDialog(this) != DialogResult.OK || janela.Ticker is null)
            return;

        // Abrir pela linha já é a intenção de substituir: não há o que confirmar.
        var primeiraVisivel = Tickers_DataGridView.FirstDisplayedScrollingRowIndex;
        Gravar(janela.Ticker, _ => true);
        VoltarPara(janela.Ticker.Ticker, primeiraVisivel);
    }

    /// <summary>
    /// Grava o ticker digitado ou consultado, recarrega o grid e informa o resultado no status.
    /// </summary>
    /// <param name="ticker">Ticker a gravar.</param>
    /// <param name="confirmarSubstituicao">Decide se um ticker que já existe deve ser substituído.</param>
    /// <param name="fonte">Fonte em que foi consultado; <c>null</c> quando foi digitado.</param>
    private void Gravar(Ticker_Model ticker, Func<string, bool> confirmarSubstituicao, IFonteDeTickers? fonte = null)
    {
        var (gravou, mensagem) = GravacaoManualDeTicker.Gravar(ticker, confirmarSubstituicao, fonte);
        if (gravou)
            CarregarDados();
        if (mensagem is not null)
            Tickers_Status_Label.Text = mensagem;
    }

    /// <summary>Depois de recarregar, devolve a rolagem e seleciona o ticker editado, se ainda estiver na lista.</summary>
    private void VoltarPara(string codigo, int primeiraVisivel)
    {
        if (primeiraVisivel >= 0 && primeiraVisivel < Tickers_DataGridView.RowCount)
            Tickers_DataGridView.FirstDisplayedScrollingRowIndex = primeiraVisivel;

        var linha = Tickers_DataGridView.Rows.Cast<DataGridViewRow>().FirstOrDefault(r =>
            r.DataBoundItem is Ticker_Model t && t.Ticker.Equals(codigo, StringComparison.OrdinalIgnoreCase));
        if (linha is not null)
            Tickers_DataGridView.CurrentCell = linha.Cells[nameof(Ticker_Model.Ticker)];
    }

    private bool ConfirmarSubstituicao(string ticker) =>
        MessageBox.Show(this,
            $"O ticker {ticker} já existe. Substituir os dados informados?\n(Campos em branco ou em 0,00 mantêm o valor atual.)",
            "Adicionar manualmente", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    #endregion

    #region Importação

    private void Tickers_Cancelar_Btn_Click(object? sender, EventArgs e) => _importacao.Cancelar();

    /// <summary>Importa da fonte escolhida o tipo informado e relê os tickers.</summary>
    /// <param name="tipo">Um dos tipos que a fonte atende.</param>
    private async Task ImportarAsync(Tipo_Ativo_Model tipo)
    {
        // Evita iniciar uma segunda importação enquanto outra está rodando.
        if (_importacao.EmAndamento)
            return;

        await _importacao.ExecutarAsync(FonteEscolhida, tipo);
        CarregarDados();
    }

    #endregion
}
