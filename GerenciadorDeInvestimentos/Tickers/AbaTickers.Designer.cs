#nullable disable
namespace GerenciadorDeInvestimentos.Tickers;

partial class AbaTickers
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        Tickers_TableLayout = new TableLayoutPanel();
        Tickers_Panel = new Panel();
        Tickers_Botoes_TableLayout = new TableLayoutPanel();
        Tickers_Fonte_Label = new Label();
        Tickers_Fonte_ComboBox = new ComboBox();
        Tickers_Importar_Flow = new FlowLayoutPanel();
        Tickers_Cancelar_Btn = new Button();
        Tickers_RestaurarPadrao_Btn = new Button();
        Tickers_AdicionarManual_Btn = new Button();
        Tickers_Progresso_ProgressBar = new ProgressBar();
        Tickers_Status_Label = new Label();
        Tickers_DataGridView = new DataGridView();
        Ticker = new DataGridViewTextBoxColumn();
        Empresa = new DataGridViewTextBoxColumn();
        TipoAtivoNome = new DataGridViewTextBoxColumn();
        DataGridViewCellStyle estiloCabecalho = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloCelula = new DataGridViewCellStyle();
        Tickers_Campos_TreeView = new TreeView();
        Tickers_ExportarExcel_Btn = new Button();
        Tickers_Filtro_TableLayout = new TableLayoutPanel();
        Tickers_Filtro_Label = new Label();
        Tickers_Filtro_TextBox = new TextBox();
        Tickers_FiltroTipo_Label = new Label();
        Tickers_FiltroTipo_ComboBox = new ComboBox();
        Tickers_FiltroTipoSetor_Label = new Label();
        Tickers_FiltroTipoSetor_ComboBox = new ComboBox();
        SuspendLayout();
        Tickers_TableLayout.SuspendLayout();
        Tickers_Panel.SuspendLayout();
        Tickers_Botoes_TableLayout.SuspendLayout();
        Tickers_Filtro_TableLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)Tickers_DataGridView).BeginInit();
        //
        // Tickers_TableLayout
        //
        Tickers_TableLayout.ColumnCount = 2;
        Tickers_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Tickers_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
        Tickers_TableLayout.Controls.Add(Tickers_Panel, 0, 0);
        Tickers_TableLayout.SetColumnSpan(Tickers_Panel, 2);
        Tickers_TableLayout.Controls.Add(Tickers_DataGridView, 0, 1);
        Tickers_TableLayout.SetRowSpan(Tickers_DataGridView, 3);
        Tickers_TableLayout.Controls.Add(Tickers_RestaurarPadrao_Btn, 1, 1);
        Tickers_TableLayout.Controls.Add(Tickers_Campos_TreeView, 1, 2);
        Tickers_TableLayout.Controls.Add(Tickers_ExportarExcel_Btn, 1, 3);
        Tickers_TableLayout.Controls.Add(Tickers_Filtro_TableLayout, 0, 4);
        Tickers_TableLayout.SetColumnSpan(Tickers_Filtro_TableLayout, 2);
        Tickers_TableLayout.Dock = DockStyle.Fill;
        Tickers_TableLayout.Location = new Point(3, 3);
        Tickers_TableLayout.Name = "Tickers_TableLayout";
        Tickers_TableLayout.RowCount = 5;
        Tickers_TableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        Tickers_TableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        Tickers_TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Tickers_TableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        Tickers_TableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        Tickers_TableLayout.Size = new Size(1414, 521);
        Tickers_TableLayout.TabIndex = 0;
        //
        // Tickers_DataGridView
        //
        estiloCabecalho.Alignment = DataGridViewContentAlignment.MiddleCenter;
        estiloCabecalho.BackColor = SystemColors.Control;
        estiloCabecalho.Font = new Font("Arial", 10F, FontStyle.Bold);
        estiloCabecalho.ForeColor = SystemColors.WindowText;
        estiloCabecalho.SelectionBackColor = SystemColors.Highlight;
        estiloCabecalho.SelectionForeColor = SystemColors.HighlightText;
        estiloCabecalho.WrapMode = DataGridViewTriState.True;
        Tickers_DataGridView.ColumnHeadersDefaultCellStyle = estiloCabecalho;
        estiloCelula.Alignment = DataGridViewContentAlignment.MiddleLeft;
        estiloCelula.BackColor = SystemColors.Window;
        estiloCelula.Font = new Font("Arial", 10F);
        estiloCelula.ForeColor = SystemColors.ControlText;
        estiloCelula.SelectionBackColor = SystemColors.Highlight;
        estiloCelula.SelectionForeColor = SystemColors.HighlightText;
        estiloCelula.WrapMode = DataGridViewTriState.False;
        Tickers_DataGridView.DefaultCellStyle = estiloCelula;
        Tickers_DataGridView.AllowUserToAddRows = false;
        Tickers_DataGridView.AllowUserToDeleteRows = false;
        Tickers_DataGridView.AllowUserToOrderColumns = true;
        Tickers_DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        Tickers_DataGridView.ColumnHeadersHeight = 60;
        Tickers_DataGridView.RowTemplate.Height = 30;
        Tickers_DataGridView.Columns.AddRange(new DataGridViewColumn[] { Ticker, Empresa, TipoAtivoNome });
        Tickers_DataGridView.Dock = DockStyle.Fill;
        Tickers_DataGridView.Location = new Point(3, 53);
        Tickers_DataGridView.Name = "Tickers_DataGridView";
        Tickers_DataGridView.DataBindingComplete += Tickers_DataGridView_DataBindingComplete;
        Tickers_DataGridView.CellDoubleClick += Tickers_DataGridView_CellDoubleClick;
        Tickers_DataGridView.ColumnHeaderMouseClick += Tickers_DataGridView_ColumnHeaderMouseClick;
        Tickers_DataGridView.ColumnDisplayIndexChanged += Tickers_DataGridView_ColumnDisplayIndexChanged;
        Tickers_DataGridView.ColumnWidthChanged += Tickers_DataGridView_ColumnWidthChanged;
        Tickers_DataGridView.ReadOnly = true;
        Tickers_DataGridView.Size = new Size(1408, 465);
        Tickers_DataGridView.TabIndex = 1;
        //
        // Ticker
        //
        Ticker.DataPropertyName = "Ticker";
        Ticker.HeaderText = "Ticker";
        Ticker.Name = "Ticker";
        Ticker.ReadOnly = true;
        Ticker.SortMode = DataGridViewColumnSortMode.Programmatic;
        Ticker.Width = 100;
        Ticker.Frozen = true;
        //
        // Empresa
        //
        Empresa.DataPropertyName = "Empresa";
        Empresa.HeaderText = "Empresa";
        Empresa.Name = "Empresa";
        Empresa.ReadOnly = true;
        Empresa.SortMode = DataGridViewColumnSortMode.Programmatic;
        Empresa.Width = 320;
        Empresa.Frozen = true;
        //
        // TipoAtivoNome
        //
        TipoAtivoNome.DataPropertyName = "TipoAtivoNome";
        TipoAtivoNome.HeaderText = "Tipo";
        TipoAtivoNome.Name = "TipoAtivoNome";
        TipoAtivoNome.ReadOnly = true;
        TipoAtivoNome.SortMode = DataGridViewColumnSortMode.Programmatic;
        TipoAtivoNome.Width = 180;
        //
        // Tickers_Campos_TreeView
        //
        Tickers_Campos_TreeView.CheckBoxes = true;
        Tickers_Campos_TreeView.Dock = DockStyle.Fill;
        Tickers_Campos_TreeView.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_Campos_TreeView.HideSelection = false;
        Tickers_Campos_TreeView.Location = new Point(1073, 53);
        Tickers_Campos_TreeView.Name = "Tickers_Campos_TreeView";
        Tickers_Campos_TreeView.ShowNodeToolTips = true;
        Tickers_Campos_TreeView.Size = new Size(334, 465);
        Tickers_Campos_TreeView.TabIndex = 2;
        Tickers_Campos_TreeView.AfterCheck += Tickers_Campos_TreeView_AfterCheck;
        //
        // Tickers_ExportarExcel_Btn
        //
        Tickers_ExportarExcel_Btn.Dock = DockStyle.Fill;
        Tickers_ExportarExcel_Btn.Enabled = false;
        Tickers_ExportarExcel_Btn.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_ExportarExcel_Btn.Name = "Tickers_ExportarExcel_Btn";
        Tickers_ExportarExcel_Btn.TabIndex = 4;
        Tickers_ExportarExcel_Btn.Text = "Exportar Excel";
        Tickers_ExportarExcel_Btn.UseVisualStyleBackColor = true;
        Tickers_ExportarExcel_Btn.Click += Tickers_ExportarExcel_Btn_Click;
        //
        // Tickers_Filtro_TableLayout
        //
        Tickers_Filtro_TableLayout.ColumnCount = 6;
        Tickers_Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        Tickers_Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Tickers_Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
        Tickers_Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        Tickers_Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        Tickers_Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        Tickers_Filtro_TableLayout.Controls.Add(Tickers_Filtro_Label, 0, 0);
        Tickers_Filtro_TableLayout.Controls.Add(Tickers_Filtro_TextBox, 1, 0);
        Tickers_Filtro_TableLayout.Controls.Add(Tickers_FiltroTipo_Label, 2, 0);
        Tickers_Filtro_TableLayout.Controls.Add(Tickers_FiltroTipo_ComboBox, 3, 0);
        Tickers_Filtro_TableLayout.Controls.Add(Tickers_FiltroTipoSetor_Label, 4, 0);
        Tickers_Filtro_TableLayout.Controls.Add(Tickers_FiltroTipoSetor_ComboBox, 5, 0);
        Tickers_Filtro_TableLayout.Dock = DockStyle.Fill;
        Tickers_Filtro_TableLayout.Location = new Point(3, 524);
        Tickers_Filtro_TableLayout.Name = "Tickers_Filtro_TableLayout";
        Tickers_Filtro_TableLayout.RowCount = 1;
        Tickers_Filtro_TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Tickers_Filtro_TableLayout.Size = new Size(1408, 44);
        Tickers_Filtro_TableLayout.TabIndex = 3;
        //
        // Tickers_Filtro_Label
        //
        Tickers_Filtro_Label.Anchor = AnchorStyles.Left;
        Tickers_Filtro_Label.AutoSize = true;
        Tickers_Filtro_Label.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_Filtro_Label.Location = new Point(3, 11);
        Tickers_Filtro_Label.Name = "Tickers_Filtro_Label";
        Tickers_Filtro_Label.Size = new Size(77, 18);
        Tickers_Filtro_Label.TabIndex = 0;
        Tickers_Filtro_Label.Text = "Buscar:";
        //
        // Tickers_Filtro_TextBox
        //
        Tickers_Filtro_TextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Tickers_Filtro_TextBox.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_Filtro_TextBox.Location = new Point(93, 8);
        Tickers_Filtro_TextBox.Name = "Tickers_Filtro_TextBox";
        Tickers_Filtro_TextBox.PlaceholderText = "Digite o ticker ou o nome da empresa";
        Tickers_Filtro_TextBox.Size = new Size(1022, 26);
        Tickers_Filtro_TextBox.TabIndex = 1;
        Tickers_Filtro_TextBox.TextChanged += Tickers_Filtro_TextBox_TextChanged;
        //
        // Tickers_FiltroTipo_Label
        //
        Tickers_FiltroTipo_Label.Anchor = AnchorStyles.Left;
        Tickers_FiltroTipo_Label.AutoSize = true;
        Tickers_FiltroTipo_Label.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_FiltroTipo_Label.Location = new Point(1121, 11);
        Tickers_FiltroTipo_Label.Name = "Tickers_FiltroTipo_Label";
        Tickers_FiltroTipo_Label.Size = new Size(48, 18);
        Tickers_FiltroTipo_Label.TabIndex = 2;
        Tickers_FiltroTipo_Label.Text = "Tipo:";
        //
        // Tickers_FiltroTipo_ComboBox
        //
        Tickers_FiltroTipo_ComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Tickers_FiltroTipo_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Tickers_FiltroTipo_ComboBox.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_FiltroTipo_ComboBox.FormattingEnabled = true;
        Tickers_FiltroTipo_ComboBox.Location = new Point(1191, 8);
        Tickers_FiltroTipo_ComboBox.Name = "Tickers_FiltroTipo_ComboBox";
        Tickers_FiltroTipo_ComboBox.Size = new Size(214, 26);
        Tickers_FiltroTipo_ComboBox.TabIndex = 3;
        Tickers_FiltroTipo_ComboBox.SelectedIndexChanged += Tickers_FiltroTipo_ComboBox_SelectedIndexChanged;
        //
        // Tickers_FiltroTipoSetor_Label
        //
        Tickers_FiltroTipoSetor_Label.Anchor = AnchorStyles.Left;
        Tickers_FiltroTipoSetor_Label.AutoSize = true;
        Tickers_FiltroTipoSetor_Label.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_FiltroTipoSetor_Label.Location = new Point(1411, 11);
        Tickers_FiltroTipoSetor_Label.Name = "Tickers_FiltroTipoSetor_Label";
        Tickers_FiltroTipoSetor_Label.Size = new Size(100, 18);
        Tickers_FiltroTipoSetor_Label.TabIndex = 4;
        Tickers_FiltroTipoSetor_Label.Text = "Tipo/Setor:";
        //
        // Tickers_FiltroTipoSetor_ComboBox
        //
        Tickers_FiltroTipoSetor_ComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Tickers_FiltroTipoSetor_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Tickers_FiltroTipoSetor_ComboBox.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_FiltroTipoSetor_ComboBox.FormattingEnabled = true;
        Tickers_FiltroTipoSetor_ComboBox.Location = new Point(1531, 8);
        Tickers_FiltroTipoSetor_ComboBox.Name = "Tickers_FiltroTipoSetor_ComboBox";
        Tickers_FiltroTipoSetor_ComboBox.Size = new Size(294, 26);
        Tickers_FiltroTipoSetor_ComboBox.TabIndex = 5;
        Tickers_FiltroTipoSetor_ComboBox.SelectedIndexChanged += Tickers_FiltroTipoSetor_ComboBox_SelectedIndexChanged;
        //
        // Tickers_Panel
        //
        Tickers_Panel.Controls.Add(Tickers_Botoes_TableLayout);
        Tickers_Panel.Dock = DockStyle.Fill;
        Tickers_Panel.Location = new Point(3, 3);
        Tickers_Panel.Name = "Tickers_Panel";
        Tickers_Panel.Size = new Size(1408, 44);
        Tickers_Panel.TabIndex = 0;
        //
        // Tickers_Botoes_TableLayout
        //
        Tickers_Botoes_TableLayout.ColumnCount = 7;
        Tickers_Botoes_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65F));
        Tickers_Botoes_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        Tickers_Botoes_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 390F));
        Tickers_Botoes_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        Tickers_Botoes_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
        Tickers_Botoes_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Tickers_Botoes_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        Tickers_Botoes_TableLayout.Controls.Add(Tickers_Fonte_Label, 0, 0);
        Tickers_Botoes_TableLayout.Controls.Add(Tickers_Fonte_ComboBox, 1, 0);
        Tickers_Botoes_TableLayout.Controls.Add(Tickers_Importar_Flow, 2, 0);
        Tickers_Botoes_TableLayout.Controls.Add(Tickers_Cancelar_Btn, 3, 0);
        Tickers_Botoes_TableLayout.Controls.Add(Tickers_AdicionarManual_Btn, 4, 0);
        Tickers_Botoes_TableLayout.Controls.Add(Tickers_Progresso_ProgressBar, 5, 0);
        Tickers_Botoes_TableLayout.Controls.Add(Tickers_Status_Label, 6, 0);
        Tickers_Botoes_TableLayout.Dock = DockStyle.Fill;
        Tickers_Botoes_TableLayout.Location = new Point(0, 0);
        Tickers_Botoes_TableLayout.Name = "Tickers_Botoes_TableLayout";
        Tickers_Botoes_TableLayout.RowCount = 1;
        Tickers_Botoes_TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Tickers_Botoes_TableLayout.Size = new Size(1408, 44);
        Tickers_Botoes_TableLayout.TabIndex = 0;
        //
        // Tickers_Fonte_Label
        //
        Tickers_Fonte_Label.Anchor = AnchorStyles.Left;
        Tickers_Fonte_Label.AutoSize = true;
        Tickers_Fonte_Label.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_Fonte_Label.Name = "Tickers_Fonte_Label";
        Tickers_Fonte_Label.TabIndex = 0;
        Tickers_Fonte_Label.Text = "Fonte:";
        //
        // Tickers_Fonte_ComboBox
        //
        Tickers_Fonte_ComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Tickers_Fonte_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Tickers_Fonte_ComboBox.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_Fonte_ComboBox.FormattingEnabled = true;
        Tickers_Fonte_ComboBox.Name = "Tickers_Fonte_ComboBox";
        Tickers_Fonte_ComboBox.TabIndex = 0;
        Tickers_Fonte_ComboBox.SelectedIndexChanged += Tickers_Fonte_ComboBox_SelectedIndexChanged;
        //
        // Tickers_Importar_Flow
        //
        // Os botões "Importar ..." são criados pelo código: um para cada tipo de ativo que a fonte escolhida atende.
        Tickers_Importar_Flow.Dock = DockStyle.Fill;
        Tickers_Importar_Flow.Margin = new Padding(0);
        Tickers_Importar_Flow.Name = "Tickers_Importar_Flow";
        Tickers_Importar_Flow.TabIndex = 0;
        Tickers_Importar_Flow.WrapContents = false;
        //
        // Tickers_Cancelar_Btn
        //
        Tickers_Cancelar_Btn.Dock = DockStyle.Fill;
        Tickers_Cancelar_Btn.Enabled = false;
        Tickers_Cancelar_Btn.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_Cancelar_Btn.Location = new Point(383, 3);
        Tickers_Cancelar_Btn.Name = "Tickers_Cancelar_Btn";
        Tickers_Cancelar_Btn.Size = new Size(124, 38);
        Tickers_Cancelar_Btn.TabIndex = 1;
        Tickers_Cancelar_Btn.Text = "Cancelar";
        Tickers_Cancelar_Btn.UseVisualStyleBackColor = true;
        Tickers_Cancelar_Btn.Click += Tickers_Cancelar_Btn_Click;
        //
        // Tickers_RestaurarPadrao_Btn
        //
        Tickers_RestaurarPadrao_Btn.Dock = DockStyle.Fill;
        Tickers_RestaurarPadrao_Btn.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_RestaurarPadrao_Btn.Location = new Point(513, 3);
        Tickers_RestaurarPadrao_Btn.Name = "Tickers_RestaurarPadrao_Btn";
        Tickers_RestaurarPadrao_Btn.Size = new Size(204, 38);
        Tickers_RestaurarPadrao_Btn.TabIndex = 3;
        Tickers_RestaurarPadrao_Btn.Text = "Restaurar padrão";
        Tickers_RestaurarPadrao_Btn.UseVisualStyleBackColor = true;
        Tickers_RestaurarPadrao_Btn.Click += Tickers_RestaurarPadrao_Btn_Click;
        //
        // Tickers_AdicionarManual_Btn
        //
        Tickers_AdicionarManual_Btn.Dock = DockStyle.Fill;
        Tickers_AdicionarManual_Btn.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_AdicionarManual_Btn.Name = "Tickers_AdicionarManual_Btn";
        Tickers_AdicionarManual_Btn.TabIndex = 4;
        Tickers_AdicionarManual_Btn.Text = "Adicionar manualmente";
        Tickers_AdicionarManual_Btn.UseVisualStyleBackColor = true;
        Tickers_AdicionarManual_Btn.Click += Tickers_AdicionarManual_Btn_Click;
        //
        // Tickers_Progresso_ProgressBar
        //
        Tickers_Progresso_ProgressBar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Tickers_Progresso_ProgressBar.Location = new Point(513, 8);
        Tickers_Progresso_ProgressBar.Name = "Tickers_Progresso_ProgressBar";
        Tickers_Progresso_ProgressBar.Size = new Size(472, 28);
        Tickers_Progresso_ProgressBar.TabIndex = 4;
        //
        // Tickers_Status_Label
        //
        Tickers_Status_Label.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Tickers_Status_Label.AutoEllipsis = true;
        Tickers_Status_Label.Font = new Font("Arial", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Tickers_Status_Label.Location = new Point(991, 10);
        Tickers_Status_Label.Name = "Tickers_Status_Label";
        Tickers_Status_Label.Size = new Size(414, 24);
        Tickers_Status_Label.TabIndex = 5;
        Tickers_Status_Label.Text = "Pronto para importar";
        Tickers_Status_Label.TextAlign = ContentAlignment.MiddleLeft;
        Tickers_TableLayout.ResumeLayout(false);
        Tickers_Panel.ResumeLayout(false);
        Tickers_Botoes_TableLayout.ResumeLayout(false);
        Tickers_Filtro_TableLayout.ResumeLayout(false);
        Tickers_Filtro_TableLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)Tickers_DataGridView).EndInit();
        //
        // AbaTickers
        //
        Controls.Add(Tickers_TableLayout);
        Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Name = "AbaTickers";
        Size = new Size(1466, 521);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel Tickers_TableLayout;
    private Panel Tickers_Panel;
    private TableLayoutPanel Tickers_Botoes_TableLayout;
    private Label Tickers_Fonte_Label;
    private ComboBox Tickers_Fonte_ComboBox;
    private FlowLayoutPanel Tickers_Importar_Flow;
    private Button Tickers_Cancelar_Btn;
    private Button Tickers_RestaurarPadrao_Btn;
    private Button Tickers_AdicionarManual_Btn;
    private ProgressBar Tickers_Progresso_ProgressBar;
    private Label Tickers_Status_Label;
    private DataGridView Tickers_DataGridView;
    private TreeView Tickers_Campos_TreeView;
    private Button Tickers_ExportarExcel_Btn;
    private TableLayoutPanel Tickers_Filtro_TableLayout;
    private Label Tickers_Filtro_Label;
    private TextBox Tickers_Filtro_TextBox;
    private Label Tickers_FiltroTipo_Label;
    private ComboBox Tickers_FiltroTipo_ComboBox;
    private Label Tickers_FiltroTipoSetor_Label;
    private ComboBox Tickers_FiltroTipoSetor_ComboBox;
    private DataGridViewTextBoxColumn Ticker;
    private DataGridViewTextBoxColumn Empresa;
    private DataGridViewTextBoxColumn TipoAtivoNome;
}
