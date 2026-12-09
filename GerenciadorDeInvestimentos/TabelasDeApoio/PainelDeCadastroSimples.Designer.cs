#nullable disable
namespace GerenciadorDeInvestimentos.TabelasDeApoio;

partial class PainelDeCadastroSimples
{
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Libera os recursos usados pelo painel.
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
        Cadastro_Barra_FlowLayout = new FlowLayoutPanel();
        Cadastro_Adicionar_Btn = new Button();
        Cadastro_Editar_Btn = new Button();
        Cadastro_Excluir_Btn = new Button();
        Cadastro_Ocultar_Btn = new Button();
        Cadastro_MostrarOcultas_CheckBox = new CheckBox();
        Cadastro_DataGridView = new DataGridView();
        Cadastro_Nome_Coluna = new DataGridViewTextBoxColumn();
        Cadastro_Oculta_Coluna = new DataGridViewCheckBoxColumn();
        Cadastro_Barra_FlowLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)Cadastro_DataGridView).BeginInit();
        SuspendLayout();
        //
        // Cadastro_Barra_FlowLayout
        //
        Cadastro_Barra_FlowLayout.Controls.Add(Cadastro_Adicionar_Btn);
        Cadastro_Barra_FlowLayout.Controls.Add(Cadastro_Editar_Btn);
        Cadastro_Barra_FlowLayout.Controls.Add(Cadastro_Excluir_Btn);
        Cadastro_Barra_FlowLayout.Controls.Add(Cadastro_Ocultar_Btn);
        Cadastro_Barra_FlowLayout.Controls.Add(Cadastro_MostrarOcultas_CheckBox);
        Cadastro_Barra_FlowLayout.Dock = DockStyle.Top;
        Cadastro_Barra_FlowLayout.Location = new Point(0, 0);
        Cadastro_Barra_FlowLayout.Name = "Cadastro_Barra_FlowLayout";
        Cadastro_Barra_FlowLayout.Size = new Size(1266, 48);
        Cadastro_Barra_FlowLayout.TabIndex = 0;
        //
        // Cadastro_Adicionar_Btn
        //
        Cadastro_Adicionar_Btn.Location = new Point(6, 6);
        Cadastro_Adicionar_Btn.Margin = new Padding(6);
        Cadastro_Adicionar_Btn.Name = "Cadastro_Adicionar_Btn";
        Cadastro_Adicionar_Btn.Size = new Size(120, 34);
        Cadastro_Adicionar_Btn.TabIndex = 0;
        Cadastro_Adicionar_Btn.Text = "Adicionar";
        Cadastro_Adicionar_Btn.UseVisualStyleBackColor = true;
        Cadastro_Adicionar_Btn.Click += Cadastro_Adicionar_Btn_Click;
        //
        // Cadastro_Editar_Btn
        //
        Cadastro_Editar_Btn.Enabled = false;
        Cadastro_Editar_Btn.Location = new Point(138, 6);
        Cadastro_Editar_Btn.Margin = new Padding(6);
        Cadastro_Editar_Btn.Name = "Cadastro_Editar_Btn";
        Cadastro_Editar_Btn.Size = new Size(120, 34);
        Cadastro_Editar_Btn.TabIndex = 1;
        Cadastro_Editar_Btn.Text = "Editar";
        Cadastro_Editar_Btn.UseVisualStyleBackColor = true;
        Cadastro_Editar_Btn.Click += Cadastro_Editar_Btn_Click;
        //
        // Cadastro_Excluir_Btn
        //
        Cadastro_Excluir_Btn.Enabled = false;
        Cadastro_Excluir_Btn.Location = new Point(270, 6);
        Cadastro_Excluir_Btn.Margin = new Padding(6);
        Cadastro_Excluir_Btn.Name = "Cadastro_Excluir_Btn";
        Cadastro_Excluir_Btn.Size = new Size(120, 34);
        Cadastro_Excluir_Btn.TabIndex = 2;
        Cadastro_Excluir_Btn.Text = "Excluir";
        Cadastro_Excluir_Btn.UseVisualStyleBackColor = true;
        Cadastro_Excluir_Btn.Click += Cadastro_Excluir_Btn_Click;
        //
        // Cadastro_Ocultar_Btn
        //
        Cadastro_Ocultar_Btn.Enabled = false;
        Cadastro_Ocultar_Btn.Location = new Point(402, 6);
        Cadastro_Ocultar_Btn.Margin = new Padding(6);
        Cadastro_Ocultar_Btn.Name = "Cadastro_Ocultar_Btn";
        Cadastro_Ocultar_Btn.Size = new Size(120, 34);
        Cadastro_Ocultar_Btn.TabIndex = 3;
        Cadastro_Ocultar_Btn.Text = "Ocultar";
        Cadastro_Ocultar_Btn.UseVisualStyleBackColor = true;
        Cadastro_Ocultar_Btn.Click += Cadastro_Ocultar_Btn_Click;
        //
        // Cadastro_MostrarOcultas_CheckBox
        //
        Cadastro_MostrarOcultas_CheckBox.AutoSize = true;
        Cadastro_MostrarOcultas_CheckBox.Location = new Point(540, 13);
        Cadastro_MostrarOcultas_CheckBox.Margin = new Padding(12, 13, 6, 6);
        Cadastro_MostrarOcultas_CheckBox.Name = "Cadastro_MostrarOcultas_CheckBox";
        Cadastro_MostrarOcultas_CheckBox.TabIndex = 4;
        Cadastro_MostrarOcultas_CheckBox.Text = "Mostrar ocultas";
        Cadastro_MostrarOcultas_CheckBox.UseVisualStyleBackColor = true;
        Cadastro_MostrarOcultas_CheckBox.CheckedChanged += Cadastro_MostrarOcultas_CheckBox_CheckedChanged;
        //
        // Cadastro_DataGridView
        //
        Cadastro_DataGridView.AllowUserToAddRows = false;
        Cadastro_DataGridView.AllowUserToDeleteRows = false;
        Cadastro_DataGridView.AllowUserToResizeRows = false;
        Cadastro_DataGridView.BackgroundColor = SystemColors.Window;
        Cadastro_DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        Cadastro_DataGridView.Columns.AddRange(new DataGridViewColumn[] { Cadastro_Nome_Coluna, Cadastro_Oculta_Coluna });
        Cadastro_DataGridView.Dock = DockStyle.Fill;
        Cadastro_DataGridView.Location = new Point(0, 48);
        Cadastro_DataGridView.MultiSelect = false;
        Cadastro_DataGridView.Name = "Cadastro_DataGridView";
        Cadastro_DataGridView.ReadOnly = true;
        Cadastro_DataGridView.RowHeadersVisible = false;
        Cadastro_DataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        Cadastro_DataGridView.Size = new Size(1266, 473);
        Cadastro_DataGridView.TabIndex = 1;
        Cadastro_DataGridView.CellDoubleClick += Cadastro_DataGridView_CellDoubleClick;
        Cadastro_DataGridView.SelectionChanged += Cadastro_DataGridView_SelectionChanged;
        //
        // Cadastro_Nome_Coluna
        //
        Cadastro_Nome_Coluna.DataPropertyName = "Nome";
        Cadastro_Nome_Coluna.HeaderText = "Nome";
        Cadastro_Nome_Coluna.Name = "Cadastro_Nome_Coluna";
        Cadastro_Nome_Coluna.ReadOnly = true;
        Cadastro_Nome_Coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        Cadastro_Nome_Coluna.Width = 400;
        //
        // Cadastro_Oculta_Coluna
        //
        Cadastro_Oculta_Coluna.DataPropertyName = "Oculto";
        Cadastro_Oculta_Coluna.HeaderText = "Oculta";
        Cadastro_Oculta_Coluna.Name = "Cadastro_Oculta_Coluna";
        Cadastro_Oculta_Coluna.ReadOnly = true;
        Cadastro_Oculta_Coluna.Visible = false;
        Cadastro_Oculta_Coluna.Width = 90;
        //
        // PainelDeCadastroSimples
        //
        // O controle que preenche o espaço entra antes do que se encosta na borda.
        Controls.Add(Cadastro_DataGridView);
        Controls.Add(Cadastro_Barra_FlowLayout);
        Font = new Font("Arial", 11F);
        Name = "PainelDeCadastroSimples";
        Size = new Size(1266, 521);
        Cadastro_Barra_FlowLayout.ResumeLayout(false);
        Cadastro_Barra_FlowLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)Cadastro_DataGridView).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private FlowLayoutPanel Cadastro_Barra_FlowLayout;
    private Button Cadastro_Adicionar_Btn;
    private Button Cadastro_Editar_Btn;
    private Button Cadastro_Excluir_Btn;
    private Button Cadastro_Ocultar_Btn;
    private CheckBox Cadastro_MostrarOcultas_CheckBox;
    private DataGridView Cadastro_DataGridView;
    private DataGridViewTextBoxColumn Cadastro_Nome_Coluna;
    private DataGridViewCheckBoxColumn Cadastro_Oculta_Coluna;
}
