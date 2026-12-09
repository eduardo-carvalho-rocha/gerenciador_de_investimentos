#nullable disable
namespace GerenciadorDeInvestimentos.Consolidados;

partial class AbaConsolidados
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
        DataGridViewCellStyle estiloNumero = new DataGridViewCellStyle();
        Consolidados_TableLayout = new TableLayoutPanel();
        Consolidados_Esquerda_Panel = new Panel();
        Consolidados_DataGridView = new DataGridView();
        Consolidados_Nome_Coluna = new DataGridViewTextBoxColumn();
        Consolidados_Alvo_Coluna = new DataGridViewTextBoxColumn();
        Consolidados_ValorAtual_Coluna = new DataGridViewTextBoxColumn();
        Consolidados_PercentualAtual_Coluna = new DataGridViewTextBoxColumn();
        Consolidados_Necessario_Coluna = new DataGridViewTextBoxColumn();
        Consolidados_Observacoes_Label = new Label();
        Consolidados_Grafico = new GraficoDePizza();
        Consolidados_TableLayout.SuspendLayout();
        Consolidados_Esquerda_Panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)Consolidados_DataGridView).BeginInit();
        SuspendLayout();
        //
        // Consolidados_TableLayout
        //
        Consolidados_TableLayout.ColumnCount = 2;
        Consolidados_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        Consolidados_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        Consolidados_TableLayout.Controls.Add(Consolidados_Esquerda_Panel, 0, 0);
        Consolidados_TableLayout.Controls.Add(Consolidados_Grafico, 1, 0);
        Consolidados_TableLayout.Dock = DockStyle.Fill;
        Consolidados_TableLayout.Location = new Point(0, 0);
        Consolidados_TableLayout.Name = "Consolidados_TableLayout";
        Consolidados_TableLayout.RowCount = 1;
        Consolidados_TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Consolidados_TableLayout.Size = new Size(1466, 521);
        Consolidados_TableLayout.TabIndex = 0;
        //
        // Consolidados_Esquerda_Panel
        //
        // O controle que preenche o espaço entra antes do que se encosta na borda.
        Consolidados_Esquerda_Panel.Controls.Add(Consolidados_DataGridView);
        Consolidados_Esquerda_Panel.Controls.Add(Consolidados_Observacoes_Label);
        Consolidados_Esquerda_Panel.Dock = DockStyle.Fill;
        Consolidados_Esquerda_Panel.Location = new Point(3, 3);
        Consolidados_Esquerda_Panel.Name = "Consolidados_Esquerda_Panel";
        Consolidados_Esquerda_Panel.Size = new Size(800, 515);
        Consolidados_Esquerda_Panel.TabIndex = 0;
        //
        // Consolidados_DataGridView
        //
        Consolidados_DataGridView.AllowUserToAddRows = false;
        Consolidados_DataGridView.AllowUserToDeleteRows = false;
        Consolidados_DataGridView.AllowUserToResizeRows = false;
        Consolidados_DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        Consolidados_DataGridView.BackgroundColor = SystemColors.Window;
        Consolidados_DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        Consolidados_DataGridView.Columns.AddRange(new DataGridViewColumn[] { Consolidados_Nome_Coluna, Consolidados_Alvo_Coluna, Consolidados_ValorAtual_Coluna, Consolidados_PercentualAtual_Coluna, Consolidados_Necessario_Coluna });
        Consolidados_DataGridView.Dock = DockStyle.Fill;
        Consolidados_DataGridView.Location = new Point(0, 0);
        Consolidados_DataGridView.MultiSelect = false;
        Consolidados_DataGridView.Name = "Consolidados_DataGridView";
        Consolidados_DataGridView.ReadOnly = true;
        Consolidados_DataGridView.RowHeadersVisible = false;
        Consolidados_DataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        Consolidados_DataGridView.Size = new Size(800, 415);
        Consolidados_DataGridView.TabIndex = 0;
        //
        // estiloNumero
        //
        estiloNumero.Alignment = DataGridViewContentAlignment.MiddleRight;
        //
        // Consolidados_Nome_Coluna
        //
        Consolidados_Nome_Coluna.FillWeight = 150F;
        Consolidados_Nome_Coluna.HeaderText = "Nome";
        Consolidados_Nome_Coluna.Name = "Consolidados_Nome_Coluna";
        Consolidados_Nome_Coluna.ReadOnly = true;
        Consolidados_Nome_Coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // Consolidados_Alvo_Coluna
        //
        Consolidados_Alvo_Coluna.DefaultCellStyle = estiloNumero;
        Consolidados_Alvo_Coluna.FillWeight = 70F;
        Consolidados_Alvo_Coluna.HeaderText = "% Alvo";
        Consolidados_Alvo_Coluna.Name = "Consolidados_Alvo_Coluna";
        Consolidados_Alvo_Coluna.ReadOnly = true;
        Consolidados_Alvo_Coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // Consolidados_ValorAtual_Coluna
        //
        Consolidados_ValorAtual_Coluna.DefaultCellStyle = estiloNumero;
        Consolidados_ValorAtual_Coluna.HeaderText = "R$ Atual";
        Consolidados_ValorAtual_Coluna.Name = "Consolidados_ValorAtual_Coluna";
        Consolidados_ValorAtual_Coluna.ReadOnly = true;
        Consolidados_ValorAtual_Coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // Consolidados_PercentualAtual_Coluna
        //
        Consolidados_PercentualAtual_Coluna.DefaultCellStyle = estiloNumero;
        Consolidados_PercentualAtual_Coluna.FillWeight = 70F;
        Consolidados_PercentualAtual_Coluna.HeaderText = "% Atual";
        Consolidados_PercentualAtual_Coluna.Name = "Consolidados_PercentualAtual_Coluna";
        Consolidados_PercentualAtual_Coluna.ReadOnly = true;
        Consolidados_PercentualAtual_Coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // Consolidados_Necessario_Coluna
        //
        Consolidados_Necessario_Coluna.DefaultCellStyle = estiloNumero;
        Consolidados_Necessario_Coluna.HeaderText = "R$ Necessário";
        Consolidados_Necessario_Coluna.Name = "Consolidados_Necessario_Coluna";
        Consolidados_Necessario_Coluna.ReadOnly = true;
        Consolidados_Necessario_Coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // Consolidados_Observacoes_Label
        //
        Consolidados_Observacoes_Label.Dock = DockStyle.Bottom;
        Consolidados_Observacoes_Label.Location = new Point(0, 415);
        Consolidados_Observacoes_Label.Name = "Consolidados_Observacoes_Label";
        Consolidados_Observacoes_Label.Padding = new Padding(0, 8, 0, 0);
        Consolidados_Observacoes_Label.Size = new Size(800, 100);
        Consolidados_Observacoes_Label.TabIndex = 1;
        //
        // Consolidados_Grafico
        //
        Consolidados_Grafico.Dock = DockStyle.Fill;
        Consolidados_Grafico.Location = new Point(809, 3);
        Consolidados_Grafico.Name = "Consolidados_Grafico";
        Consolidados_Grafico.Size = new Size(654, 515);
        Consolidados_Grafico.TabIndex = 1;
        //
        // AbaConsolidados
        //
        Controls.Add(Consolidados_TableLayout);
        Font = new Font("Arial", 11F);
        Name = "AbaConsolidados";
        Size = new Size(1466, 521);
        Consolidados_TableLayout.ResumeLayout(false);
        Consolidados_Esquerda_Panel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)Consolidados_DataGridView).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel Consolidados_TableLayout;
    private Panel Consolidados_Esquerda_Panel;
    private DataGridView Consolidados_DataGridView;
    private DataGridViewTextBoxColumn Consolidados_Nome_Coluna;
    private DataGridViewTextBoxColumn Consolidados_Alvo_Coluna;
    private DataGridViewTextBoxColumn Consolidados_ValorAtual_Coluna;
    private DataGridViewTextBoxColumn Consolidados_PercentualAtual_Coluna;
    private DataGridViewTextBoxColumn Consolidados_Necessario_Coluna;
    private Label Consolidados_Observacoes_Label;
    private GraficoDePizza Consolidados_Grafico;
}
