using GerenciadorDeInvestimentos.Helper;

namespace GerenciadorDeInvestimentos.TabelasDeApoio;

/// <summary>
/// Janela que pede o nome de um registro de uma tabela de apoio, para adicionar ou editar. Não valida nem grava.
/// </summary>
public partial class Frm_NomeDeCadastro : Form
{
    /// <summary>
    /// Cria a janela.
    /// </summary>
    /// <param name="titulo">Título da janela.</param>
    /// <param name="nome">Nome já preenchido; vazio para um registro novo.</param>
    /// <param name="tituloDaOpcao">Rótulo da escolha extra; ignorado se <paramref name="opcoes"/> for vazia.</param>
    /// <param name="opcoes">Escolhas extras do registro (uma lista suspensa abaixo do nome); vazia para não mostrar.</param>
    /// <param name="opcaoInicial">Posição da escolha que começa selecionada.</param>
    public Frm_NomeDeCadastro(
        string titulo, string nome, string tituloDaOpcao, IReadOnlyList<string> opcoes, int opcaoInicial)
    {
        InitializeComponent();
        Icon = IconeDoPrograma.Obter();
        Text = titulo;
        Cadastro_Nome_TextBox.Text = nome;

        if (opcoes.Count > 0)
            AdicionarOpcoes(tituloDaOpcao, opcoes, opcaoInicial);
    }

    /// <summary>
    /// Cria a lista suspensa da escolha extra e desce os botões para abrir espaço para ela.
    /// </summary>
    /// <param name="titulo">Rótulo do campo.</param>
    /// <param name="opcoes">Escolhas oferecidas.</param>
    /// <param name="opcaoInicial">Posição da escolha selecionada.</param>
    private void AdicionarOpcoes(string titulo, IReadOnlyList<string> opcoes, int opcaoInicial)
    {
        var rotulo = new Label { AutoSize = true, Location = new Point(12, 50), Text = $"{titulo}:" };
        _opcoes = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(70, 47),
            Size = new Size(278, 23),
            TabIndex = 2
        };
        _opcoes.Items.AddRange(opcoes.Cast<object>().ToArray());
        _opcoes.SelectedIndex = Math.Clamp(opcaoInicial, 0, opcoes.Count - 1);

        Cadastro_Salvar_Btn.Top += 35;
        Cadastro_Cancelar_Btn.Top += 35;
        ClientSize = new Size(ClientSize.Width, ClientSize.Height + 35);
        Controls.Add(rotulo);
        Controls.Add(_opcoes);
    }

    /// <summary>
    /// A lista suspensa da escolha extra; <c>null</c> se a tabela não tem.
    /// </summary>
    private ComboBox? _opcoes;

    /// <summary>
    /// Posição da escolha extra selecionada; 0 se a tabela não tem.
    /// </summary>
    public int Opcao => _opcoes?.SelectedIndex ?? 0;

    /// <summary>
    /// O nome como foi digitado.
    /// </summary>
    public string Nome => Cadastro_Nome_TextBox.Text;

    /// <summary>
    /// Cada vez que a janela aparece, o foco vai para o nome, com o texto selecionado.
    /// </summary>
    /// <param name="sender">A janela.</param>
    /// <param name="e">Dados do evento.</param>
    private void Frm_NomeDeCadastro_Shown(object? sender, EventArgs e) => FocarNome();

    /// <summary>
    /// Também ao reaparecer depois de um nome recusado, quando <see cref="Form.Shown"/> não dispara de novo.
    /// </summary>
    /// <param name="sender">A janela.</param>
    /// <param name="e">Dados do evento.</param>
    private void Frm_NomeDeCadastro_VisibleChanged(object? sender, EventArgs e)
    {
        if (Visible)
            FocarNome();
    }

    /// <summary>
    /// Põe o foco no campo do nome e seleciona o texto.
    /// </summary>
    private void FocarNome()
    {
        ActiveControl = Cadastro_Nome_TextBox;
        Cadastro_Nome_TextBox.SelectAll();
    }
}
