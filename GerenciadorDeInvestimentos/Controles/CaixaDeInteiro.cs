namespace GerenciadorDeInvestimentos.Controles;

/// <summary>Campo que só aceita número inteiro não negativo, digitado ou colado.</summary>
public class CaixaDeInteiro : TextBox
{
    /// <summary>Cabe sempre em um <see cref="int"/>.</summary>
    private const int MaximoDeDigitos = 9;

    public CaixaDeInteiro() => MaxLength = MaximoDeDigitos;

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);
        if (!char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar))
            e.Handled = true;
    }

    protected override void OnTextChanged(EventArgs e)
    {
        var digitos = new string(Text.Where(char.IsAsciiDigit).Take(MaximoDeDigitos).ToArray());
        if (digitos != Text)
        {
            // Colar "1,5" não pode virar 15 em silêncio: fica só a parte inteira.
            Text = new string(Text.TakeWhile(c => c != ',').Where(char.IsAsciiDigit).Take(MaximoDeDigitos).ToArray());
            SelectionStart = TextLength;
            return;
        }

        base.OnTextChanged(e);
    }
}
