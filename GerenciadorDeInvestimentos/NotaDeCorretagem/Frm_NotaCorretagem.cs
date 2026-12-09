using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.Configuracao;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// O detalhe de uma nota de corretagem: cabeçalho, Itens (compras em azul, vendas em vermelho), Custos e o Rateio
/// de cada Custo. Montada em código, como <c>Frm_TickerManual</c>. Nada vai para o banco até o usuário clicar em
/// Salvar; Cancelar descarta tudo.
/// </summary>
public sealed class Frm_NotaCorretagem : Form
{
    /// <summary>Cor das compras.</summary>
    private static readonly Color Azul = Color.FromArgb(0, 70, 190);

    /// <summary>Cor das vendas.</summary>
    private static readonly Color Vermelho = Color.FromArgb(190, 0, 0);

    /// <summary>
    /// Contexto que acompanha a nota enquanto a janela está aberta.
    /// </summary>
    private readonly GerenciadorDeInvestimentos_DBContext _contexto = new();

    /// <summary>
    /// A nota em edição, nova ou lida do banco.
    /// </summary>
    private readonly NotaCorretagem_Model _nota;

    /// <summary>Itens da nota, ligados ao grid.</summary>
    private readonly BindingList<NotaCorretagem_Item_Model> _itens;

    /// <summary>Custos da nota, ligados ao grid.</summary>
    private readonly BindingList<NotaCorretagem_CustoComum_Detalhe_Model> _custos;

    /// <summary>Itens já aplicados em "Minha posição" que o usuário tirou da nota nesta edição.</summary>
    private readonly List<NotaCorretagem_Item_Model> _removidosAplicados = new();

    /// <summary>Os Tickers cadastrados, oferecidos ao adicionar um Item.</summary>
    private readonly List<Ticker_Model> _tickers;

    private readonly DateTimePicker _data = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly ComboBox _corretora = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly TextBox _numero = new() { MaxLength = 30, Width = 150 };
    private readonly DataGridView _gridItens = NovoGrid();
    private readonly DataGridView _gridCustos = NovoGrid();
    private readonly DataGridView _gridRateio = NovoGrid();
    private readonly Label _totais = new() { AutoSize = true };

    /// <summary>O passo a passo do cálculo da linha escolhida no Rateio.</summary>
    private readonly TextBox _explicacao = new()
    {
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        Dock = DockStyle.Fill,
        MinimumSize = new Size(0, 124),
        Height = 124,
        BorderStyle = BorderStyle.FixedSingle,
        BackColor = SystemColors.Control
    };

    /// <summary>
    /// Divisor entre a lista de itens (em cima) e os custos com o rateio (embaixo). Ao redimensionar a janela, só a
    /// parte de cima muda.
    /// </summary>
    private readonly SplitContainer _divisor = new()
    {
        Dock = DockStyle.Fill,
        Orientation = Orientation.Horizontal,
        FixedPanel = FixedPanel.Panel2,
        SplitterWidth = 6,
        Panel1MinSize = 90,
        Panel2MinSize = 90,
        BackColor = SystemColors.ControlDark
    };

    /// <summary>Altura da parte de baixo guardada da última vez; <c>null</c> usa <see cref="AlturaPadraoDeBaixo"/>.</summary>
    private int? _alturaDeBaixoSalva;

    /// <summary>Altura da parte de baixo (custos e rateio) quando nada foi guardado.</summary>
    private const int AlturaPadraoDeBaixo = 200;

    /// <summary>Verdadeiro depois que o usuário alterou alguma coisa na nota nesta janela.</summary>
    private bool _alterado;

    /// <summary>Verdadeiro depois que a nota foi gravada; quem abriu a janela usa isto para atualizar a lista.</summary>
    public bool Gravada { get; private set; }

    /// <summary>Chave do divisor no arquivo de configurações.</summary>
    private const string ChaveDoDivisor = "ItensCustos";

    /// <summary>Chave da seção desta tela no arquivo de configurações (tamanho da janela e colunas).</summary>
    private const string ChaveDaConfiguracao = "JanelaNotaDeCorretagem";
    private readonly Label _avisos = new() { AutoSize = true, ForeColor = Vermelho };
    private readonly Label _rateioTitulo = new() { AutoSize = true, Font = new Font("Arial", 11F, FontStyle.Bold) };

    /// <summary>
    /// Abre a nota para edição ou, sem id, começa uma nota nova de hoje.
    /// </summary>
    /// <param name="notaId">Id da nota a editar; <c>null</c> para uma nota nova.</param>
    /// <exception cref="InvalidOperationException">A nota não existe mais, ou não há corretora visível para uma nota nova.</exception>
    public Frm_NotaCorretagem(int? notaId)
    {
        var corretoras = CadastroDeCorretora.Listar(_contexto, incluirOcultas: false);

        if (notaId is { } id)
        {
            _nota = CadastroDeNotaCorretagem.Obter(_contexto, id)
                ?? throw new InvalidOperationException("A nota não existe mais.");

            // Uma corretora ocultada depois continua valendo para a nota que já a tem.
            if (corretoras.All(c => c.Id != _nota.CorretoraId) && _nota.Corretora is { } atual)
                corretoras.Add(new Corretora_Model { Id = atual.Id, Nome = atual.Nome, Oculta = true });
        }
        else
        {
            var primeira = corretoras.FirstOrDefault()
                ?? throw new InvalidOperationException("Não há corretora visível. Cadastre uma na aba Configurações.");
            _nota = CadastroDeNotaCorretagem.NovaNota(_contexto, DateTime.Today, primeira.Id, null);
        }

        _tickers = _contexto.Ticker_Model.AsNoTracking().OrderBy(t => t.Ticker).ToList();
        _itens = new BindingList<NotaCorretagem_Item_Model>(_nota.Itens) { AllowNew = false };
        _custos = new BindingList<NotaCorretagem_CustoComum_Detalhe_Model>(_nota.Custos) { AllowNew = false, AllowRemove = false };

        Icon = IconeDoPrograma.Obter();
        Text = notaId is null ? "Nova nota de corretagem" : "Nota de corretagem";
        Font = new Font("Arial", 11F);
        MinimumSize = new Size(1000, 700);
        Size = new Size(1180, 800);
        StartPosition = FormStartPosition.CenterParent;
        Load += (_, _) => AplicarDivisor();
        FormClosing += Frm_NotaCorretagem_FormClosing;
        FormClosed += (_, _) => _contexto.Dispose();

        _gridItens.Name = "Itens";
        _gridCustos.Name = "Custos";
        _gridRateio.Name = "Rateio";

        MontarTela(corretoras);
        ConfigurarGrids();
        AplicarConfiguracao();
        Recalcular();
    }

    /// <summary>
    /// Cria um grid sem edição pelo usuário de linhas (só de células).
    /// </summary>
    /// <returns>O grid.</returns>
    private static DataGridView NovoGrid() => new()
    {
        Dock = DockStyle.Fill,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        AutoGenerateColumns = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        BackgroundColor = SystemColors.Window
    };

    /// <summary>
    /// Monta a disposição dos controles.
    /// </summary>
    /// <param name="corretoras">Corretoras oferecidas no cabeçalho.</param>
    private void MontarTela(List<Corretora_Model> corretoras)
    {
        _corretora.DataSource = corretoras;
        _corretora.DisplayMember = nameof(Corretora_Model.Nome);
        _corretora.ValueMember = nameof(Corretora_Model.Id);
        _corretora.SelectedValue = _nota.CorretoraId;
        _data.Value = _nota.Data == default ? DateTime.Today : _nota.Data;
        _numero.Text = _nota.NumeroCorretagem ?? string.Empty;

        _corretora.SelectedIndexChanged += (_, _) =>
        {
            if (_corretora.SelectedValue is int id)
            {
                _nota.CorretoraId = id;
                _alterado = true;
            }
        };
        _data.ValueChanged += (_, _) =>
        {
            _nota.Data = _data.Value.Date;
            _alterado = true;
        };
        _numero.TextChanged += (_, _) =>
        {
            _nota.NumeroCorretagem = _numero.Text;
            _alterado = true;
        };

        var cabecalho = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(8, 8, 0, 0) };
        cabecalho.Controls.AddRange([
            Rotulo("Data:"), _data, Rotulo("Corretora:"), _corretora, Rotulo("Número da nota:"), _numero]);

        var botoesItens = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 38, WrapContents = false };
        var adicionar = new Button { Text = "Adicionar item", AutoSize = true };
        var excluir = new Button { Text = "Excluir item", AutoSize = true };
        adicionar.Click += (_, _) => AdicionarItem();
        excluir.Click += (_, _) => ExcluirItem();
        botoesItens.Controls.AddRange([adicionar, excluir]);

        // Painel com encaixe: o título em cima, os botões embaixo e a grade com todo o espaço que sobra.
        var itens = new Panel { Dock = DockStyle.Fill };
        itens.Controls.Add(_gridItens);
        itens.Controls.Add(botoesItens);
        itens.Controls.Add(new Label
        {
            Text = "Itens (compras em azul, vendas em vermelho)",
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Arial", 11F, FontStyle.Bold)
        });

        var custos = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        custos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        custos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        custos.Controls.Add(new Label { Text = "Custos da nota", AutoSize = true, Font = new Font("Arial", 11F, FontStyle.Bold) }, 0, 0);
        custos.Controls.Add(_gridCustos, 0, 1);

        var rateio = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        rateio.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rateio.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rateio.Controls.Add(_rateioTitulo, 0, 0);
        rateio.Controls.Add(_gridRateio, 0, 1);

        var meio = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        meio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        meio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        meio.Controls.Add(custos, 0, 0);
        meio.Controls.Add(rateio, 1, 0);

        var salvar = new Button { Text = "Salvar", Size = new Size(100, 34) };
        var cancelar = new Button { Text = "Cancelar", Size = new Size(100, 34), DialogResult = DialogResult.Cancel };
        salvar.Click += (_, _) =>
        {
            if (Salvar())
                DialogResult = DialogResult.OK;
        };
        var botoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Margin = Padding.Empty,
            Height = 40
        };
        botoes.Controls.AddRange([cancelar, salvar]);
        AcceptButton = null;
        CancelButton = cancelar;

        var rodape = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, AutoSize = true };
        rodape.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
        rodape.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rodape.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rodape.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rodape.Controls.Add(_explicacao, 0, 0);
        rodape.Controls.Add(_totais, 0, 1);
        rodape.Controls.Add(_avisos, 0, 2);
        rodape.Controls.Add(botoes, 0, 3);

        // O divisor entre os itens e os custos pode ser arrastado; a altura de baixo é a que se guarda.
        _divisor.Panel1.BackColor = _divisor.Panel2.BackColor = SystemColors.Control;
        _divisor.Panel1.Controls.Add(itens);
        _divisor.Panel2.Controls.Add(meio);

        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(8, 8, 8, 2) };
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        // Os itens ficam com todo o espaço que sobra; custos e rateio têm altura fixa, logo abaixo deles.
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        raiz.Controls.Add(cabecalho, 0, 0);
        raiz.Controls.Add(_divisor, 0, 1);
        raiz.Controls.Add(rodape, 0, 2);
        Controls.Add(raiz);
    }

    /// <summary>
    /// Cria um rótulo do cabeçalho.
    /// </summary>
    /// <param name="texto">Texto do rótulo.</param>
    /// <returns>O rótulo, alinhado aos campos.</returns>
    private static Label Rotulo(string texto) =>
        new() { Text = texto, AutoSize = true, Margin = new Padding(8, 6, 3, 0) };

    /// <summary>
    /// Define as colunas dos três grids e liga os eventos.
    /// </summary>
    private void ConfigurarGrids()
    {
        var operacoes = new[]
        {
            new { Texto = "Compra", Valor = TipoOperacaoItem.Compra },
            new { Texto = "Venda", Valor = TipoOperacaoItem.Venda }
        };

        _gridItens.Columns.Add(Texto(nameof(NotaCorretagem_Item_Model.TickerCodigo), "Ticker", 110, somenteLeitura: true));
        _gridItens.Columns.Add(Texto(nameof(NotaCorretagem_Item_Model.TickerEmpresa), "Empresa", 220, somenteLeitura: true));
        _gridItens.Columns.Add(Texto(nameof(NotaCorretagem_Item_Model.TipoAtivoNome), "Tipo", 100, somenteLeitura: true));
        _gridItens.Columns.Add(new DataGridViewComboBoxColumn
        {
            DataPropertyName = nameof(NotaCorretagem_Item_Model.TipoOperacao),
            HeaderText = "Operação",
            DataSource = operacoes,
            DisplayMember = "Texto",
            ValueMember = "Valor",
            Width = 110,
            FlatStyle = FlatStyle.Flat
        });
        _gridItens.Columns.Add(Numero(nameof(NotaCorretagem_Item_Model.ValorUnitario), "Valor unitário", "N2", 130, false));
        _gridItens.Columns.Add(Numero(nameof(NotaCorretagem_Item_Model.Quantidade), "Quantidade", "N0", 120, false));
        _gridItens.Columns.Add(Numero(nameof(NotaCorretagem_Item_Model.Total), "Total", "N2", 130, true));
        _gridItens.DataSource = _itens;
        _gridItens.CellFormatting += GridItens_CellFormatting;

        _gridCustos.Columns.Add(Texto(nameof(NotaCorretagem_CustoComum_Detalhe_Model.CustoNome), "Custo", 150, true));
        _gridCustos.Columns.Add(Texto(nameof(NotaCorretagem_CustoComum_Detalhe_Model.NaturezaTexto), "Natureza", 80, true));
        _gridCustos.Columns.Add(Numero(nameof(NotaCorretagem_CustoComum_Detalhe_Model.Valor), "Valor (R$)", "N2", 100, false));
        _gridCustos.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(NotaCorretagem_CustoComum_Detalhe_Model.RateioProporcional),
            HeaderText = "Ratear",
            Width = 70
        });
        _gridCustos.DataSource = _custos;
        _gridCustos.SelectionChanged += (_, _) => MostrarRateio();

        _gridRateio.Columns.Add(Texto(nameof(NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model.TickerCodigo), "Ticker", 80, true));
        _gridRateio.Columns.Add(Texto(nameof(NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model.TipoAtivoNome), "Tipo", 80, true));
        _gridRateio.Columns.Add(Texto(nameof(NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model.OperacaoTexto), "Operação", 80, true));
        _gridRateio.Columns.Add(Numero(nameof(NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model.ValorReferencia), "Referência (R$)", "N2", 120, true));
        _gridRateio.Columns.Add(Numero(nameof(NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model.ValorPercentual), "%", "N2", 70, true));
        _gridRateio.Columns.Add(Numero(nameof(NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model.ValorMonetario), "Valor (R$)", "N2", 100, false));
        _gridRateio.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model.CalculoManual),
            HeaderText = "Manual",
            Width = 70
        });
        _gridRateio.CellFormatting += GridRateio_CellFormatting;
        _gridRateio.SelectionChanged += (_, _) => AtualizarExplicacao();

        foreach (var grid in new[] { _gridItens, _gridCustos, _gridRateio })
        {
            grid.CurrentCellDirtyStateChanged += (s, _) =>
            {
                if (s is DataGridView g && g.IsCurrentCellDirty && g.CurrentCell is not DataGridViewTextBoxCell)
                    g.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            grid.DataError += (_, e) =>
            {
                e.ThrowException = false;
                MessageBox.Show(this, "Valor inválido. Digite um número.");
            };
        }

        _gridItens.CellValueChanged += (_, e) => AoEditar(e.RowIndex);
        _gridCustos.CellValueChanged += (_, e) => AoEditar(e.RowIndex);
        _gridRateio.CellValueChanged += GridRateio_CellValueChanged;
        MostrarRateio();
    }

    /// <summary>
    /// Cria uma coluna de texto.
    /// </summary>
    /// <param name="propriedade">Propriedade ligada.</param>
    /// <param name="titulo">Título da coluna.</param>
    /// <param name="largura">Largura em pixels.</param>
    /// <param name="somenteLeitura">Verdadeiro se o usuário não pode editar.</param>
    /// <returns>A coluna.</returns>
    private static DataGridViewTextBoxColumn Texto(string propriedade, string titulo, int largura, bool somenteLeitura) =>
        new() { DataPropertyName = propriedade, HeaderText = titulo, Width = largura, ReadOnly = somenteLeitura };

    /// <summary>
    /// Cria uma coluna numérica, alinhada à direita.
    /// </summary>
    /// <param name="propriedade">Propriedade ligada.</param>
    /// <param name="titulo">Título da coluna.</param>
    /// <param name="formato">Formato .NET do número.</param>
    /// <param name="largura">Largura em pixels.</param>
    /// <param name="somenteLeitura">Verdadeiro se o usuário não pode editar.</param>
    /// <returns>A coluna.</returns>
    private static DataGridViewTextBoxColumn Numero(
        string propriedade, string titulo, string formato, int largura, bool somenteLeitura)
    {
        var coluna = Texto(propriedade, titulo, largura, somenteLeitura);
        coluna.DefaultCellStyle.Format = formato;
        coluna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        return coluna;
    }

    /// <summary>
    /// Pinta a linha do Item de azul (compra) ou vermelho (venda).
    /// </summary>
    /// <param name="sender">O grid de Itens.</param>
    /// <param name="e">Célula sendo desenhada.</param>
    private void GridItens_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && e.RowIndex < _itens.Count && e.CellStyle is not null)
            e.CellStyle.ForeColor = _itens[e.RowIndex].TipoOperacao == TipoOperacaoItem.Venda ? Vermelho : Azul;
    }

    /// <summary>
    /// Pinta a linha do Rateio como o Item dela e deixa em cinza o valor quando o Rateio não vale.
    /// </summary>
    /// <param name="sender">O grid do Rateio.</param>
    /// <param name="e">Célula sendo desenhada.</param>
    private void GridRateio_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || _gridRateio.DataSource is not BindingList<NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model> linhas
            || e.RowIndex >= linhas.Count || e.CellStyle is null)
            return;

        e.CellStyle.ForeColor = linhas[e.RowIndex].Item?.TipoOperacao == TipoOperacaoItem.Venda ? Vermelho : Azul;
    }

    /// <summary>
    /// O Custo selecionado na lista de Custos, se houver.
    /// </summary>
    private NotaCorretagem_CustoComum_Detalhe_Model? CustoSelecionado =>
        _gridCustos.CurrentRow?.DataBoundItem as NotaCorretagem_CustoComum_Detalhe_Model;

    /// <summary>
    /// Mostra no grid do Rateio as partes do Custo selecionado.
    /// </summary>
    private void MostrarRateio()
    {
        var custo = CustoSelecionado;
        _rateioTitulo.Text = custo is null ? "Rateio" : $"Rateio de {custo.CustoNome}";

        _gridRateio.DataSource = custo is null
            ? null
            : new BindingList<NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model>(
                  _nota.Itens.Select(i => custo.Rateios.FirstOrDefault(r => ReferenceEquals(r.Item, i))!)
                             .Where(r => r is not null).ToList())
              { AllowNew = false, AllowRemove = false };

        _gridRateio.Enabled = custo?.RateioProporcional == true;
        AtualizarExplicacao();
    }

    /// <summary>
    /// Mostra, no rodapé, o passo a passo do cálculo da linha escolhida no Rateio.
    /// </summary>
    private void AtualizarExplicacao()
    {
        if (CustoSelecionado is not { } custo || !custo.RateioProporcional)
        {
            _explicacao.Text = "Este custo não é dividido entre os itens.";
            return;
        }

        _explicacao.Text = _gridRateio.CurrentRow?.DataBoundItem is NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model linha
            ? ExplicacaoDoRateio.Explicar(_nota, custo, linha)
            : "Clique numa linha do rateio para ver como o valor e o percentual foram calculados.";
    }

    /// <summary>
    /// Aplica o tamanho da janela e a largura das colunas guardados da última vez.
    /// </summary>
    private void AplicarConfiguracao()
    {
        var configuracao = ConfiguracaoDeJanela.Carregar(ChaveDaConfiguracao);

        if (configuracao.Largura is { } largura && configuracao.Altura is { } altura)
        {
            Size = new Size(Math.Max(MinimumSize.Width, largura), Math.Max(MinimumSize.Height, altura));
            StartPosition = FormStartPosition.CenterParent;
        }

        _alturaDeBaixoSalva = configuracao.Divisores.TryGetValue(ChaveDoDivisor, out var baixo) ? baixo : null;

        foreach (var grid in new[] { _gridItens, _gridCustos, _gridRateio })
        {
            foreach (DataGridViewColumn coluna in grid.Columns)
            {
                if (configuracao.Colunas.TryGetValue($"{grid.Name}.{coluna.DataPropertyName}", out var largura2))
                    coluna.Width = largura2;
            }
        }
    }

    /// <summary>
    /// Posiciona o divisor de modo que a parte de baixo tenha a altura guardada (ou a padrão), respeitando o mínimo
    /// de cada lado. Roda quando a janela já tem o tamanho final.
    /// </summary>
    private void AplicarDivisor()
    {
        var baixo = _alturaDeBaixoSalva ?? AlturaPadraoDeBaixo;
        var distancia = _divisor.Height - baixo - _divisor.SplitterWidth;
        _divisor.SplitterDistance = Math.Clamp(
            distancia, _divisor.Panel1MinSize, Math.Max(_divisor.Panel1MinSize, _divisor.Height - _divisor.Panel2MinSize - _divisor.SplitterWidth));
    }

    /// <summary>
    /// Guarda o tamanho da janela e a largura das colunas para a próxima abertura; falhas de gravação são ignoradas,
    /// porque não devem impedir de fechar a tela.
    /// </summary>
    private void SalvarConfiguracao()
    {
        try
        {
            var tamanho = WindowState == FormWindowState.Normal ? Size : RestoreBounds.Size;
            var configuracao = new ConfiguracaoDeJanela { Largura = tamanho.Width, Altura = tamanho.Height };
            configuracao.Divisores[ChaveDoDivisor] = _divisor.Panel2.Height;

            foreach (var grid in new[] { _gridItens, _gridCustos, _gridRateio })
            {
                foreach (DataGridViewColumn coluna in grid.Columns)
                    configuracao.Colunas[$"{grid.Name}.{coluna.DataPropertyName}"] = coluna.Width;
            }

            configuracao.Salvar(ChaveDaConfiguracao);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A próxima abertura volta ao tamanho padrão.
        }
    }

    /// <summary>
    /// Depois de editar uma célula de Itens ou Custos, refaz o Rateio.
    /// </summary>
    /// <param name="linha">Linha editada; negativa é ignorada.</param>
    private void AoEditar(int linha)
    {
        if (linha < 0)
            return;

        _alterado = true;
        Recalcular();
    }

    /// <summary>
    /// Ao fechar a janela (pelo X ou por Cancelar) com alterações que não foram gravadas, pergunta se devem ser
    /// salvas, descartadas ou se o usuário quer continuar editando. Se a gravação falhar na validação, a janela
    /// continua aberta.
    /// </summary>
    /// <param name="sender">A janela.</param>
    /// <param name="e">Dados do fechamento; <c>Cancel</c> mantém a janela aberta.</param>
    private void Frm_NotaCorretagem_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_alterado && !Gravada)
        {
            _gridItens.EndEdit();
            _gridCustos.EndEdit();
            _gridRateio.EndEdit();

            var resposta = MessageBox.Show(this,
                "Há alterações que ainda não foram salvas.\n\nSim: salvar a nota\nNão: descartar as alterações\nCancelar: continuar editando",
                "Nota de corretagem", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button3);

            if (resposta == DialogResult.Cancel || (resposta == DialogResult.Yes && !Salvar()))
            {
                e.Cancel = true;
                return;
            }
        }

        SalvarConfiguracao();
    }

    /// <summary>
    /// Depois de editar o Rateio: digitar um valor fixa o valor à mão (marca "Valor manual") e refaz as partes.
    /// </summary>
    /// <param name="sender">O grid do Rateio.</param>
    /// <param name="e">Célula editada.</param>
    private void GridRateio_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _gridRateio.DataSource is not BindingList<NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model> linhas
            || e.RowIndex >= linhas.Count)
            return;

        _alterado = true;
        if (_gridRateio.Columns[e.ColumnIndex].DataPropertyName == nameof(NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model.ValorMonetario))
            linhas[e.RowIndex].CalculoManual = true;

        Recalcular();
    }

    /// <summary>
    /// Refaz o Rateio de todos os Custos e atualiza os grids, os totais e os avisos.
    /// </summary>
    private void Recalcular()
    {
        var problemas = RateioDaNota.Recalcular(_nota);

        _gridItens.Invalidate();
        _gridCustos.Invalidate();
        _gridRateio.Invalidate();

        var comprado = _nota.Itens.Where(i => i.TipoOperacao == TipoOperacaoItem.Compra).Sum(i => i.Total);
        var vendido = _nota.Itens.Where(i => i.TipoOperacao == TipoOperacaoItem.Venda).Sum(i => i.Total);
        var custos = _nota.Custos.Sum(c => c.CustoComum?.TipoOperacao == TipoOperacaoCusto.Credito ? -c.Valor : c.Valor);
        _totais.Text = $"Comprado: {comprado:C2}    Vendido: {vendido:C2}    Custos (cobrados − devolvidos): {custos:C2}";

        _avisos.Text = string.Join("   ", problemas.Select(p => p.Excedeu
            ? $"{p.Custo.CustoNome}: os valores fixados passam de {p.Custo.Valor:C2}."
            : $"{p.Custo.CustoNome}: faltam {p.Falta:C2} para fechar o valor."));

        // Sem aviso, a linha some e o espaço vai para a lista de itens.
        _avisos.Visible = _avisos.Text.Length > 0;
        AtualizarExplicacao();
    }

    /// <summary>
    /// Pede um Item novo e o acrescenta à nota.
    /// </summary>
    private void AdicionarItem()
    {
        using var janela = new Frm_ItemDeNota(_tickers, TipoOperacaoItem.Compra);
        if (janela.ShowDialog(this) != DialogResult.OK || janela.TickerEscolhido is not { } ticker)
            return;

        var item = CadastroDeNotaCorretagem.AdicionarItem(
            _nota, ticker.Id, janela.Operacao, janela.ValorUnitario, janela.Quantidade);
        item.Ticker = _contexto.Ticker_Model.Include(t => t.TipoAtivo).First(t => t.Id == ticker.Id);
        _alterado = true;

        _itens.ResetBindings();
        MostrarRateio();
        Recalcular();
    }

    /// <summary>
    /// Tira da nota o Item selecionado, com as partes de Rateio dele.
    /// </summary>
    private void ExcluirItem()
    {
        if (_gridItens.CurrentRow?.DataBoundItem is not NotaCorretagem_Item_Model item)
            return;

        foreach (var custo in _nota.Custos)
            custo.Rateios.RemoveAll(r => ReferenceEquals(r.Item, item));

        if (item.Id != 0)
        {
            if (item.Aplicado)
                _removidosAplicados.Add(item);

            _contexto.NotaCorretagem_Item_Model.Remove(item);
        }

        _nota.Itens.Remove(item);
        _alterado = true;
        _itens.ResetBindings();
        MostrarRateio();
        Recalcular();
    }

    /// <summary>
    /// Confere a nota e a grava. O Rateio que passa do valor impede a gravação; o que falta e o número repetido só
    /// pedem confirmação.
    /// </summary>
    /// <returns>Verdadeiro se a nota foi gravada; falso se alguma conferência ou o usuário impediu.</returns>
    private bool Salvar()
    {
        _gridItens.EndEdit();
        _gridCustos.EndEdit();
        _gridRateio.EndEdit();

        if (_nota.CorretoraId == 0)
        {
            MessageBox.Show(this, "Escolha a corretora.");
            return false;
        }

        if (_nota.Itens.FirstOrDefault(i => i.Quantidade <= 0 || i.ValorUnitario < 0) is { } invalido)
        {
            MessageBox.Show(this, $"Confira o item {invalido.TickerCodigo}: a quantidade deve ser maior que zero e o valor não pode ser negativo.");
            return false;
        }

        var problemas = RateioDaNota.Recalcular(_nota);
        if (problemas.FirstOrDefault(p => p.Excedeu) is { } excesso)
        {
            MessageBox.Show(this, $"O rateio de {excesso.Custo.CustoNome} passa do valor do custo ({excesso.Custo.Valor:C2}). Reduza os valores fixados.");
            return false;
        }

        if (problemas.Count > 0 && MessageBox.Show(this,
                "Há custos cujo rateio não fecha com o valor:\n" + string.Join("\n", problemas.Select(p => $"{p.Custo.CustoNome}: faltam {p.Falta:C2}"))
                + "\n\nGravar mesmo assim?", "Rateio incompleto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return false;

        if (CadastroDeNotaCorretagem.NumeroRepetido(_contexto, _nota) && MessageBox.Show(this,
                "Já existe uma nota com esse número para a mesma corretora e data. Gravar mesmo assim?",
                "Número repetido", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return false;

        var plano = AtualizacaoDaPosicao.Planejar(_contexto, _nota, _removidosAplicados);
        var decisao = PerguntaDePosicao.Perguntar(this, plano, "Atualizar Minha posição?",
            "a nota será gravada sem atualizar a posição.");
        if (decisao == DecisaoDePosicao.Cancelar)
            return false;

        try
        {
            CadastroDeNotaCorretagem.Gravar(_contexto, _nota, decisao == DecisaoDePosicao.Aplicar ? plano : null);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Não foi possível gravar a nota: {ex.Message}");
            return false;
        }

        Gravada = true;
        return true;
    }
}
