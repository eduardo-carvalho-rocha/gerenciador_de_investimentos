#nullable disable
namespace GerenciadorDeInvestimentos.MinhaPosicao;

partial class AbaMinhaPosicao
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
        MinhaPosicao_Conteudo_TableLayout = new TableLayoutPanel();
        MinhaPosicao_DataGridView = new DataGridView();
        Numero = new DataGridViewTextBoxColumn();
        AcaoTicker = new DataGridViewTextBoxColumn();
        Nome = new DataGridViewTextBoxColumn();
        TipoSetor = new DataGridViewTextBoxColumn();
        TipoAtivo = new DataGridViewTextBoxColumn();
        PrecoMedio = new DataGridViewTextBoxColumn();
        Qtd = new DataGridViewTextBoxColumn();
        TotalInvestido = new DataGridViewTextBoxColumn();
        DtCadastro = new DataGridViewTextBoxColumn();
        btnExcluir = new DataGridViewButtonColumn();
        DataGridViewCellStyle estiloCabecalho = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloCelula = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloPrecoMedio = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloQtd = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloTotalInvestido = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloDtCadastro = new DataGridViewCellStyle();
        MinhaPosicao_Panel = new Panel();
        MinhaPosicao_TableLayout = new TableLayoutPanel();
        MinhaPosicao_Ativo_Label = new Label();
        MinhaPosicao_Ativo_TextBox = new TextBox();
        MinhaPosicao_Preco_Label = new Label();
        MinhaPosicao_Preco_textBox = new GerenciadorDeInvestimentos.Controles.CaixaDeCentavos();
        MinhaPosicao_Qtd_Label = new Label();
        MinhaPosicao_Qtd_TextBox = new GerenciadorDeInvestimentos.Controles.CaixaDeInteiro();
        MinhaPosicao_Btn = new Button();
        Filtro_TableLayout = new TableLayoutPanel();
        Filtro_Label = new Label();
        Filtro_TextBox = new TextBox();
        Filtro_Tipo_Label = new Label();
        Filtro_Tipo_ComboBox = new ComboBox();
        Filtro_TipoSetor_Label = new Label();
        Filtro_TipoSetor_ComboBox = new ComboBox();
        Exportar_Btn = new Button();
        SuspendLayout();
        Filtro_TableLayout.SuspendLayout();
        MinhaPosicao_Conteudo_TableLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)MinhaPosicao_DataGridView).BeginInit();
        MinhaPosicao_Panel.SuspendLayout();
        MinhaPosicao_TableLayout.SuspendLayout();
        //
        // MinhaPosicao_Conteudo_TableLayout
        //
        MinhaPosicao_Conteudo_TableLayout.ColumnCount = 1;
        MinhaPosicao_Conteudo_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        MinhaPosicao_Conteudo_TableLayout.Controls.Add(MinhaPosicao_DataGridView, 0, 1);
        MinhaPosicao_Conteudo_TableLayout.Controls.Add(MinhaPosicao_Panel, 0, 0);
        MinhaPosicao_Conteudo_TableLayout.Controls.Add(Filtro_TableLayout, 0, 2);
        MinhaPosicao_Conteudo_TableLayout.Dock = DockStyle.Fill;
        MinhaPosicao_Conteudo_TableLayout.Location = new Point(3, 3);
        MinhaPosicao_Conteudo_TableLayout.Name = "MinhaPosicao_Conteudo_TableLayout";
        MinhaPosicao_Conteudo_TableLayout.RowCount = 3;
        MinhaPosicao_Conteudo_TableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        MinhaPosicao_Conteudo_TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        MinhaPosicao_Conteudo_TableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        MinhaPosicao_Conteudo_TableLayout.Size = new Size(1414, 521);
        MinhaPosicao_Conteudo_TableLayout.TabIndex = 4;
        //
        // MinhaPosicao_DataGridView
        //
        estiloCabecalho.Alignment = DataGridViewContentAlignment.MiddleLeft;
        estiloCabecalho.BackColor = SystemColors.Control;
        estiloCabecalho.Font = new Font("Arial", 12F);
        estiloCabecalho.ForeColor = SystemColors.WindowText;
        estiloCabecalho.SelectionBackColor = SystemColors.Highlight;
        estiloCabecalho.SelectionForeColor = SystemColors.HighlightText;
        estiloCabecalho.WrapMode = DataGridViewTriState.True;
        MinhaPosicao_DataGridView.ColumnHeadersDefaultCellStyle = estiloCabecalho;
        estiloCelula.Alignment = DataGridViewContentAlignment.MiddleLeft;
        estiloCelula.BackColor = SystemColors.Window;
        estiloCelula.Font = new Font("Arial", 10F);
        estiloCelula.ForeColor = SystemColors.ControlText;
        estiloCelula.SelectionBackColor = SystemColors.Highlight;
        estiloCelula.SelectionForeColor = SystemColors.HighlightText;
        estiloCelula.WrapMode = DataGridViewTriState.False;
        MinhaPosicao_DataGridView.DefaultCellStyle = estiloCelula;
        MinhaPosicao_DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        MinhaPosicao_DataGridView.ColumnHeadersHeight = 40;
        MinhaPosicao_DataGridView.RowTemplate.Height = 35;
        MinhaPosicao_DataGridView.AllowUserToAddRows = false;
        MinhaPosicao_DataGridView.AllowUserToDeleteRows = false;
        MinhaPosicao_DataGridView.RowHeadersVisible = false;
        MinhaPosicao_DataGridView.CellDoubleClick += MinhaPosicao_DataGridView_CellDoubleClick;
        MinhaPosicao_DataGridView.ColumnHeaderMouseClick += MinhaPosicao_DataGridView_ColumnHeaderMouseClick;
        MinhaPosicao_DataGridView.CellContentClick += MinhaPosicao_DataGridView_CellContentClick;
        MinhaPosicao_DataGridView.Columns.AddRange(new DataGridViewColumn[] { Numero, AcaoTicker, Nome, TipoSetor, TipoAtivo, PrecoMedio, Qtd, TotalInvestido, DtCadastro, btnExcluir });
        MinhaPosicao_DataGridView.Dock = DockStyle.Fill;
        MinhaPosicao_DataGridView.Location = new Point(3, 53);
        MinhaPosicao_DataGridView.Name = "MinhaPosicao_DataGridView";
        MinhaPosicao_DataGridView.Size = new Size(1408, 465);
        MinhaPosicao_DataGridView.TabIndex = 3;
        //
        // Numero
        //
        Numero.DataPropertyName = "Numero";
        Numero.ReadOnly = true;
        Numero.HeaderText = "#";
        Numero.Name = "Numero";
        Numero.SortMode = DataGridViewColumnSortMode.NotSortable;
        Numero.Width = 45;
        //
        // AcaoTicker
        //
        AcaoTicker.DataPropertyName = "AcaoTicker";
        AcaoTicker.ReadOnly = true;
        AcaoTicker.HeaderText = "Ticker";
        AcaoTicker.Name = "AcaoTicker";
        AcaoTicker.SortMode = DataGridViewColumnSortMode.Programmatic;
        AcaoTicker.Width = 90;
        //
        // Nome
        //
        Nome.DataPropertyName = "Nome";
        Nome.ReadOnly = true;
        Nome.HeaderText = "Nome";
        Nome.Name = "Nome";
        Nome.SortMode = DataGridViewColumnSortMode.Programmatic;
        Nome.Width = 230;
        //
        // TipoSetor
        //
        TipoSetor.DataPropertyName = "TipoSetor";
        TipoSetor.ReadOnly = true;
        TipoSetor.HeaderText = "Tipo/Setor";
        TipoSetor.Name = "TipoSetor";
        TipoSetor.SortMode = DataGridViewColumnSortMode.Programmatic;
        TipoSetor.Width = 200;
        //
        // TipoAtivo
        //
        TipoAtivo.DataPropertyName = "TipoAtivo";
        TipoAtivo.ReadOnly = true;
        TipoAtivo.HeaderText = "Tipo";
        TipoAtivo.Name = "TipoAtivo";
        TipoAtivo.SortMode = DataGridViewColumnSortMode.Programmatic;
        TipoAtivo.Width = 170;
        //
        // PrecoMedio
        //
        PrecoMedio.DataPropertyName = "PrecoMedio";
        PrecoMedio.ReadOnly = true;
        estiloPrecoMedio.Format = "C5";
        PrecoMedio.DefaultCellStyle = estiloPrecoMedio;
        PrecoMedio.HeaderText = "Preço médio";
        PrecoMedio.Name = "PrecoMedio";
        PrecoMedio.SortMode = DataGridViewColumnSortMode.Programmatic;
        PrecoMedio.Width = 130;
        //
        // Qtd
        //
        Qtd.DataPropertyName = "Qtd";
        Qtd.ReadOnly = true;
        estiloQtd.Format = "N0";
        Qtd.DefaultCellStyle = estiloQtd;
        Qtd.HeaderText = "Quantidade";
        Qtd.Name = "Qtd";
        Qtd.SortMode = DataGridViewColumnSortMode.Programmatic;
        Qtd.Width = 100;
        //
        // TotalInvestido
        //
        TotalInvestido.DataPropertyName = "TotalInvestido";
        TotalInvestido.ReadOnly = true;
        estiloTotalInvestido.Format = "C5";
        TotalInvestido.DefaultCellStyle = estiloTotalInvestido;
        TotalInvestido.HeaderText = "Patrimônio";
        TotalInvestido.Name = "TotalInvestido";
        TotalInvestido.SortMode = DataGridViewColumnSortMode.Programmatic;
        TotalInvestido.Width = 140;
        //
        // DtCadastro
        //
        DtCadastro.DataPropertyName = "DtCadastro";
        DtCadastro.ReadOnly = true;
        estiloDtCadastro.Format = "dd/MM/yyyy HH:mm:ss";
        DtCadastro.DefaultCellStyle = estiloDtCadastro;
        DtCadastro.HeaderText = "Data/Hora";
        DtCadastro.Name = "DtCadastro";
        DtCadastro.SortMode = DataGridViewColumnSortMode.Programmatic;
        DtCadastro.Width = 190;
        //
        // btnExcluir
        //
        btnExcluir.Text = "Excluir";
        btnExcluir.UseColumnTextForButtonValue = true;
        btnExcluir.HeaderText = "Excluir";
        btnExcluir.Name = "btnExcluir";
        btnExcluir.SortMode = DataGridViewColumnSortMode.NotSortable;
        btnExcluir.Width = 90;
        //
        // MinhaPosicao_Panel
        //
        MinhaPosicao_Panel.Controls.Add(MinhaPosicao_TableLayout);
        MinhaPosicao_Panel.Dock = DockStyle.Fill;
        MinhaPosicao_Panel.Location = new Point(3, 3);
        MinhaPosicao_Panel.Name = "MinhaPosicao_Panel";
        MinhaPosicao_Panel.Size = new Size(1408, 44);
        MinhaPosicao_Panel.TabIndex = 4;
        //
        // MinhaPosicao_TableLayout
        //
        MinhaPosicao_TableLayout.ColumnCount = 7;
        MinhaPosicao_TableLayout.ColumnStyles.Add(new ColumnStyle());
        MinhaPosicao_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        MinhaPosicao_TableLayout.ColumnStyles.Add(new ColumnStyle());
        MinhaPosicao_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        MinhaPosicao_TableLayout.ColumnStyles.Add(new ColumnStyle());
        MinhaPosicao_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        MinhaPosicao_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        MinhaPosicao_TableLayout.Controls.Add(MinhaPosicao_Ativo_Label, 0, 0);
        MinhaPosicao_TableLayout.Controls.Add(MinhaPosicao_Ativo_TextBox, 1, 0);
        MinhaPosicao_TableLayout.Controls.Add(MinhaPosicao_Preco_Label, 2, 0);
        MinhaPosicao_TableLayout.Controls.Add(MinhaPosicao_Preco_textBox, 3, 0);
        MinhaPosicao_TableLayout.Controls.Add(MinhaPosicao_Qtd_Label, 4, 0);
        MinhaPosicao_TableLayout.Controls.Add(MinhaPosicao_Qtd_TextBox, 5, 0);
        MinhaPosicao_TableLayout.Controls.Add(MinhaPosicao_Btn, 6, 0);
        MinhaPosicao_TableLayout.Dock = DockStyle.Fill;
        MinhaPosicao_TableLayout.Location = new Point(0, 0);
        MinhaPosicao_TableLayout.Name = "MinhaPosicao_TableLayout";
        MinhaPosicao_TableLayout.RowCount = 1;
        MinhaPosicao_TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        MinhaPosicao_TableLayout.Size = new Size(1408, 44);
        MinhaPosicao_TableLayout.TabIndex = 12;
        //
        // MinhaPosicao_Ativo_Label
        //
        MinhaPosicao_Ativo_Label.Anchor = AnchorStyles.Left;
        MinhaPosicao_Ativo_Label.AutoSize = true;
        MinhaPosicao_Ativo_Label.Location = new Point(3, 10);
        MinhaPosicao_Ativo_Label.Name = "MinhaPosicao_Ativo_Label";
        MinhaPosicao_Ativo_Label.Size = new Size(63, 24);
        MinhaPosicao_Ativo_Label.TabIndex = 6;
        MinhaPosicao_Ativo_Label.Text = "Ativo:";
        //
        // MinhaPosicao_Ativo_TextBox
        //
        MinhaPosicao_Ativo_TextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        MinhaPosicao_Ativo_TextBox.Location = new Point(72, 6);
        MinhaPosicao_Ativo_TextBox.Name = "MinhaPosicao_Ativo_TextBox";
        MinhaPosicao_Ativo_TextBox.Size = new Size(152, 32);
        MinhaPosicao_Ativo_TextBox.TabIndex = 7;
        MinhaPosicao_Ativo_TextBox.KeyPress += CamposEntrada_KeyPress;
        //
        // MinhaPosicao_Preco_Label
        //
        MinhaPosicao_Preco_Label.Anchor = AnchorStyles.Left;
        MinhaPosicao_Preco_Label.AutoSize = true;
        MinhaPosicao_Preco_Label.Location = new Point(568, 10);
        MinhaPosicao_Preco_Label.Name = "MinhaPosicao_Preco_Label";
        MinhaPosicao_Preco_Label.Size = new Size(72, 24);
        MinhaPosicao_Preco_Label.TabIndex = 8;
        MinhaPosicao_Preco_Label.Text = "Preço:";
        //
        // MinhaPosicao_Preco_textBox
        //
        MinhaPosicao_Preco_textBox.CasasDecimais = 5;
        MinhaPosicao_Preco_textBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        MinhaPosicao_Preco_textBox.Location = new Point(646, 6);
        MinhaPosicao_Preco_textBox.Name = "MinhaPosicao_Preco_textBox";
        MinhaPosicao_Preco_textBox.Size = new Size(152, 32);
        MinhaPosicao_Preco_textBox.TabIndex = 9;
        MinhaPosicao_Preco_textBox.KeyPress += CamposEntrada_KeyPress;
        //
        // MinhaPosicao_Qtd_Label
        //
        MinhaPosicao_Qtd_Label.Anchor = AnchorStyles.Left;
        MinhaPosicao_Qtd_Label.AutoSize = true;
        MinhaPosicao_Qtd_Label.Location = new Point(804, 10);
        MinhaPosicao_Qtd_Label.Name = "MinhaPosicao_Qtd_Label";
        MinhaPosicao_Qtd_Label.Size = new Size(123, 24);
        MinhaPosicao_Qtd_Label.TabIndex = 10;
        MinhaPosicao_Qtd_Label.Text = "Quantidade:";
        //
        // MinhaPosicao_Qtd_TextBox
        //
        MinhaPosicao_Qtd_TextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        MinhaPosicao_Qtd_TextBox.Location = new Point(933, 6);
        MinhaPosicao_Qtd_TextBox.Name = "MinhaPosicao_Qtd_TextBox";
        MinhaPosicao_Qtd_TextBox.Size = new Size(152, 32);
        MinhaPosicao_Qtd_TextBox.TabIndex = 11;
        MinhaPosicao_Qtd_TextBox.KeyPress += CamposEntrada_KeyPress;
        //
        // MinhaPosicao_Btn
        //
        MinhaPosicao_Btn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        MinhaPosicao_Btn.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        MinhaPosicao_Btn.Location = new Point(1091, 4);
        MinhaPosicao_Btn.Name = "MinhaPosicao_Btn";
        MinhaPosicao_Btn.Size = new Size(314, 35);
        MinhaPosicao_Btn.TabIndex = 5;
        MinhaPosicao_Btn.Text = "Cadastrar/Atualizar";
        MinhaPosicao_Btn.UseVisualStyleBackColor = true;
        MinhaPosicao_Btn.Click += MinhaPosicao_Btn_Click;
        //
        // Filtro_TableLayout
        //
        Filtro_TableLayout.ColumnCount = 7;
        Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle());
        Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle());
        Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle());
        Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        Filtro_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        Filtro_TableLayout.Controls.Add(Filtro_Label, 0, 0);
        Filtro_TableLayout.Controls.Add(Filtro_TextBox, 1, 0);
        Filtro_TableLayout.Controls.Add(Filtro_Tipo_Label, 2, 0);
        Filtro_TableLayout.Controls.Add(Filtro_Tipo_ComboBox, 3, 0);
        Filtro_TableLayout.Controls.Add(Filtro_TipoSetor_Label, 4, 0);
        Filtro_TableLayout.Controls.Add(Filtro_TipoSetor_ComboBox, 5, 0);
        Filtro_TableLayout.Controls.Add(Exportar_Btn, 6, 0);
        Filtro_TableLayout.Dock = DockStyle.Fill;
        Filtro_TableLayout.Font = new Font("Arial", 12F);
        Filtro_TableLayout.Name = "Filtro_TableLayout";
        Filtro_TableLayout.RowCount = 1;
        Filtro_TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Filtro_TableLayout.TabIndex = 5;
        //
        // Filtro_Label
        //
        Filtro_Label.Anchor = AnchorStyles.Left;
        Filtro_Label.AutoSize = true;
        Filtro_Label.Name = "Filtro_Label";
        Filtro_Label.TabIndex = 0;
        Filtro_Label.Text = "Nome/Ticker:";
        //
        // Filtro_TextBox
        //
        Filtro_TextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Filtro_TextBox.Name = "Filtro_TextBox";
        Filtro_TextBox.TabIndex = 1;
        Filtro_TextBox.TextChanged += Filtro_TextBox_TextChanged;
        //
        // Filtro_Tipo_Label
        //
        Filtro_Tipo_Label.Anchor = AnchorStyles.Left;
        Filtro_Tipo_Label.AutoSize = true;
        Filtro_Tipo_Label.Name = "Filtro_Tipo_Label";
        Filtro_Tipo_Label.TabIndex = 2;
        Filtro_Tipo_Label.Text = "Tipo:";
        //
        // Filtro_Tipo_ComboBox
        //
        Filtro_Tipo_ComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Filtro_Tipo_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Filtro_Tipo_ComboBox.FormattingEnabled = true;
        Filtro_Tipo_ComboBox.Name = "Filtro_Tipo_ComboBox";
        Filtro_Tipo_ComboBox.TabIndex = 3;
        Filtro_Tipo_ComboBox.SelectedIndexChanged += Filtro_Tipo_ComboBox_SelectedIndexChanged;
        //
        // Filtro_TipoSetor_Label
        //
        Filtro_TipoSetor_Label.Anchor = AnchorStyles.Left;
        Filtro_TipoSetor_Label.AutoSize = true;
        Filtro_TipoSetor_Label.Name = "Filtro_TipoSetor_Label";
        Filtro_TipoSetor_Label.TabIndex = 4;
        Filtro_TipoSetor_Label.Text = "Tipo/Setor:";
        //
        // Filtro_TipoSetor_ComboBox
        //
        Filtro_TipoSetor_ComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Filtro_TipoSetor_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Filtro_TipoSetor_ComboBox.FormattingEnabled = true;
        Filtro_TipoSetor_ComboBox.Name = "Filtro_TipoSetor_ComboBox";
        Filtro_TipoSetor_ComboBox.TabIndex = 5;
        Filtro_TipoSetor_ComboBox.SelectedIndexChanged += Filtro_TipoSetor_ComboBox_SelectedIndexChanged;
        //
        // Exportar_Btn
        //
        Exportar_Btn.Anchor = AnchorStyles.Right;
        Exportar_Btn.Enabled = false;
        Exportar_Btn.Name = "Exportar_Btn";
        Exportar_Btn.Size = new Size(120, 34);
        Exportar_Btn.TabIndex = 6;
        Exportar_Btn.Text = "Exportar";
        Exportar_Btn.UseVisualStyleBackColor = true;
        Exportar_Btn.Click += Exportar_Btn_Click;
        Filtro_TableLayout.ResumeLayout(false);
        Filtro_TableLayout.PerformLayout();
        MinhaPosicao_Conteudo_TableLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)MinhaPosicao_DataGridView).EndInit();
        MinhaPosicao_Panel.ResumeLayout(false);
        MinhaPosicao_TableLayout.ResumeLayout(false);
        MinhaPosicao_TableLayout.PerformLayout();
        //
        // AbaMinhaPosicao
        //
        Controls.Add(MinhaPosicao_Conteudo_TableLayout);
        Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Name = "AbaMinhaPosicao";
        Size = new Size(1466, 521);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel MinhaPosicao_Conteudo_TableLayout;
    private DataGridView MinhaPosicao_DataGridView;
    private Panel MinhaPosicao_Panel;
    private TableLayoutPanel MinhaPosicao_TableLayout;
    private Button MinhaPosicao_Btn;
    private Label MinhaPosicao_Ativo_Label;
    private TextBox MinhaPosicao_Ativo_TextBox;
    private GerenciadorDeInvestimentos.Controles.CaixaDeCentavos MinhaPosicao_Preco_textBox;
    private Label MinhaPosicao_Preco_Label;
    private GerenciadorDeInvestimentos.Controles.CaixaDeInteiro MinhaPosicao_Qtd_TextBox;
    private Label MinhaPosicao_Qtd_Label;
    private TableLayoutPanel Filtro_TableLayout;
    private Label Filtro_Label;
    private TextBox Filtro_TextBox;
    private Label Filtro_Tipo_Label;
    private ComboBox Filtro_Tipo_ComboBox;
    private Label Filtro_TipoSetor_Label;
    private ComboBox Filtro_TipoSetor_ComboBox;
    private Button Exportar_Btn;
    private DataGridViewTextBoxColumn Numero;
    private DataGridViewTextBoxColumn AcaoTicker;
    private DataGridViewTextBoxColumn Nome;
    private DataGridViewTextBoxColumn TipoSetor;
    private DataGridViewTextBoxColumn TipoAtivo;
    private DataGridViewTextBoxColumn PrecoMedio;
    private DataGridViewTextBoxColumn Qtd;
    private DataGridViewTextBoxColumn TotalInvestido;
    private DataGridViewTextBoxColumn DtCadastro;
    private DataGridViewButtonColumn btnExcluir;
}
