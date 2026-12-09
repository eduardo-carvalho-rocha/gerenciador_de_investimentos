#nullable disable
namespace GerenciadorDeInvestimentos.TabelasDeApoio;

partial class AbaConfiguracoes
{
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Libera os recursos usados pela aba.
    /// </summary>
    /// <param name="disposing">Verdadeiro para liberar também os recursos gerenciados.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary>
    /// Cria os controles. Mantido pelo designer.
    /// </summary>
    private void InitializeComponent()
    {
        Configuracoes_Menu_ListBox = new ListBox();
        Configuracoes_Corretoras_Painel = new GerenciadorDeInvestimentos.TabelasDeApoio.PainelDeCadastroSimples();
        Configuracoes_TiposDeAtivo_Painel = new GerenciadorDeInvestimentos.TabelasDeApoio.PainelDeCadastroSimples();
        Configuracoes_Custos_Painel = new GerenciadorDeInvestimentos.TabelasDeApoio.PainelDeCadastroSimples();
        SuspendLayout();
        //
        // Configuracoes_Menu_ListBox
        //
        Configuracoes_Menu_ListBox.Dock = DockStyle.Left;
        Configuracoes_Menu_ListBox.IntegralHeight = false;
        Configuracoes_Menu_ListBox.ItemHeight = 17;
        Configuracoes_Menu_ListBox.Items.AddRange(new object[] { "Corretora", "Tipo de ativo", "Custo da nota" });
        Configuracoes_Menu_ListBox.Location = new Point(0, 0);
        Configuracoes_Menu_ListBox.Name = "Configuracoes_Menu_ListBox";
        Configuracoes_Menu_ListBox.Size = new Size(200, 521);
        Configuracoes_Menu_ListBox.TabIndex = 0;
        Configuracoes_Menu_ListBox.SelectedIndexChanged += Configuracoes_Menu_ListBox_SelectedIndexChanged;
        //
        // Configuracoes_Cadastro_Painel
        //
        Configuracoes_Corretoras_Painel.Dock = DockStyle.Fill;
        Configuracoes_Corretoras_Painel.Location = new Point(200, 0);
        Configuracoes_Corretoras_Painel.Name = "Configuracoes_Corretoras_Painel";
        Configuracoes_Corretoras_Painel.Size = new Size(1266, 521);
        Configuracoes_Corretoras_Painel.TabIndex = 1;
        //
        // Configuracoes_TiposDeAtivo_Painel
        //
        Configuracoes_TiposDeAtivo_Painel.Dock = DockStyle.Fill;
        Configuracoes_TiposDeAtivo_Painel.Location = new Point(200, 0);
        Configuracoes_TiposDeAtivo_Painel.Name = "Configuracoes_TiposDeAtivo_Painel";
        Configuracoes_TiposDeAtivo_Painel.Size = new Size(1266, 521);
        Configuracoes_TiposDeAtivo_Painel.TabIndex = 2;
        Configuracoes_TiposDeAtivo_Painel.Visible = false;
        //
        // Configuracoes_Custos_Painel
        //
        Configuracoes_Custos_Painel.Dock = DockStyle.Fill;
        Configuracoes_Custos_Painel.Location = new Point(200, 0);
        Configuracoes_Custos_Painel.Name = "Configuracoes_Custos_Painel";
        Configuracoes_Custos_Painel.Size = new Size(1266, 521);
        Configuracoes_Custos_Painel.TabIndex = 3;
        Configuracoes_Custos_Painel.Visible = false;
        //
        // AbaConfiguracoes
        //
        // O controle que preenche o espaço entra antes do que se encosta na borda.
        Controls.Add(Configuracoes_Custos_Painel);
        Controls.Add(Configuracoes_TiposDeAtivo_Painel);
        Controls.Add(Configuracoes_Corretoras_Painel);
        Controls.Add(Configuracoes_Menu_ListBox);
        Font = new Font("Arial", 11F);
        Name = "AbaConfiguracoes";
        Size = new Size(1466, 521);
        ResumeLayout(false);
    }

    #endregion

    private ListBox Configuracoes_Menu_ListBox;
    private GerenciadorDeInvestimentos.TabelasDeApoio.PainelDeCadastroSimples Configuracoes_Corretoras_Painel;
    private GerenciadorDeInvestimentos.TabelasDeApoio.PainelDeCadastroSimples Configuracoes_TiposDeAtivo_Painel;
    private GerenciadorDeInvestimentos.TabelasDeApoio.PainelDeCadastroSimples Configuracoes_Custos_Painel;
}
