using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// Janela que pergunta a Corretora (e o número, opcional) de uma nota criada a partir do Rebalanceamento.
/// Montada em código. Não grava nada.
/// </summary>
public sealed class Frm_CorretoraDaNota : Form
{
    /// <summary>
    /// A última Corretora escolhida nesta execução do programa, oferecida já selecionada da próxima vez.
    /// </summary>
    private static int _ultimaCorretoraId;

    private readonly ComboBox _corretora = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _numero = new() { MaxLength = 30 };

    /// <summary>
    /// Monta a janela.
    /// </summary>
    /// <param name="corretoras">As Corretoras visíveis; deve haver ao menos uma.</param>
    public Frm_CorretoraDaNota(List<Corretora_Model> corretoras)
    {
        Icon = IconeDoPrograma.Obter();
        Text = "Criar nota de corretagem";
        Font = new Font("Arial", 11F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(380, 160);

        _corretora.DataSource = corretoras;
        _corretora.DisplayMember = nameof(Corretora_Model.Nome);
        _corretora.ValueMember = nameof(Corretora_Model.Id);
        if (corretoras.Any(c => c.Id == _ultimaCorretoraId))
            _corretora.SelectedValue = _ultimaCorretoraId;

        Controls.Add(new Label { Text = "Corretora:", AutoSize = true, Location = new Point(14, 22) });
        Controls.Add(new Label { Text = "Número da nota:", AutoSize = true, Location = new Point(14, 62) });
        _corretora.SetBounds(150, 18, 210, 26);
        _numero.SetBounds(150, 58, 210, 26);
        Controls.AddRange([_corretora, _numero]);

        var criar = new Button { Text = "Criar", DialogResult = DialogResult.OK, Location = new Point(170, 110), Size = new Size(90, 32) };
        var cancelar = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(270, 110), Size = new Size(90, 32) };
        Controls.AddRange([criar, cancelar]);
        AcceptButton = criar;
        CancelButton = cancelar;
    }

    /// <summary>
    /// Id da Corretora escolhida.
    /// </summary>
    public int CorretoraId
    {
        get
        {
            var id = _corretora.SelectedValue is int escolhido ? escolhido : 0;
            _ultimaCorretoraId = id;
            return id;
        }
    }

    /// <summary>
    /// Número digitado; em branco se o usuário não informou.
    /// </summary>
    public string Numero => _numero.Text;
}
