#nullable disable
namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

partial class AbaNotaCorretagem
{
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Libera os recursos do controle.
    /// </summary>
    /// <param name="disposing">Verdadeiro se os recursos gerenciados devem ser liberados.</param>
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
        DataGridViewCellStyle estiloComprado = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloVendido = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloLixeira = new DataGridViewCellStyle();
        Notas_Topo_Painel = new FlowLayoutPanel();
        Notas_Corretora_Label = new Label();
        Notas_Corretora_ComboBox = new ComboBox();
        Notas_Adicionar_Btn = new Button();
        Notas_ExportarExcel_Btn = new Button();
        Notas_DataGridView = new DataGridView();
        Notas_AtualizadoEm_Coluna = new DataGridViewTextBoxColumn();
        Notas_Data_Coluna = new DataGridViewTextBoxColumn();
        Notas_Corretora_Coluna = new DataGridViewTextBoxColumn();
        Notas_TotalComprado_Coluna = new DataGridViewTextBoxColumn();
        Notas_TotalVendido_Coluna = new DataGridViewTextBoxColumn();
        Notas_Excluir_Coluna = new DataGridViewButtonColumn();
        Notas_ExportarNota_Coluna = new DataGridViewButtonColumn();
        Notas_Topo_Painel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)Notas_DataGridView).BeginInit();
        SuspendLayout();
        //
        // Notas_Topo_Painel
        //
        Notas_Topo_Painel.Controls.Add(Notas_Corretora_Label);
        Notas_Topo_Painel.Controls.Add(Notas_Corretora_ComboBox);
        Notas_Topo_Painel.Controls.Add(Notas_Adicionar_Btn);
        Notas_Topo_Painel.Controls.Add(Notas_ExportarExcel_Btn);
        Notas_Topo_Painel.Dock = DockStyle.Top;
        Notas_Topo_Painel.Location = new Point(0, 0);
        Notas_Topo_Painel.Name = "Notas_Topo_Painel";
        Notas_Topo_Painel.Padding = new Padding(6, 6, 0, 0);
        Notas_Topo_Painel.Size = new Size(1466, 48);
        Notas_Topo_Painel.TabIndex = 0;
        //
        // Notas_Corretora_Label
        //
        Notas_Corretora_Label.AutoSize = true;
        Notas_Corretora_Label.Margin = new Padding(3, 8, 3, 0);
        Notas_Corretora_Label.Name = "Notas_Corretora_Label";
        Notas_Corretora_Label.TabIndex = 0;
        Notas_Corretora_Label.Text = "Corretora:";
        //
        // Notas_Corretora_ComboBox
        //
        Notas_Corretora_ComboBox.DisplayMember = "Nome";
        Notas_Corretora_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Notas_Corretora_ComboBox.FormattingEnabled = true;
        Notas_Corretora_ComboBox.Name = "Notas_Corretora_ComboBox";
        Notas_Corretora_ComboBox.Size = new Size(200, 25);
        Notas_Corretora_ComboBox.TabIndex = 1;
        Notas_Corretora_ComboBox.SelectedIndexChanged += Notas_Corretora_ComboBox_SelectedIndexChanged;
        //
        // Notas_Adicionar_Btn
        //
        Notas_Adicionar_Btn.AutoSize = true;
        Notas_Adicionar_Btn.Margin = new Padding(24, 0, 3, 0);
        Notas_Adicionar_Btn.Name = "Notas_Adicionar_Btn";
        Notas_Adicionar_Btn.Size = new Size(130, 30);
        Notas_Adicionar_Btn.TabIndex = 2;
        Notas_Adicionar_Btn.Text = "Adicionar nota";
        Notas_Adicionar_Btn.UseVisualStyleBackColor = true;
        Notas_Adicionar_Btn.Click += Notas_Adicionar_Btn_Click;
        //
        // Notas_ExportarExcel_Btn
        //
        Notas_ExportarExcel_Btn.AutoSize = true;
        Notas_ExportarExcel_Btn.Name = "Notas_ExportarExcel_Btn";
        Notas_ExportarExcel_Btn.Size = new Size(150, 30);
        Notas_ExportarExcel_Btn.TabIndex = 3;
        Notas_ExportarExcel_Btn.Text = "Exportar para Excel";
        Notas_ExportarExcel_Btn.UseVisualStyleBackColor = true;
        Notas_ExportarExcel_Btn.Click += Notas_ExportarExcel_Btn_Click;
        //
        // Notas_DataGridView
        //
        Notas_DataGridView.AllowUserToAddRows = false;
        Notas_DataGridView.AllowUserToDeleteRows = false;
        Notas_DataGridView.AllowUserToResizeRows = false;
        Notas_DataGridView.AutoGenerateColumns = false;
        Notas_DataGridView.BackgroundColor = SystemColors.Window;
        Notas_DataGridView.Columns.AddRange(new DataGridViewColumn[] {
            Notas_AtualizadoEm_Coluna, Notas_Data_Coluna, Notas_Corretora_Coluna,
            Notas_TotalComprado_Coluna, Notas_TotalVendido_Coluna, Notas_ExportarNota_Coluna, Notas_Excluir_Coluna });
        Notas_DataGridView.Dock = DockStyle.Fill;
        Notas_DataGridView.Location = new Point(0, 48);
        Notas_DataGridView.MultiSelect = false;
        Notas_DataGridView.Name = "Notas_DataGridView";
        Notas_DataGridView.ReadOnly = true;
        Notas_DataGridView.RowHeadersVisible = false;
        Notas_DataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        Notas_DataGridView.Size = new Size(1466, 473);
        Notas_DataGridView.TabIndex = 1;
        Notas_DataGridView.CellContentClick += Notas_DataGridView_CellContentClick;
        Notas_DataGridView.CellDoubleClick += Notas_DataGridView_CellDoubleClick;
        Notas_DataGridView.ColumnHeaderMouseClick += Notas_DataGridView_ColumnHeaderMouseClick;
        Notas_DataGridView.ColumnWidthChanged += Notas_DataGridView_ColumnWidthChanged;
        //
        // Notas_AtualizadoEm_Coluna
        //
        Notas_AtualizadoEm_Coluna.DataPropertyName = "AtualizadoEm";
        Notas_AtualizadoEm_Coluna.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        Notas_AtualizadoEm_Coluna.HeaderText = "Atualizado em";
        Notas_AtualizadoEm_Coluna.Name = "Notas_AtualizadoEm_Coluna";
        Notas_AtualizadoEm_Coluna.SortMode = DataGridViewColumnSortMode.Programmatic;
        Notas_AtualizadoEm_Coluna.Width = 160;
        //
        // Notas_Data_Coluna
        //
        Notas_Data_Coluna.DataPropertyName = "Data";
        Notas_Data_Coluna.DefaultCellStyle.Format = "dd/MM/yyyy";
        Notas_Data_Coluna.HeaderText = "Data";
        Notas_Data_Coluna.Name = "Notas_Data_Coluna";
        Notas_Data_Coluna.SortMode = DataGridViewColumnSortMode.Programmatic;
        Notas_Data_Coluna.Width = 120;
        //
        // Notas_Corretora_Coluna
        //
        Notas_Corretora_Coluna.DataPropertyName = "Corretora";
        Notas_Corretora_Coluna.HeaderText = "Corretora";
        Notas_Corretora_Coluna.Name = "Notas_Corretora_Coluna";
        Notas_Corretora_Coluna.SortMode = DataGridViewColumnSortMode.Programmatic;
        Notas_Corretora_Coluna.Width = 220;
        //
        // Notas_TotalComprado_Coluna
        //
        estiloComprado.Alignment = DataGridViewContentAlignment.MiddleRight;
        estiloComprado.ForeColor = Color.FromArgb(0, 70, 190);
        estiloComprado.Format = "C2";
        Notas_TotalComprado_Coluna.DataPropertyName = "TotalComprado";
        Notas_TotalComprado_Coluna.DefaultCellStyle = estiloComprado;
        Notas_TotalComprado_Coluna.HeaderText = "Total comprado";
        Notas_TotalComprado_Coluna.Name = "Notas_TotalComprado_Coluna";
        Notas_TotalComprado_Coluna.SortMode = DataGridViewColumnSortMode.Programmatic;
        Notas_TotalComprado_Coluna.Width = 160;
        //
        // Notas_TotalVendido_Coluna
        //
        estiloVendido.Alignment = DataGridViewContentAlignment.MiddleRight;
        estiloVendido.ForeColor = Color.FromArgb(190, 0, 0);
        estiloVendido.Format = "C2";
        Notas_TotalVendido_Coluna.DataPropertyName = "TotalVendido";
        Notas_TotalVendido_Coluna.DefaultCellStyle = estiloVendido;
        Notas_TotalVendido_Coluna.HeaderText = "Total vendido";
        Notas_TotalVendido_Coluna.Name = "Notas_TotalVendido_Coluna";
        Notas_TotalVendido_Coluna.SortMode = DataGridViewColumnSortMode.Programmatic;
        Notas_TotalVendido_Coluna.Width = 160;
        //
        // Notas_ExportarNota_Coluna
        //
        Notas_ExportarNota_Coluna.DefaultCellStyle = estiloLixeira;
        Notas_ExportarNota_Coluna.FlatStyle = FlatStyle.Flat;
        Notas_ExportarNota_Coluna.HeaderText = "Excel";
        Notas_ExportarNota_Coluna.Name = "Notas_ExportarNota_Coluna";
        Notas_ExportarNota_Coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        Notas_ExportarNota_Coluna.Text = "\U0001F4CA";
        Notas_ExportarNota_Coluna.ToolTipText = "Exportar esta nota para o Excel";
        Notas_ExportarNota_Coluna.UseColumnTextForButtonValue = true;
        Notas_ExportarNota_Coluna.Width = 70;
        //
        // Notas_Excluir_Coluna
        //
        estiloLixeira.Alignment = DataGridViewContentAlignment.MiddleCenter;
        estiloLixeira.Font = new Font("Segoe UI Symbol", 11F);
        Notas_Excluir_Coluna.DefaultCellStyle = estiloLixeira;
        Notas_Excluir_Coluna.FlatStyle = FlatStyle.Flat;
        Notas_Excluir_Coluna.HeaderText = "";
        Notas_Excluir_Coluna.Name = "Notas_Excluir_Coluna";
        Notas_Excluir_Coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        Notas_Excluir_Coluna.Text = "\U0001F5D1";
        Notas_Excluir_Coluna.ToolTipText = "Excluir a nota";
        Notas_Excluir_Coluna.UseColumnTextForButtonValue = true;
        Notas_Excluir_Coluna.Width = 60;
        //
        // AbaNotaCorretagem
        //
        Controls.Add(Notas_DataGridView);
        Controls.Add(Notas_Topo_Painel);
        Font = new Font("Arial", 11F);
        Name = "AbaNotaCorretagem";
        Size = new Size(1466, 521);
        Notas_Topo_Painel.ResumeLayout(false);
        Notas_Topo_Painel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)Notas_DataGridView).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private FlowLayoutPanel Notas_Topo_Painel;
    private Label Notas_Corretora_Label;
    private ComboBox Notas_Corretora_ComboBox;
    private Button Notas_Adicionar_Btn;
    private Button Notas_ExportarExcel_Btn;
    private DataGridView Notas_DataGridView;
    private DataGridViewTextBoxColumn Notas_AtualizadoEm_Coluna;
    private DataGridViewTextBoxColumn Notas_Data_Coluna;
    private DataGridViewTextBoxColumn Notas_Corretora_Coluna;
    private DataGridViewTextBoxColumn Notas_TotalComprado_Coluna;
    private DataGridViewTextBoxColumn Notas_TotalVendido_Coluna;
    private DataGridViewButtonColumn Notas_ExportarNota_Coluna;
    private DataGridViewButtonColumn Notas_Excluir_Coluna;
}
