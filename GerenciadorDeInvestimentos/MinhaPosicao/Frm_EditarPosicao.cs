using GerenciadorDeInvestimentos.Controles;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.MinhaPosicao;

/// <summary>
/// Janela que corrige o preço médio e a quantidade de uma posição. Montada em código, como <c>Frm_TickerManual</c>.
/// Não grava nada: quem a abre lê <see cref="PrecoMedio"/> e <see cref="Quantidade"/> e grava.
/// </summary>
internal sealed class Frm_EditarPosicao : Form
{
    /// <summary>A posição editada, com os valores de antes.</summary>
    private readonly PosicaoAtual_Model _posicao;

    /// <summary>Preço médio, digitado a partir dos centavos.</summary>
    private readonly CaixaDeCentavos _preco = new() { TextAlign = HorizontalAlignment.Right };

    /// <summary>Quantidade, inteira.</summary>
    private readonly CaixaDeInteiro _quantidade = new() { TextAlign = HorizontalAlignment.Right };

    /// <summary>O que o campo do preço mostrava ao abrir (o preço médio pode ter mais de 2 casas).</summary>
    private readonly string _precoInicial;

    /// <summary>O que o campo da quantidade mostrava ao abrir.</summary>
    private readonly string _quantidadeInicial;

    /// <summary>
    /// Monta a janela com os valores atuais da posição.
    /// </summary>
    /// <param name="posicao">A posição a corrigir.</param>
    public Frm_EditarPosicao(PosicaoAtual_Model posicao)
    {
        _posicao = posicao;
        Icon = IconeDoPrograma.Obter();
        Text = $"Atualizar posição - {posicao.TickerCodigo}";
        Font = new Font("Arial", 11F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(380, 200);

        _preco.Preencher(posicao.PrecoMedio);
        _quantidade.Text = posicao.Qtd.ToString("0");
        _precoInicial = _preco.Text;
        _quantidadeInicial = _quantidade.Text;

        var linhas = new (string Titulo, Control Campo)[]
        {
            ("Ticker:", new Label { Text = posicao.TickerCodigo, AutoSize = true, Font = new Font("Arial", 11F, FontStyle.Bold) }),
            ("Preço médio R$:", _preco),
            ("Quantidade:", _quantidade)
        };
        for (var i = 0; i < linhas.Length; i++)
        {
            Controls.Add(new Label { Text = linhas[i].Titulo, AutoSize = true, Location = new Point(14, 24 + i * 45) });
            linhas[i].Campo.Location = new Point(170, 20 + i * 45);
            if (linhas[i].Campo is not Label)
                linhas[i].Campo.Width = 190;
            Controls.Add(linhas[i].Campo);
        }

        var salvar = new Button { Text = "Salvar", Location = new Point(190, 155), Size = new Size(85, 32) };
        var cancelar = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(280, 155), Size = new Size(85, 32) };
        salvar.Click += (_, _) => Confirmar();
        Controls.Add(salvar);
        Controls.Add(cancelar);
        AcceptButton = salvar;
        CancelButton = cancelar;
    }

    /// <summary>
    /// O novo preço médio. Se o campo não foi mexido, devolve o valor original, sem arredondá-lo para 2 casas.
    /// </summary>
    public decimal PrecoMedio => _preco.Text == _precoInicial
        ? _posicao.PrecoMedio
        : NumeroBrasileiroHelper.ParaDecimal(_preco.Text) ?? 0;

    /// <summary>
    /// A nova quantidade. Se o campo não foi mexido, devolve o valor original.
    /// </summary>
    public decimal Quantidade => _quantidade.Text == _quantidadeInicial
        ? _posicao.Qtd
        : NumeroBrasileiroHelper.ParaDecimal(_quantidade.Text) ?? 0;

    /// <summary>
    /// Valida o que foi informado e, estando tudo certo, fecha a janela com OK.
    /// </summary>
    private void Confirmar()
    {
        if (PrecoMedio <= 0)
        {
            MessageBox.Show(this, "Informe um preço médio maior que zero.");
            return;
        }

        if (Quantidade <= 0)
        {
            MessageBox.Show(this, "Informe uma quantidade maior que zero. Para tirar a posição, use a lixeira.");
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
