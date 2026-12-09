using System.ComponentModel;
using System.Globalization;

namespace GerenciadorDeInvestimentos.Controles;

/// <summary>
/// Campo de número com casas decimais fixas, preenchido da direita para a esquerda. Com as duas casas padrão,
/// "1" vira 0,01, "15" vira 0,15 e "515" vira 5,15, com ponto de milhar. Nunca fica vazio: sem dígitos, mostra 0,00.
/// </summary>
public class CaixaDeCentavos : TextBox
{
    private const int MaximoDeDigitos = 15;

    private static readonly CultureInfo Cultura = new("pt-BR");

    private int _casasDecimais = 2;

    /// <summary>Último texto já formatado.</summary>
    private string _anterior = string.Empty;

    public CaixaDeCentavos() => Preencher(null);

    /// <summary>Quantidade de casas decimais. Alterá-la zera o campo.</summary>
    [DefaultValue(2)]
    public int CasasDecimais
    {
        get => _casasDecimais;
        set
        {
            _casasDecimais = value;
            Preencher(null);
        }
    }

    private string Formato => $"N{CasasDecimais}";

    /// <summary>Se a tecla "-" torna o número negativo (e, repetida, positivo de novo).</summary>
    [DefaultValue(false)]
    public bool AceitaNegativo { get; set; }

    /// <summary>Verdadeiro quando o número mostrado é zero.</summary>
    [Browsable(false)]
    public bool Zerado => !Text.Any(c => c is >= '1' and <= '9');

    /// <summary>Escreve um número já conhecido; <c>null</c> mostra zero.</summary>
    public void Preencher(decimal? valor) => Text = (valor ?? 0m).ToString(Formato, Cultura);

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);
        if (e.Handled || char.IsControl(e.KeyChar))
            return;

        if (char.IsAsciiDigit(e.KeyChar))
        {
            // Os dígitos entram sempre pela direita, onde quer que o cursor esteja.
            if (SelectionLength == 0)
                SelectionStart = TextLength;
            return;
        }

        e.Handled = true;
        if (e.KeyChar == '-' && AceitaNegativo)
        {
            Text = Text.StartsWith('-') ? Text[1..] : "-" + Text;
            SelectionStart = TextLength;
        }
    }

    /// <summary>Reformata o que foi digitado ou colado; os eventos só veem o texto já formatado.</summary>
    protected override void OnTextChanged(EventArgs e)
    {
        var formatado = Formatar(Text);
        if (formatado != Text)
        {
            Text = formatado; // volta a passar por aqui, já formatado
            SelectionStart = TextLength;
            return;
        }

        _anterior = formatado;
        base.OnTextChanged(e);
    }

    private string Formatar(string texto)
    {
        var digitos = new string(texto.Where(char.IsAsciiDigit).ToArray()).TrimStart('0');
        if (digitos.Length > MaximoDeDigitos)
            return _anterior;

        var numero = digitos.Length == 0 ? 0m : decimal.Parse(digitos, CultureInfo.InvariantCulture);
        for (var casa = 0; casa < CasasDecimais; casa++)
            numero /= 10m;

        var sinal = AceitaNegativo && texto.Contains('-') ? "-" : string.Empty;
        return sinal + numero.ToString(Formato, Cultura);
    }
}
