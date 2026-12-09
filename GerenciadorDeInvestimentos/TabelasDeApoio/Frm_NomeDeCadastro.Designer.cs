#nullable disable
namespace GerenciadorDeInvestimentos.TabelasDeApoio;

partial class Frm_NomeDeCadastro
{
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Libera os recursos usados pela janela.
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

    #region Windows Form Designer generated code

    /// <summary>
    /// Cria os controles. Mantido pelo designer.
    /// </summary>
    private void InitializeComponent()
    {
        Cadastro_Nome_Label = new Label();
        Cadastro_Nome_TextBox = new TextBox();
        Cadastro_Salvar_Btn = new Button();
        Cadastro_Cancelar_Btn = new Button();
        SuspendLayout();
        //
        // Cadastro_Nome_Label
        //
        Cadastro_Nome_Label.AutoSize = true;
        Cadastro_Nome_Label.Location = new Point(12, 15);
        Cadastro_Nome_Label.Name = "Cadastro_Nome_Label";
        Cadastro_Nome_Label.TabIndex = 0;
        Cadastro_Nome_Label.Text = "Nome:";
        //
        // Cadastro_Nome_TextBox
        //
        Cadastro_Nome_TextBox.Location = new Point(70, 12);
        Cadastro_Nome_TextBox.MaxLength = 60;
        Cadastro_Nome_TextBox.Name = "Cadastro_Nome_TextBox";
        Cadastro_Nome_TextBox.Size = new Size(278, 23);
        Cadastro_Nome_TextBox.TabIndex = 1;
        //
        // Cadastro_Salvar_Btn
        //
        Cadastro_Salvar_Btn.DialogResult = DialogResult.OK;
        Cadastro_Salvar_Btn.Location = new Point(162, 52);
        Cadastro_Salvar_Btn.Name = "Cadastro_Salvar_Btn";
        Cadastro_Salvar_Btn.Size = new Size(90, 30);
        Cadastro_Salvar_Btn.TabIndex = 2;
        Cadastro_Salvar_Btn.Text = "Salvar";
        Cadastro_Salvar_Btn.UseVisualStyleBackColor = true;
        //
        // Cadastro_Cancelar_Btn
        //
        Cadastro_Cancelar_Btn.DialogResult = DialogResult.Cancel;
        Cadastro_Cancelar_Btn.Location = new Point(258, 52);
        Cadastro_Cancelar_Btn.Name = "Cadastro_Cancelar_Btn";
        Cadastro_Cancelar_Btn.Size = new Size(90, 30);
        Cadastro_Cancelar_Btn.TabIndex = 3;
        Cadastro_Cancelar_Btn.Text = "Cancelar";
        Cadastro_Cancelar_Btn.UseVisualStyleBackColor = true;
        //
        // Frm_NomeDeCadastro
        //
        AcceptButton = Cadastro_Salvar_Btn;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = Cadastro_Cancelar_Btn;
        ClientSize = new Size(360, 94);
        Controls.Add(Cadastro_Nome_Label);
        Controls.Add(Cadastro_Nome_TextBox);
        Controls.Add(Cadastro_Salvar_Btn);
        Controls.Add(Cadastro_Cancelar_Btn);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "Frm_NomeDeCadastro";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Shown += Frm_NomeDeCadastro_Shown;
        VisibleChanged += Frm_NomeDeCadastro_VisibleChanged;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label Cadastro_Nome_Label;
    private TextBox Cadastro_Nome_TextBox;
    private Button Cadastro_Salvar_Btn;
    private Button Cadastro_Cancelar_Btn;
}
