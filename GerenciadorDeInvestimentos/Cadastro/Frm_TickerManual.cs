using System.ComponentModel;
using GerenciadorDeInvestimentos.Controles;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;

namespace GerenciadorDeInvestimentos.Cadastro;

/// <summary>
/// Janela de cadastro de um ticker da aba Tickers.
/// Em "Adicionar manualmente", o usuário escolhe o tipo, digita o código e a janela consulta a fonte escolhida: se
/// o ticker existe lá, fecha com os dados lidos; senão, libera os demais campos para preenchimento manual.
/// Se a fonte não consulta um ticker isolado, os campos já abrem liberados.
/// Pelo duplo clique numa linha, abre já preenchida para atualização, sem consulta.
/// Os campos digitados são validados por <see cref="CadastroManualDeTicker.Validar"/> antes de fechar com OK.
/// </summary>
public sealed class Frm_TickerManual : Form
{
    /// <summary>
    /// Código de negociação (ex.: PETR4).
    /// </summary>
    private readonly TextBox _ticker = new() { MaxLength = CadastroManualDeTicker.TamanhoMaximoTicker, CharacterCasing = CharacterCasing.Upper };

    /// <summary>
    /// Nome da empresa ou do fundo.
    /// </summary>
    private readonly TextBox _empresa = new() { MaxLength = 200 };

    /// <summary>
    /// Tipo do ativo: ação ou fundo imobiliário.
    /// </summary>
    private readonly ComboBox _tipoAtivo = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    /// <summary>
    /// Setor (ações) ou tipo de fundo (FIIs); opcional.
    /// </summary>
    private readonly TextBox _tipoSetor = new() { MaxLength = 100 };

    /// <summary>
    /// Preço atual, em R$.
    /// </summary>
    private readonly CaixaDeCentavos _precoAtual = new();

    /// <summary>
    /// Liquidez diária, em R$.
    /// </summary>
    private readonly CaixaDeCentavos _liquidez = new();

    /// <summary>
    /// Margem EBIT, em %.
    /// </summary>
    private readonly CaixaDeCentavos _margemEbit = new() { AceitaNegativo = true };

    /// <summary>
    /// EV/EBIT.
    /// </summary>
    private readonly CaixaDeCentavos _evEbit = new() { AceitaNegativo = true };

    private readonly Button _salvar = new() { Text = "Salvar", Width = 120, Height = 36 };

    /// <summary>
    /// Os campos na ordem em que o ENTER os percorre.
    /// </summary>
    private readonly Control[] _campos;

    private readonly Label _ajuda;

    private readonly Button _buscar = new() { Text = "Buscar na fonte", Width = 150, Height = 36 };

    /// <summary>Andamento e resultado da consulta à fonte.</summary>
    private readonly Label _situacao = new()
    {
        AutoSize = true, MaximumSize = new Size(570, 0), Margin = new Padding(3, 8, 3, 0), ForeColor = Color.DarkOrange
    };

    /// <summary>Cancelado quando a janela fecha, para abandonar a consulta em andamento.</summary>
    private readonly CancellationTokenSource _cancelamento = new();

    /// <summary>Verdadeiro quando não há consulta: edição de um ticker ou fonte que não consulta.</summary>
    private bool _semConsulta;

    /// <summary>Onde procurar o ticker; <c>null</c> na atualização.</summary>
    private readonly IFonteDeTickers? _fonte;

    /// <summary>Se o <see cref="Ticker"/> foi lido da fonte, e não digitado.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool VeioDaFonte { get; private set; }

    /// <summary>Tipo selecionado quando a janela abre.</summary>
    private readonly int _tipoInicial = Tipo_Ativo_Model.IdAcao;

    /// <summary>
    /// Na atualização, o texto com que cada número foi aberto. Número que não muda conta como não informado,
    /// para o valor gravado (que pode ter mais de duas casas) não ser trocado pelo arredondado da tela.
    /// </summary>
    private readonly Dictionary<CaixaDeCentavos, string> _abertoCom = new();

    /// <summary>
    /// O ticker validado, disponível depois que a janela fecha com <see cref="DialogResult.OK"/>.
    /// </summary>
    public Ticker_Model? Ticker { get; private set; }

    /// <summary>
    /// Abre a janela para adicionar um ticker, consultando antes a fonte, se ela permitir.
    /// </summary>
    /// <param name="fonte">Fonte escolhida na aba Tickers.</param>
    /// <param name="tipos">Tipos de ativo a oferecer (os visíveis).</param>
    /// <param name="codigo">Código já definido, que não pode ser trocado; <c>null</c> para o usuário digitar.</param>
    public Frm_TickerManual(IFonteDeTickers fonte, IEnumerable<Tipo_Ativo_Model> tipos, string? codigo = null) : this()
    {
        _fonte = fonte;
        PrepararTipos(tipos);

        if (codigo is not null)
        {
            _ticker.Text = codigo;
            _ticker.ReadOnly = true;
            _ticker.TabStop = false;
        }

        const string numeros = "Os números são preenchidos a partir dos centavos (digite 515 para 5,15) e \"-\" torna "
            + "negativos a margem e o EV/EBIT; campos em branco ou em 0,00 mantêm o valor atual de um ticker já existente.";

        if (fonte.PermiteConsulta)
        {
            var passo = codigo is null ? "Escolha o tipo, digite o ticker" : $"{codigo} ainda não está cadastrado. Escolha o tipo";
            _ajuda.Text = $"{passo} e tecle ENTER: se ele existir em {fonte.Nome}, os dados "
                        + $"vêm de lá. Senão, os campos são liberados. {numeros}";
            return;
        }

        _semConsulta = true;
        _buscar.Visible = false;
        _ajuda.Text = $"A fonte {fonte.Nome} não consulta um ticker isolado: preencha os dados. {numeros}";
        LiberarCampos(true);
    }

    /// <summary>
    /// Monta os campos: um rótulo e uma caixa por linha, um texto de ajuda e os botões Salvar e Cancelar.
    /// </summary>
    private Frm_TickerManual()
    {
        Icon = IconeDoPrograma.Obter();
        Text = "Adicionar ticker manualmente";
        Font = new Font("Arial", 11F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(620, 560);

        _tipoAtivo.DisplayMember = nameof(Tipo_Ativo_Model.Nome);
        _tipoAtivo.ValueMember = nameof(Tipo_Ativo_Model.Id);

        var tabela = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(14)
        };
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        AdicionarLinha(tabela, "Tipo do ativo:", _tipoAtivo);
        AdicionarLinha(tabela, "Ticker:", _ticker);
        AdicionarLinha(tabela, "Empresa:", _empresa);
        AdicionarLinha(tabela, "Tipo / Setor:", _tipoSetor);
        AdicionarLinha(tabela, "Preço atual (R$):", _precoAtual);
        AdicionarLinha(tabela, "Liquidez diária (R$):", _liquidez);
        AdicionarLinha(tabela, "Margem EBIT (%):", _margemEbit);
        AdicionarLinha(tabela, "EV/EBIT:", _evEbit);

        tabela.Controls.Add(_situacao, 0, tabela.RowCount);
        tabela.SetColumnSpan(_situacao, 2);
        tabela.RowCount++;

        _ajuda = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(570, 0),
            Font = new Font("Arial", 9.5F),
            ForeColor = Color.DimGray,
            Margin = new Padding(3, 10, 3, 3)
        };
        tabela.Controls.Add(_ajuda, 0, tabela.RowCount);
        tabela.SetColumnSpan(_ajuda, 2);
        tabela.RowCount++;

        _salvar.Click += Salvar_Click;
        var cancelar = new Button { Text = "Cancelar", Width = 120, Height = 36, DialogResult = DialogResult.Cancel };
        var botoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 56,
            Padding = new Padding(10, 10, 10, 0)
        };
        botoes.Controls.Add(cancelar);
        botoes.Controls.Add(_salvar);
        botoes.Controls.Add(_buscar);

        Controls.Add(tabela);
        Controls.Add(botoes);

        CancelButton = cancelar;

        _campos = [_tipoAtivo, _ticker, _empresa, _tipoSetor, _precoAtual, _liquidez, _margemEbit, _evEbit];

        _buscar.Click += async (_, _) => await BuscarAsync();
        _ticker.TextChanged += (_, _) => ExigirNovaConsulta();
        _tipoAtivo.SelectedIndexChanged += (_, _) => ExigirNovaConsulta();
        LiberarCampos(false);
        ActiveControl = _tipoAtivo;
    }

    /// <summary>
    /// Abre a janela para atualizar um ticker que já existe: campos preenchidos e código bloqueado.
    /// </summary>
    /// <param name="existente">Ticker a atualizar; se o tipo dele está oculto, ele continua na lista.</param>
    /// <param name="tipos">Tipos de ativo a oferecer (os visíveis).</param>
    public Frm_TickerManual(Ticker_Model existente, IEnumerable<Tipo_Ativo_Model> tipos) : this()
    {
        var oferecidos = tipos.ToList();
        if (existente.TipoAtivo is { } atual && oferecidos.All(t => t.Id != atual.Id))
            oferecidos.Add(atual);
        PrepararTipos(oferecidos);

        _semConsulta = true;
        LiberarCampos(true);
        _buscar.Visible = false;
        Text = $"Atualizar {existente.Ticker}";
        _ajuda.Text = "Os números são preenchidos a partir dos centavos (digite 515 para 5,15); \"-\" torna negativos a margem e o EV/EBIT. "
                    + "Só o que você alterar substitui o valor gravado (Tipo/Setor em branco e números em 0,00 mantêm o atual). "
                    + "Ao salvar, o ticker passa a ter fonte manual e conta como atualizado hoje.";

        _ticker.Text = existente.Ticker;
        _ticker.ReadOnly = true;
        _ticker.TabStop = false;
        _empresa.Text = existente.Empresa;
        _tipoInicial = existente.TipoAtivoId;
        _tipoSetor.Text = existente.Tipo_Setor;

        Abrir(_precoAtual, existente.PrecoAtual);
        Abrir(_liquidez, existente.Liquidez_Diaria);
        Abrir(_margemEbit, existente.EFICIENCIA_Margem_EBIT);
        Abrir(_evEbit, existente.VALUATION_EV_EBIT);

        ActiveControl = _empresa;
    }

    /// <summary>
    /// O tipo só pode ser selecionado aqui: antes de a janela ser exibida a lista ainda não está ligada aos dados
    /// e a seleção seria ignorada.
    /// </summary>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _tipoAtivo.SelectedValue = _tipoInicial;
    }

    private void Abrir(CaixaDeCentavos campo, decimal? valor)
    {
        campo.Preencher(valor);
        _abertoCom[campo] = campo.Text;
    }

    /// <summary>
    /// Id do tipo selecionado na lista.
    /// </summary>
    private int TipoEscolhido => _tipoAtivo.SelectedValue is int tipo ? tipo : Tipo_Ativo_Model.IdAcao;

    /// <summary>
    /// Preenche a lista de tipos. A seleção só pode ser feita em <see cref="OnLoad"/>, quando a lista já está ligada.
    /// </summary>
    /// <param name="tipos">Tipos a oferecer, na ordem em que aparecem.</param>
    private void PrepararTipos(IEnumerable<Tipo_Ativo_Model> tipos) => _tipoAtivo.DataSource = tipos.ToList();

    /// <summary>Libera (ou bloqueia) o preenchimento manual dos demais campos.</summary>
    private void LiberarCampos(bool liberar)
    {
        foreach (var controle in new Control[] { _empresa, _tipoSetor, _precoAtual, _liquidez, _margemEbit, _evEbit, _salvar })
            controle.Enabled = liberar;
        AcceptButton = liberar ? _salvar : _buscar;
    }

    /// <summary>Mudou o tipo ou o código: o que a fonte respondeu não vale mais.</summary>
    private void ExigirNovaConsulta()
    {
        if (_semConsulta)
            return;

        _situacao.Text = string.Empty;
        LiberarCampos(false);
    }

    /// <summary>
    /// Bloqueia a busca e avisa enquanto a fonte é consultada.
    /// </summary>
    /// <param name="emCurso">Verdadeiro enquanto a consulta está em andamento.</param>
    private void Consultando(bool emCurso)
    {
        _tipoAtivo.Enabled = _ticker.Enabled = _buscar.Enabled = !emCurso;
        UseWaitCursor = emCurso;
        _situacao.Text = emCurso ? $"Consultando {_fonte?.Nome}..." : string.Empty;
    }

    /// <summary>
    /// Procura o ticker na fonte. Encontrado, fecha com os dados lidos; não encontrado (ou tipo que a fonte não
    /// atende), libera o preenchimento manual. Se a fonte não pôde ser consultada, pergunta antes de liberar.
    /// </summary>
    private async Task BuscarAsync()
    {
        if (_fonte is null || _semConsulta)
            return;

        var codigo = _ticker.Text.Trim().ToUpperInvariant();
        if (!CadastroManualDeTicker.CodigoValido(codigo))
        {
            MessageBox.Show(this,
                $"Ticker: informe de {CadastroManualDeTicker.TamanhoMinimoTicker} a {CadastroManualDeTicker.TamanhoMaximoTicker} "
                + "letras ou números, sem espaços (ex.: PETR4).",
                "Dados inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _ticker.Focus();
            return;
        }

        var tipo = TipoEscolhido;
        var nomeTipo = (_tipoAtivo.SelectedItem as Tipo_Ativo_Model)?.Nome ?? "este tipo";
        if (!_fonte.TiposAtendidos.Contains(tipo))
        {
            _situacao.Text = $"{_fonte.Nome} não tem dados de \"{nomeTipo}\". Preencha os dados.";
            LiberarCampos(true);
            ActiveControl = _empresa;
            return;
        }

        if (!_fonte.Preparar(this))
            return;

        LiberarCampos(false);
        Consultando(true);

        Ticker_Model? encontrado = null;
        string? falha = null;
        try
        {
            encontrado = await _fonte.ConsultarAsync(codigo, tipo, _cancelamento.Token);
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidDataException or IOException or OperationCanceledException)
        {
            falha = ex.Message;
        }

        // A janela foi fechada enquanto a fonte respondia.
        if (_cancelamento.IsCancellationRequested)
            return;

        Consultando(false);

        if (encontrado is not null)
        {
            Ticker = encontrado;
            VeioDaFonte = true;
            DialogResult = DialogResult.OK;
            return;
        }

        if (falha is not null && MessageBox.Show(this,
                $"Não foi possível consultar {_fonte.Nome}: {falha}\n\nCadastrar manualmente mesmo assim?",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            _ticker.Focus();
            return;
        }

        _situacao.Text = falha is null
            ? $"{codigo} não foi encontrado em {_fonte.Nome} no tipo \"{nomeTipo}\". Confira o tipo e o código ou preencha os dados."
            : $"Sem a consulta a {_fonte.Nome}. Preencha os dados.";
        LiberarCampos(true);
        ActiveControl = _empresa;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _cancelamento.Cancel();
        base.OnFormClosed(e);
    }

    /// <summary>
    /// ENTER em um campo passa para o próximo; no último (EV/EBIT) vale como "Salvar": inclui o ticker ou,
    /// se ele já existe, segue para a confirmação da atualização.
    /// </summary>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        var indice = Array.IndexOf(_campos, ActiveControl);

        // Com a lista do tipo aberta, o ENTER só escolhe o item.
        if (keyData != Keys.Enter || indice < 0 || _tipoAtivo.DroppedDown)
            return base.ProcessDialogKey(keyData);

        if (_campos[indice] == _ticker && !_empresa.Enabled)
            _buscar.PerformClick();
        else if (indice == _campos.Length - 1)
            _salvar.PerformClick();
        else
            _campos[indice + 1].Focus();

        return true;
    }

    /// <summary>
    /// Acrescenta à tabela uma linha com o rótulo na primeira coluna e o controle de entrada na segunda.
    /// </summary>
    /// <param name="tabela">Tabela de campos.</param>
    /// <param name="rotulo">Texto do rótulo.</param>
    /// <param name="controle">Controle de entrada.</param>
    private static void AdicionarLinha(TableLayoutPanel tabela, string rotulo, Control controle)
    {
        controle.Dock = DockStyle.Fill;
        tabela.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tabela.Controls.Add(
            new Label { Text = rotulo, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft },
            0, tabela.RowCount);
        tabela.Controls.Add(controle, 1, tabela.RowCount);
        tabela.RowCount++;
    }

    /// <summary>
    /// Monta os dados a partir do que foi digitado nos campos.
    /// </summary>
    /// <returns>Os dados digitados, ainda sem validação.</returns>
    public DadosTickerManual LerCampos() => new(
        _ticker.Text,
        _empresa.Text,
        TipoEscolhido,
        _tipoSetor.Text,
        Informado(_precoAtual),
        Informado(_liquidez),
        Informado(_margemEbit),
        Informado(_evEbit));

    /// <summary>
    /// Zero (o campo começa em 0,00) e, na atualização, número não alterado contam como não informados:
    /// assim o valor gravado é mantido.
    /// </summary>
    private string Informado(CaixaDeCentavos campo) =>
        campo.Zerado || _abertoCom.GetValueOrDefault(campo) == campo.Text ? string.Empty : campo.Text;

    /// <summary>
    /// Clique em Salvar: valida os campos. Havendo erros, mostra todos e mantém a janela aberta; do contrário, guarda o
    /// ticker em <see cref="Ticker"/> e fecha com OK.
    /// </summary>
    private void Salvar_Click(object? sender, EventArgs e)
    {
        var validacao = CadastroManualDeTicker.Validar(LerCampos());
        if (!validacao.Valido)
        {
            MessageBox.Show(this, string.Join(Environment.NewLine, validacao.Erros),
                "Dados inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Ticker = validacao.Ticker;
        DialogResult = DialogResult.OK;
    }
}
