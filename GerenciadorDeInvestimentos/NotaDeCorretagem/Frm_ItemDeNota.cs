using GerenciadorDeInvestimentos.Controles;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// Janela que pede um Item para a nota: o Ticker (entre os cadastrados), se foi compra ou venda, o valor unitário
/// e a quantidade. Montada em código, como <c>Frm_TickerManual</c>. Não grava nada.
/// </summary>
public sealed class Frm_ItemDeNota : Form
{
    /// <summary>
    /// Os Tickers que podem ser escolhidos.
    /// </summary>
    private readonly List<Ticker_Model> _tickers;

    /// <summary>
    /// Campo do código do Ticker, com sugestão enquanto se digita.
    /// </summary>
    private readonly ComboBox _ticker = new() { DropDownStyle = ComboBoxStyle.DropDown };

    /// <summary>
    /// Escolha entre compra e venda.
    /// </summary>
    private readonly ComboBox _operacao = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    /// <summary>
    /// Valor de cada unidade, em reais, digitado a partir dos centavos ("1" vira 0,01 e "515" vira 5,15).
    /// </summary>
    private readonly CaixaDeCentavos _valor = new() { TextAlign = HorizontalAlignment.Right };

    /// <summary>
    /// Quantidade.
    /// </summary>
    private readonly NumericUpDown _quantidade = new() { DecimalPlaces = 0, Maximum = 1000000000, ThousandsSeparator = true };

    /// <summary>
    /// Monta a janela.
    /// </summary>
    /// <param name="tickers">Os Tickers cadastrados, que são as opções do campo do código.</param>
    /// <param name="operacaoInicial">Compra ou venda já selecionada.</param>
    public Frm_ItemDeNota(List<Ticker_Model> tickers, TipoOperacaoItem operacaoInicial)
    {
        _tickers = tickers;
        Icon = IconeDoPrograma.Obter();
        Text = "Adicionar item à nota";
        Font = new Font("Arial", 11F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(380, 250);

        _ticker.Items.AddRange(tickers.Select(t => (object)t.Ticker).ToArray());
        _ticker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        _ticker.AutoCompleteSource = AutoCompleteSource.ListItems;
        _ticker.SelectedIndexChanged += (_, _) => SugerirValor();
        _ticker.Leave += (_, _) => SugerirValor();

        _operacao.Items.AddRange(["Compra", "Venda"]);
        _operacao.SelectedIndex = operacaoInicial == TipoOperacaoItem.Venda ? 1 : 0;

        var linhas = new (string Titulo, Control Campo)[]
        {
            ("Ticker:", _ticker), ("Operação:", _operacao), ("Valor unitário:", _valor), ("Quantidade:", _quantidade)
        };
        for (var i = 0; i < linhas.Length; i++)
        {
            Controls.Add(new Label { Text = linhas[i].Titulo, AutoSize = true, Location = new Point(14, 22 + i * 45) });
            linhas[i].Campo.Location = new Point(150, 18 + i * 45);
            linhas[i].Campo.Width = 210;
            Controls.Add(linhas[i].Campo);
        }

        var salvar = new Button { Text = "Adicionar", DialogResult = DialogResult.None, Location = new Point(170, 205), Size = new Size(95, 32) };
        var cancelar = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(270, 205), Size = new Size(90, 32) };
        salvar.Click += (_, _) => Confirmar();
        Controls.Add(salvar);
        Controls.Add(cancelar);
        AcceptButton = salvar;
        CancelButton = cancelar;
    }

    /// <summary>
    /// O Ticker escolhido; só vale depois de a janela fechar com OK.
    /// </summary>
    public Ticker_Model? TickerEscolhido => TickerDigitado();

    /// <summary>
    /// Se foi compra ou venda.
    /// </summary>
    public TipoOperacaoItem Operacao => _operacao.SelectedIndex == 1 ? TipoOperacaoItem.Venda : TipoOperacaoItem.Compra;

    /// <summary>
    /// Valor de cada unidade, em reais.
    /// </summary>
    public decimal ValorUnitario => NumeroBrasileiroHelper.ParaDecimal(_valor.Text) ?? 0;

    /// <summary>
    /// Quantidade comprada ou vendida.
    /// </summary>
    public decimal Quantidade => _quantidade.Value;

    /// <summary>
    /// Procura, entre os cadastrados, o Ticker cujo código foi digitado.
    /// </summary>
    /// <returns>O Ticker, ou <c>null</c> se o código não é de nenhum cadastrado.</returns>
    private Ticker_Model? TickerDigitado()
    {
        var codigo = _ticker.Text.Trim();
        return _tickers.FirstOrDefault(t => string.Equals(t.Ticker, codigo, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Ao escolher um Ticker, sugere o preço atual dele como valor unitário (o usuário pode trocar).
    /// </summary>
    private void SugerirValor()
    {
        if (TickerDigitado()?.PrecoAtual is { } preco && preco >= 0)
            _valor.Preencher(Math.Round(preco, 2));
    }

    /// <summary>
    /// Valida o que foi informado e, estando tudo certo, fecha a janela com OK.
    /// </summary>
    private void Confirmar()
    {
        if (TickerDigitado() is null)
        {
            MessageBox.Show(this, "Escolha um ticker cadastrado na aba Tickers.");
            return;
        }

        if (_quantidade.Value <= 0)
        {
            MessageBox.Show(this, "Informe a quantidade.");
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
