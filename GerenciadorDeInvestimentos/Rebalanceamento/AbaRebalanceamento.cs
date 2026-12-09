using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.Configuracao;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.NotaDeCorretagem;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Exportacao;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Tickers;

namespace GerenciadorDeInvestimentos.Rebalanceamento;

/// <summary>
/// Aba de rebalanceamento: recomendações do usuário cruzadas com as posições de "Minha posição" dos tipos de ativo
/// marcados no filtro. O cálculo é sempre por tipo (cada tipo tem os seus recomendados com o mesmo peso e as suas
/// opções); marcar mais de um só exibe os resultados lado a lado. Os controles são criados no designer; nada é lido
/// do banco ou da configuração antes de <see cref="Carregar"/>.
/// </summary>
public partial class AbaRebalanceamento : UserControl
{
    /// <summary>Ids dos tipos marcados no filtro, em ordem; vazia quando não há tipo visível.</summary>
    private List<int> _tipos = [Tipo_Ativo_Model.IdAcao];

    /// <summary>Os tipos marcados no filtro, na mesma ordem de <see cref="_tipos"/>.</summary>
    private List<Tipo_Ativo_Model> _marcados = [];

    /// <summary>Lista suspensa que hospeda a caixa de marcação dos tipos.</summary>
    private readonly ToolStripDropDown _listaDeTipos = new() { AutoClose = true };

    /// <summary>Item da lista suspensa que contém a caixa de marcação.</summary>
    private readonly ToolStripControlHost _hospedeDosTipos;

    /// <summary>Nomes dos tipos marcados, separados por " + ", como aparecem nos textos.</summary>
    private string _tipoNome = string.Empty;

    /// <summary>Verdadeiro enquanto o filtro de tipo é preenchido pelo código (ignora o evento).</summary>
    private bool _preenchendoTipo;

    /// <summary>As opções do tipo que o painel edita (o único marcado; com vários, o primeiro, só para leitura).</summary>
    private ConfiguracaoRebalanceamento _configuracao = new();

    /// <summary>As opções salvas de cada tipo marcado (chave: id do tipo).</summary>
    private readonly Dictionary<int, ConfiguracaoRebalanceamento> _configuracoes = new();

    /// <summary>As posições e recomendações de cada tipo marcado (chave: id do tipo).</summary>
    private readonly Dictionary<int, IReadOnlyList<AtivoRebalanceamento>> _ativosPorTipo = new();

    /// <summary>Verdadeiro quando só um tipo está marcado, o único caso em que as opções podem ser editadas.</summary>
    private bool UmSoTipo => _tipos.Count == 1;

    /// <summary>Último cálculo exibido (é o que vai para o Excel).</summary>
    private ResultadoRebalanceamento? _resultado;

    /// <summary>O cálculo de cada tipo marcado, usado para explicar o ticker clicado.</summary>
    private List<(Tipo_Ativo_Model Tipo, ResultadoRebalanceamento Resultado)> _porTipo = [];

    /// <summary>Código do ticker explicado no rodapé; <c>null</c> se nenhum foi clicado.</summary>
    private string? _tickerDetalhado;

    /// <summary>Verdadeiro enquanto a tabela é remontada (as mudanças de linha não são do usuário).</summary>
    private bool _montandoGrid;

    /// <summary>Verdadeiro enquanto os controles são preenchidos pelo código (ignora os eventos).</summary>
    private bool _preenchendo = true;

    public AbaRebalanceamento()
    {
        InitializeComponent();
        Meta_Numeric.Maximum = ConfiguracaoRebalanceamento.MetaMaxima;

        _hospedeDosTipos = new ToolStripControlHost(Tipo_ListBox)
        {
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        _listaDeTipos.Items.Add(_hospedeDosTipos);

        CabecalhoAgrupado.Aplicar(Grid);
        CabecalhoAgrupado.Agrupar("Sua carteira", PrecoMedio, QtdAtual, Investido);
        CabecalhoAgrupado.Agrupar("Variação", VariacaoPercentual, VariacaoValor, VariacaoTotal);
        CabecalhoAgrupado.Agrupar("Comprar", QtdCompra, ValorCompra);
        CabecalhoAgrupado.Agrupar("Vender", QtdVenda, ValorVenda);
        CabecalhoAgrupado.Agrupar("Após operação", QtdApos, ValorApos, PercentualApos);
    }

    /// <summary>
    /// Refaz o filtro de tipo com os tipos visíveis e marca os preferidos que ainda existem; se nenhum existe mais
    /// (foi ocultado ou excluído), marca Ações ou, na falta dela, o primeiro. Sem nenhum tipo, desabilita a aba.
    /// </summary>
    /// <param name="preferidos">Ids dos tipos a manter marcados; <c>null</c> ou vazia usa o padrão.</param>
    /// <returns>Verdadeiro se os tipos marcados são diferentes dos que estavam antes.</returns>
    private bool AtualizarTipos(IReadOnlyCollection<int>? preferidos)
    {
        List<Tipo_Ativo_Model> tipos;
        try
        {
            tipos = CadastroDeTipoAtivo.ListarVisiveis();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao ler os tipos de ativo: {ex.Message}");
            tipos = new List<Tipo_Ativo_Model>();
        }

        var marcados = tipos.Where(t => preferidos?.Contains(t.Id) == true).ToList();
        if (marcados.Count == 0)
        {
            var padrao = tipos.FirstOrDefault(t => t.Id == Tipo_Ativo_Model.IdAcao) ?? tipos.FirstOrDefault();
            if (padrao is not null)
                marcados.Add(padrao);
        }

        _preenchendoTipo = true;
        try
        {
            Tipo_ListBox.Items.Clear();
            foreach (var tipo in tipos)
                Tipo_ListBox.Items.Add(tipo, marcados.Contains(tipo));

            Tipo_ListBox.Size = new Size(Tipo_Btn.Width, Math.Max(1, Math.Min(8, tipos.Count)) * Tipo_ListBox.ItemHeight + 4);
            _hospedeDosTipos.Size = Tipo_ListBox.Size;
        }
        finally
        {
            _preenchendoTipo = false;
        }

        var anteriores = _tipos;
        DefinirTipos(marcados);

        return !anteriores.SequenceEqual(_tipos);
    }

    /// <summary>
    /// Guarda os tipos marcados, em ordem de id, e atualiza os textos que os citam.
    /// </summary>
    /// <param name="marcados">Os tipos marcados.</param>
    private void DefinirTipos(IReadOnlyCollection<Tipo_Ativo_Model> marcados)
    {
        _marcados = marcados.OrderBy(t => t.Id).ToList();
        _tipos = _marcados.Select(t => t.Id).ToList();
        _tipoNome = string.Join(" + ", _marcados.Select(t => t.Nome));
        TipoDeAtivo_Label.Text = _tipoNome.ToUpper();
        Tipo_Btn.Text = _tipoNome;

        // As opções só valem para um tipo por vez: com vários marcados cada um usa as suas, que ficam só para leitura.
        var haTipo = _tipos.Count > 0;
        Ticker_TextBox.Enabled = Adicionar_Btn.Enabled = Limpar_Linha.Enabled = haTipo;
        Meta_Numeric.Enabled = Valor_Linha.Enabled = UmSoTipo;
        Carteira_Label.Visible = Meta_Numeric.Visible = TipoDeAtivo_Label.Visible = UmSoTipo;
    }

    /// <summary>
    /// Abre a lista de tipos logo abaixo do botão.
    /// </summary>
    /// <param name="sender">O botão do filtro de tipo.</param>
    /// <param name="e">Dados do evento.</param>
    private void Tipo_Btn_Click(object? sender, EventArgs e) =>
        _listaDeTipos.Show(Tipo_Btn, new Point(0, Tipo_Btn.Height));

    /// <summary>
    /// Desenha a seta que indica que o botão abre uma lista.
    /// </summary>
    /// <param name="sender">O botão do filtro de tipo.</param>
    /// <param name="e">Dados do evento de desenho.</param>
    private void Tipo_Btn_Paint(object? sender, PaintEventArgs e) =>
        TextRenderer.DrawText(e.Graphics, "▼", Font, new Rectangle(Tipo_Btn.Width - 20, 0, 18, Tipo_Btn.Height),
            Tipo_Btn.Enabled ? SystemColors.ControlText : SystemColors.GrayText,
            TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);

    /// <summary>
    /// O usuário marcou ou desmarcou um tipo: o último marcado não pode ser desmarcado; nos demais casos grava a
    /// escolha, carrega as opções do novo conjunto de tipos e recalcula.
    /// </summary>
    /// <param name="sender">O filtro de tipo.</param>
    /// <param name="e">Dados do evento; ainda traz o estado antigo do item, e <c>NewValue</c> o novo.</param>
    private void Tipo_ListBox_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (_preenchendoTipo)
            return;

        var marcados = Enumerable.Range(0, Tipo_ListBox.Items.Count)
            .Where(i => i == e.Index ? e.NewValue == CheckState.Checked : Tipo_ListBox.GetItemChecked(i))
            .Select(i => (Tipo_Ativo_Model)Tipo_ListBox.Items[i])
            .ToList();

        if (marcados.Count == 0)
        {
            // Sem nenhum tipo não há o que rebalancear: o último continua marcado.
            e.NewValue = CheckState.Checked;
            return;
        }

        DefinirTipos(marcados);
        SalvarTiposEscolhidos();

        CarregarOpcoes();
        LerAtivos();
    }

    /// <summary>
    /// Grava os tipos marcados para a próxima abertura, avisando o usuário se não for possível.
    /// </summary>
    private void SalvarTiposEscolhidos()
    {
        try
        {
            ConfiguracaoRebalanceamento.SalvarTiposEscolhidos(_tipos);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Não foi possível salvar os tipos escolhidos: {ex.Message}");
        }
    }

    /// <summary>
    /// Nome dos tipos marcados, próprio para nome de arquivo.
    /// </summary>
    /// <returns>O nome sem caracteres inválidos e com "_" no lugar dos espaços.</returns>
    private string NomeParaArquivo() =>
        string.Concat(_tipoNome.Select(c => Path.GetInvalidFileNameChars().Contains(c) || c == ' ' ? '_' : c));

    /// <summary>
    /// A altura automática do painel de cima não conta a barra de rolagem horizontal, que então cobriria
    /// "Limpar recomendações": quando os combos não cabem na largura, reserva a altura da barra.
    /// </summary>
    private void Superior_Redimensionado(object? sender, EventArgs e)
    {
        var altura = Valor_Linha.Width > Superior_Panel.Width
            ? Superior_Panel.Controls.Cast<Control>().Sum(c => c.Height + c.Margin.Vertical) + SystemInformation.HorizontalScrollBarHeight
            : 0;
        Superior_Panel.MinimumSize = new Size(0, altura);
    }

    #region Configuração

    /// <summary>
    /// Marca os tipos salvos da última vez (ou Ações) e preenche os controles com as opções salvas deles.
    /// O banco só é relido em <see cref="Recarregar"/>.
    /// </summary>
    public void Carregar()
    {
        _preenchendo = true;
        AtualizarTipos(ConfiguracaoRebalanceamento.CarregarTiposEscolhidos());
        CarregarOpcoes();
        _preenchendo = false;
    }

    /// <summary>
    /// Preenche os controles com as opções salvas dos tipos marcados, sem disparar os eventos deles.
    /// </summary>
    private void CarregarOpcoes()
    {
        var preenchendoAntes = _preenchendo;
        _preenchendo = true;
        _configuracoes.Clear();
        foreach (var tipo in _tipos)
            _configuracoes[tipo] = ConfiguracaoRebalanceamento.Carregar(tipo: tipo);
        _configuracao = _tipos.Count == 0 ? new ConfiguracaoRebalanceamento() : _configuracoes[_tipos[0]];

        Meta_Numeric.Value = _configuracao.Meta;
        Arredondamento_ComboBox.SelectedIndex = (int)_configuracao.Arredondamento;
        Excedente_ComboBox.SelectedIndex = (int)_configuracao.Excedente;
        // O valor salvo pode ser anterior à máscara (ex.: "1000"): é um número em reais, não em centavos.
        Valor_TextBox.Preencher(NumeroBrasileiroHelper.ParaDecimal(_configuracao.Valor));

        foreach (DataGridViewColumn coluna in Grid.Columns)
            coluna.Width = _configuracao.Larguras.GetValueOrDefault(coluna.Name, coluna.Width);

        _preenchendo = preenchendoAntes;
    }

    private void Valor_TextBox_TextChanged(object? sender, EventArgs e) => OpcaoAlterada();

    /// <summary>
    /// Uso: o usuário mudou a meta ou um dos combos. Parâmetros: sender e e.
    /// </summary>
    /// <param name="sender">O controle alterado.</param>
    /// <param name="e">Dados do evento.</param>
    private void Opcao_Alterada(object? sender, EventArgs e) => OpcaoAlterada();

    /// <summary>
    /// Guarda e grava as opções da tela e recalcula; com vários tipos marcados não faz nada.
    /// </summary>
    private void OpcaoAlterada()
    {
        if (_preenchendo || !UmSoTipo)
            return;

        _configuracao.Meta = (int)Meta_Numeric.Value;
        _configuracao.Valor = Valor_TextBox.Text;
        _configuracao.Arredondamento = (Arredondamento)Arredondamento_ComboBox.SelectedIndex;
        _configuracao.Excedente = (Excedente)Excedente_ComboBox.SelectedIndex;

        SalvarConfiguracao();
        Exibir();
    }

    private void Grid_ColumnWidthChanged(object? sender, DataGridViewColumnEventArgs e)
    {
        if (_preenchendo)
            return;

        // A largura das colunas vale para a tabela toda: acompanha todos os tipos marcados.
        foreach (var configuracao in _configuracoes.Values)
            configuracao.Larguras[e.Column.Name] = e.Column.Width;
        SalvarConfiguracao();
    }

    private void SalvarConfiguracao()
    {
        try
        {
            foreach (var (tipo, configuracao) in _configuracoes)
                configuracao.Salvar(tipo: tipo);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Não foi possível salvar as opções: {ex.Message}");
        }
    }

    /// <summary>Valor digitado; vazio conta como zero e <c>null</c> indica texto inválido ou negativo.</summary>
    private decimal? LerValor()
    {
        var texto = Valor_TextBox.Text;
        if (string.IsNullOrWhiteSpace(texto))
            return 0;

        return NumeroBrasileiroHelper.ParaDecimal(texto) is { } valor and >= 0 ? valor : null;
    }

    #endregion

    #region Dados e ações

    /// <summary>
    /// Relê os tipos de ativo (um deles pode ter sido ocultado ou renomeado na aba Configurações) e os dados dos
    /// tipos marcados, e recalcula.
    /// </summary>
    public void Recarregar()
    {
        if (AtualizarTipos(_tipos))
        {
            // Um tipo marcado deixou de estar disponível: passa a valer o conjunto que sobrou.
            SalvarTiposEscolhidos();
            CarregarOpcoes();
        }

        LerAtivos();
    }

    /// <summary>Lê do banco as posições e as recomendações dos tipos marcados e recalcula.</summary>
    private void LerAtivos()
    {
        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            _ativosPorTipo.Clear();
            foreach (var tipo in _tipos)
                _ativosPorTipo[tipo] = LeitorDeAtivosRebalanceamento.Ler(contexto, tipo);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao ler o rebalanceamento: {ex.Message}");
            return;
        }

        Exibir();
    }

    private void Ticker_TextBox_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar != (char)Keys.Enter)
            return;

        e.Handled = true;
        Adicionar();
    }

    private void Adicionar_Btn_Click(object? sender, EventArgs e) => Adicionar();

    private void Adicionar()
    {
        var codigo = Ticker_TextBox.Text.Trim().ToUpperInvariant();
        if (codigo.Length == 0 || _tipos.Count == 0)
            return;

        ResultadoRecomendacao resultado;
        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            resultado = CadastroDeRecomendado.Recomendar(contexto, codigo, _tipos);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao salvar no banco: {ex.Message}");
            return;
        }

        switch (resultado)
        {
            case ResultadoRecomendacao.TickerInexistente:
                MessageBox.Show($"O ticker {codigo} não existe. Importe ou cadastre-o na aba Tickers.");
                break;
            case ResultadoRecomendacao.TipoNaoAceito:
                MessageBox.Show($"{codigo} não é de um dos tipos marcados ({_tipoNome}). Marque o tipo dele no filtro para recomendá-lo.");
                break;
            case ResultadoRecomendacao.JaRecomendado:
                MessageBox.Show($"{codigo} já é recomendado. A data de atualização foi renovada.");
                Ticker_TextBox.Clear();
                break;
            default:
                Ticker_TextBox.Clear();
                Recarregar();
                break;
        }

        Ticker_TextBox.Focus();
    }

    private void Limpar_Btn_Click(object? sender, EventArgs e)
    {
        var resposta = MessageBox.Show(
            $"Remover todas as recomendações de {_tipoNome}?", "Limpar recomendações",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (resposta != DialogResult.Yes)
            return;

        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            CadastroDeRecomendado.Limpar(contexto, _tipos);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao limpar as recomendações: {ex.Message}");
        }

        Recarregar();
    }

    /// <summary>
    /// Um clique numa linha explica, no rodapé, como se chegou à quantidade daquele ticker.
    /// </summary>
    /// <param name="sender">O grid.</param>
    /// <param name="e">Célula clicada; o cabeçalho (linha -1) e o botão de excluir são ignorados.</param>
    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || Grid.Columns[e.ColumnIndex] == Excluir)
            return;

        Detalhar(Grid.Rows[e.RowIndex]);
    }

    /// <summary>
    /// Ao mudar de linha (setas, Page Up/Down, Home/End ou mouse), o rodapé passa a explicar a linha atual.
    /// </summary>
    /// <param name="sender">O grid.</param>
    /// <param name="e">Dados do evento.</param>
    private void Grid_CurrentCellChanged(object? sender, EventArgs e)
    {
        if (_montandoGrid || Grid.CurrentRow is not { } linha)
            return;

        Detalhar(linha);
    }

    /// <summary>
    /// Passa a explicar no rodapé o ticker de uma linha.
    /// </summary>
    /// <param name="linha">Linha da tabela.</param>
    private void Detalhar(DataGridViewRow linha)
    {
        _tickerDetalhado = linha.Cells[Ticker.Index].Value?.ToString();
        ExibirDetalhe();
    }

    /// <summary>
    /// Escreve a explicação do ticker clicado; fica em branco se ele não está mais na tabela.
    /// </summary>
    private void ExibirDetalhe()
    {
        Detalhe_Label.Text = _porTipo
            .SelectMany(p => p.Resultado.Linhas
                .Where(l => l.Ativo.Ticker == _tickerDetalhado)
                .Select(l => ResumoDeRebalanceamento.Detalhe(p.Resultado, l, p.Tipo.Nome)))
            .FirstOrDefault() ?? string.Empty;
    }

    private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || Grid.Columns[e.ColumnIndex] != Excluir)
            return;

        // Só as linhas recomendadas guardam o id; nas demais não há o que excluir.
        if (Grid.Rows[e.RowIndex].Tag is not int tickerId)
            return;

        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            CadastroDeRecomendado.Remover(contexto, tickerId);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ocorreu um erro ao excluir: {ex.Message}");
        }

        // Adiado: o grid não pode ser repopulado durante o próprio evento de clique.
        BeginInvoke(Recarregar);
    }

    /// <summary>
    /// Dois cliques numa linha abrem a janela do ticker, a mesma da aba Tickers, para atualizar o nome e os valores.
    /// Ao gravar, o ticker passa a ter a data e hora de agora e a coluna "Atual" muda para "SIM".
    /// </summary>
    /// <param name="sender">O grid.</param>
    /// <param name="e">Célula clicada; o cabeçalho (linha -1) e o botão de excluir são ignorados.</param>
    private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || Grid.Columns[e.ColumnIndex] == Excluir)
            return;

        var codigo = Grid.Rows[e.RowIndex].Cells[Ticker.Index].Value?.ToString()?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(codigo))
            return;

        Ticker_Model? existente;
        List<Tipo_Ativo_Model> tipos;
        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            existente = contexto.Ticker_Model.AsNoTracking().FirstOrDefault(t => t.Ticker.ToUpper() == codigo);
            tipos = CadastroDeTipoAtivo.ListarVisiveis();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Erro ao ler o ticker: {ex.Message}");
            return;
        }

        if (existente is null)
        {
            MessageBox.Show(this, $"O ticker {codigo} não está cadastrado. Importe ou cadastre-o na aba Tickers.");
            return;
        }

        using var janela = new Frm_TickerManual(existente, tipos);
        if (janela.ShowDialog(this) != DialogResult.OK || janela.Ticker is null)
            return;

        // Abrir pela linha já é a intenção de substituir: não há o que confirmar.
        var (gravou, mensagem) = GravacaoManualDeTicker.Gravar(janela.Ticker, _ => true);
        if (!gravou && mensagem is not null)
        {
            MessageBox.Show(this, mensagem);
            return;
        }

        // Adiado: o grid não pode ser repopulado durante o próprio evento de clique.
        var primeiraVisivel = Grid.FirstDisplayedScrollingRowIndex;
        BeginInvoke(() =>
        {
            Recarregar();
            if (primeiraVisivel >= 0 && primeiraVisivel < Grid.RowCount)
                Grid.FirstDisplayedScrollingRowIndex = primeiraVisivel;
        });
    }

    private void Exportar_Btn_Click(object? sender, EventArgs e)
    {
        if (_resultado is not { } resultado)
            return;

        var resumo = ResumoDeRebalanceamento.Planilha(CalcularPorTipo()
            .Select(p => (p.Tipo.Nome, _configuracoes[p.Tipo.Id], ValorDoTipo(p.Tipo.Id) ?? 0, p.Resultado))
            .ToList());

        DialogoDeExportacao.Exportar(this, $"Rebalanceamento_{NomeParaArquivo()}",
            caminho => ExportadorRebalanceamento.Salvar(caminho, resultado.Linhas, resumo));
    }

    /// <summary>
    /// As ordens de compra e venda com quantidade e preço, como estão na tela.
    /// </summary>
    /// <param name="resultado">O resultado exibido.</param>
    /// <returns>As ordens que podem virar Itens de uma nota.</returns>
    private static List<OrdemParaNota> OrdensDaTela(ResultadoRebalanceamento resultado) =>
        resultado.Linhas
            .Where(l => l.Quantidade is > 0 && l.Ativo.PrecoAtual is > 0)
            .Select(l => new OrdemParaNota(
                l.Ativo.Ticker,
                l.Ordem == Rebalanceamento.Ordem.COMPRAR ? TipoOperacaoItem.Compra : TipoOperacaoItem.Venda,
                l.Ativo.PrecoAtual!.Value,
                l.Quantidade!.Value))
            .ToList();

    /// <summary>
    /// Cria uma nota de corretagem de hoje com as compras e vendas que estão na tela, depois de perguntar a
    /// corretora e se "Minha posição" deve ser atualizada.
    /// </summary>
    /// <param name="sender">Botão "Criar Nota de Corretagem".</param>
    /// <param name="e">Dados do evento.</param>
    private void CriarNota_Btn_Click(object? sender, EventArgs e)
    {
        if (_resultado is not { } resultado)
            return;

        var ordens = OrdensDaTela(resultado);
        if (ordens.Count == 0)
        {
            MessageBox.Show(this, "Não há compras nem vendas na tela para colocar numa nota.");
            return;
        }

        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            var corretoras = CadastroDeCorretora.Listar(contexto, incluirOcultas: false);
            if (corretoras.Count == 0)
            {
                MessageBox.Show(this, "Não há corretora visível. Cadastre ou reexiba uma na aba Configurações.");
                return;
            }

            using var janela = new Frm_CorretoraDaNota(corretoras);
            if (janela.ShowDialog(this) != DialogResult.OK || janela.CorretoraId == 0)
                return;

            var nota = NotaDoRebalanceamento.Criar(
                contexto, DateTime.Today, janela.CorretoraId, janela.Numero, ordens, out var semCadastro);
            RateioDaNota.Recalcular(nota);

            if (semCadastro.Count > 0)
                MessageBox.Show(this, "Ficaram de fora da nota, por não estarem cadastrados na aba Tickers: " + string.Join(", ", semCadastro));

            var plano = AtualizacaoDaPosicao.Planejar(contexto, nota, []);
            var decisao = PerguntaDePosicao.Perguntar(this, plano, "Atualizar Minha posição com estas compras e vendas?",
                "a nota será criada sem atualizar a posição.");
            if (decisao == DecisaoDePosicao.Cancelar)
                return;

            CadastroDeNotaCorretagem.Gravar(contexto, nota, decisao == DecisaoDePosicao.Aplicar ? plano : null);
            MessageBox.Show(this, "Nota de corretagem criada. Ela está na aba Nota de Corretagem, onde os custos podem ser informados.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Não foi possível criar a nota: {ex.Message}");
            return;
        }

        // A posição pode ter mudado: o cálculo é refeito. Adiado, para não repopular o grid durante o clique.
        BeginInvoke(Recarregar);
    }

    #endregion

    #region Exibição

    /// <summary>
    /// Uso: calcula cada tipo marcado à parte, com as próprias opções. Retorno: um resultado por tipo.
    /// </summary>
    /// <returns>Os tipos marcados, na ordem de exibição, cada um com o seu cálculo.</returns>
    private List<(Tipo_Ativo_Model Tipo, ResultadoRebalanceamento Resultado)> CalcularPorTipo() =>
        _marcados
            .Select(tipo =>
            {
                var opcoes = _configuracoes[tipo.Id];
                return (tipo, CalculoDeRebalanceamento.Calcular(
                    _ativosPorTipo.GetValueOrDefault(tipo.Id) ?? [],
                    ValorDoTipo(tipo.Id) ?? 0,
                    opcoes.Meta,
                    opcoes.Excedente,
                    opcoes.Arredondamento));
            })
            .ToList();

    /// <summary>
    /// Recalcula e atualiza a tabela, as explicações, os avisos e o rodapé.
    /// </summary>
    private void Exibir()
    {
        if (_preenchendo)
            return;

        // Só com um tipo marcado o aporte digitado vale; com vários, cada tipo usa o que tem salvo.
        var valor = UmSoTipo ? LerValor() : 0;

        // A proporcionalidade é sempre por tipo: cada um é calculado à parte e só então os resultados são juntados.
        var porTipo = CalcularPorTipo();
        _porTipo = porTipo;
        var resultado = Juntar(porTipo.Select(p => p.Resultado).ToList());

        _montandoGrid = true;
        try
        {
            Grid.Rows.Clear();
            foreach (var linha in resultado.Linhas)
                LinhasDeRebalanceamento.Adicionar(Grid, linha);
            Grid.ClearSelection();

            // Um recálculo mantém atual e explicado o ticker que estava, para as setas partirem dele.
            foreach (DataGridViewRow row in Grid.Rows)
            {
                if (!Equals(row.Cells[Ticker.Index].Value, _tickerDetalhado))
                    continue;

                Grid.CurrentCell = row.Cells[Ticker.Index];
                row.Selected = true;
            }
        }
        finally
        {
            _montandoGrid = false;
        }

        ExibirDetalhe();

        _resultado = resultado;
        Exportar_Btn.Enabled = resultado.Linhas.Count > 0;
        CriarNota_Btn.Enabled = OrdensDaTela(resultado).Count > 0;

        Meta_Label.Text = UmSoTipo
            ? ResumoDeRebalanceamento.Meta(_configuracao.Meta, resultado.TotalRecomendados)
            : "Cada tipo usa as suas opções (marque só um para alterá-las)." + string.Concat(porTipo
                .Select(p => (p.Tipo.Nome, Texto: ResumoDeRebalanceamento.Meta(_configuracoes[p.Tipo.Id].Meta, p.Resultado.TotalRecomendados)))
                .Where(p => p.Texto.Length > 0)
                .Select(p => $"  {p.Nome}: {p.Texto}."));
        Aviso_Label.Text = ResumoDeRebalanceamento.Avisos(resultado, valorInvalido: valor is null);
        Aviso_Label.ForeColor = LinhasDeRebalanceamento.CorPerda;
        Totais_Label.Text = string.Join(Environment.NewLine, porTipo.Select(p => ResumoDeRebalanceamento.Rodape(
            p.Resultado, _configuracoes[p.Tipo.Id].Excedente, ValorDoTipo(p.Tipo.Id) ?? 0, p.Tipo.Nome)));

        // O efeito do excedente é de um tipo: com vários marcados, o rodapé traz o de cada um.
        Arredondamento_Explicacao_Label.Text = ExplicacaoDasOpcoes.Arredondamento(Arredondamento_ComboBox.SelectedIndex);
        Excedente_Explicacao_Label.Text = UmSoTipo
            ? ExplicacaoDasOpcoes.Excedente(Excedente_ComboBox.SelectedIndex, porTipo[0].Resultado)
            : string.Empty;
    }

    /// <summary>
    /// O novo aporte de um tipo: com um só tipo marcado, o digitado na tela; com vários, o salvo em cada um.
    /// </summary>
    /// <param name="tipo">Id do tipo marcado.</param>
    /// <returns>O valor em reais, ou <c>null</c> se o texto é inválido ou negativo (vazio conta como zero).</returns>
    private decimal? ValorDoTipo(int tipo)
    {
        if (UmSoTipo)
            return LerValor();

        var texto = _configuracoes[tipo].Valor;
        return string.IsNullOrWhiteSpace(texto)
            ? 0
            : NumeroBrasileiroHelper.ParaDecimal(texto) is { } valor and >= 0 ? valor : null;
    }

    /// <summary>
    /// Junta os cálculos de vários tipos num só resultado, para a tabela, o Excel e a nota: as linhas ficam um
    /// tipo após o outro e os totais são somados.
    /// </summary>
    /// <param name="resultados">Um resultado por tipo, na ordem de exibição.</param>
    /// <returns>O resultado único; sem linhas se a lista está vazia.</returns>
    private static ResultadoRebalanceamento Juntar(IReadOnlyList<ResultadoRebalanceamento> resultados) =>
        new(resultados.SelectMany(r => r.Linhas).ToList(),
            resultados.Sum(r => r.TotalCompras),
            resultados.Sum(r => r.DinheiroParaCompras),
            resultados.Sum(r => r.VendasNaoRecomendadas),
            resultados.Sum(r => r.VendasDeExcesso),
            resultados.Sum(r => r.TotalRecomendados),
            resultados.SelectMany(r => r.RecomendadosSemCotacao).ToList());

    #endregion
}
