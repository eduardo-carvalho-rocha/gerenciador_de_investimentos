#nullable disable
namespace GerenciadorDeInvestimentos.Rebalanceamento;

partial class AbaRebalanceamento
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
        Divisao_TableLayout = new TableLayoutPanel();
        Superior_Panel = new FlowLayoutPanel();
        Ticker_Linha = new FlowLayoutPanel();
        Tipo_Label = new Label();
        Tipo_ListBox = new CheckedListBox();
        Tipo_Btn = new Button();
        Ticker_Label = new Label();
        Ticker_TextBox = new TextBox();
        Adicionar_Btn = new Button();
        Carteira_Label = new Label();
        Meta_Numeric = new NumericUpDown();
        TipoDeAtivo_Label = new Label();
        Meta_Label = new Label();
        Valor_Linha = new FlowLayoutPanel();
        Valor_Bloco = new FlowLayoutPanel();
        Excedente_Bloco = new FlowLayoutPanel();
        Excedente_Explicacao_Label = new Label();
        Arredondamento_Bloco = new FlowLayoutPanel();
        Arredondamento_Explicacao_Label = new Label();
        Valor_Label = new Label();
        Valor_TextBox = new GerenciadorDeInvestimentos.Controles.CaixaDeCentavos();
        Excedente_ComboBox = new ComboBox();
        Arredondamento_ComboBox = new ComboBox();
        Limpar_Linha = new FlowLayoutPanel();
        Limpar_Btn = new Button();
        Aviso_Label = new Label();
        Inferior_TableLayout = new TableLayoutPanel();
        Grid = new DataGridView();
        Ticker = new DataGridViewTextBoxColumn();
        Empresa = new DataGridViewTextBoxColumn();
        Atualizado = new DataGridViewTextBoxColumn();
        PrecoMedio = new DataGridViewTextBoxColumn();
        QtdAtual = new DataGridViewTextBoxColumn();
        Investido = new DataGridViewTextBoxColumn();
        ValorAtual = new DataGridViewTextBoxColumn();
        VariacaoPercentual = new DataGridViewTextBoxColumn();
        VariacaoValor = new DataGridViewTextBoxColumn();
        VariacaoTotal = new DataGridViewTextBoxColumn();
        Status = new DataGridViewTextBoxColumn();
        Ordem = new DataGridViewTextBoxColumn();
        QtdCompra = new DataGridViewTextBoxColumn();
        ValorCompra = new DataGridViewTextBoxColumn();
        QtdVenda = new DataGridViewTextBoxColumn();
        ValorVenda = new DataGridViewTextBoxColumn();
        PercentualAtual = new DataGridViewTextBoxColumn();
        QtdApos = new DataGridViewTextBoxColumn();
        ValorApos = new DataGridViewTextBoxColumn();
        PercentualApos = new DataGridViewTextBoxColumn();
        Excluir = new DataGridViewButtonColumn();
        Rodape_TableLayout = new TableLayoutPanel();
        Totais_Label = new Label();
        Detalhe_Label = new Label();
        Exportar_Btn = new Button();
        CriarNota_Btn = new Button();
        DataGridViewCellStyle estiloCabecalho = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloCelula = new DataGridViewCellStyle();
        DataGridViewCellStyle estiloNumero = new DataGridViewCellStyle();
        SuspendLayout();
        Divisao_TableLayout.SuspendLayout();
        Superior_Panel.SuspendLayout();
        Ticker_Linha.SuspendLayout();
        Valor_Linha.SuspendLayout();
        Valor_Bloco.SuspendLayout();
        Excedente_Bloco.SuspendLayout();
        Arredondamento_Bloco.SuspendLayout();
        Limpar_Linha.SuspendLayout();
        Inferior_TableLayout.SuspendLayout();
        Rodape_TableLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)Grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Meta_Numeric).BeginInit();
        //
        // Divisao_TableLayout
        //
        Divisao_TableLayout.ColumnCount = 1;
        Divisao_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Divisao_TableLayout.Controls.Add(Superior_Panel, 0, 0);
        Divisao_TableLayout.Controls.Add(Inferior_TableLayout, 0, 1);
        Divisao_TableLayout.Dock = DockStyle.Fill;
        Divisao_TableLayout.Name = "Divisao_TableLayout";
        Divisao_TableLayout.RowCount = 2;
        Divisao_TableLayout.RowStyles.Add(new RowStyle());
        Divisao_TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Divisao_TableLayout.TabIndex = 0;
        //
        // Superior_Panel
        //
        Superior_Panel.Controls.Add(Ticker_Linha);
        Superior_Panel.Controls.Add(Valor_Linha);
        Superior_Panel.Controls.Add(Limpar_Linha);
        Superior_Panel.Name = "Superior_Panel";
        Superior_Panel.TabIndex = 0;
        Superior_Panel.AutoScroll = true;
        Superior_Panel.AutoSize = true;
        Superior_Panel.Dock = DockStyle.Fill;
        Superior_Panel.FlowDirection = FlowDirection.TopDown;
        Superior_Panel.WrapContents = false;
        Superior_Panel.SizeChanged += Superior_Redimensionado;
        //
        // Ticker_Linha
        //
        Ticker_Linha.Controls.Add(Tipo_Label);
        Ticker_Linha.Controls.Add(Tipo_Btn);
        Ticker_Linha.Controls.Add(Ticker_Label);
        Ticker_Linha.Controls.Add(Ticker_TextBox);
        Ticker_Linha.Controls.Add(Adicionar_Btn);
        Ticker_Linha.Controls.Add(Carteira_Label);
        Ticker_Linha.Controls.Add(Meta_Numeric);
        Ticker_Linha.Controls.Add(TipoDeAtivo_Label);
        Ticker_Linha.Controls.Add(Meta_Label);
        Ticker_Linha.Name = "Ticker_Linha";
        Ticker_Linha.TabIndex = 0;
        Ticker_Linha.AutoSize = true;
        Ticker_Linha.Margin = new Padding(0);
        Ticker_Linha.WrapContents = false;
        //
        // Tipo_Label
        //
        Tipo_Label.Name = "Tipo_Label";
        Tipo_Label.TabIndex = 0;
        Tipo_Label.Anchor = AnchorStyles.Left;
        Tipo_Label.AutoSize = true;
        Tipo_Label.Text = "Tipo de ativo:";
        //
        // Tipo_ListBox
        //
        Tipo_ListBox.Name = "Tipo_ListBox";
        Tipo_ListBox.TabIndex = 0;
        Tipo_ListBox.CheckOnClick = true;
        Tipo_ListBox.DisplayMember = "Nome";
        Tipo_ListBox.FormattingEnabled = true;
        Tipo_ListBox.IntegralHeight = false;
        Tipo_ListBox.Size = new Size(190, 70);
        Tipo_ListBox.ItemCheck += Tipo_ListBox_ItemCheck;
        //
        // Tipo_Btn
        //
        Tipo_Btn.Name = "Tipo_Btn";
        Tipo_Btn.TabIndex = 0;
        Tipo_Btn.AutoEllipsis = true;
        Tipo_Btn.Margin = new Padding(3, 3, 24, 3);
        Tipo_Btn.Padding = new Padding(0, 0, 18, 0);
        Tipo_Btn.Size = new Size(190, 27);
        Tipo_Btn.TextAlign = ContentAlignment.MiddleLeft;
        Tipo_Btn.UseVisualStyleBackColor = true;
        Tipo_Btn.Click += Tipo_Btn_Click;
        Tipo_Btn.Paint += Tipo_Btn_Paint;
        //
        // Ticker_Label
        //
        Ticker_Label.Name = "Ticker_Label";
        Ticker_Label.TabIndex = 0;
        Ticker_Label.Anchor = AnchorStyles.Left;
        Ticker_Label.AutoSize = true;
        Ticker_Label.Text = "Ticker:";
        //
        // Ticker_TextBox
        //
        Ticker_TextBox.Name = "Ticker_TextBox";
        Ticker_TextBox.TabIndex = 1;
        Ticker_TextBox.CharacterCasing = CharacterCasing.Upper;
        Ticker_TextBox.Width = 110;
        Ticker_TextBox.KeyPress += Ticker_TextBox_KeyPress;
        //
        // Adicionar_Btn
        //
        Adicionar_Btn.Name = "Adicionar_Btn";
        Adicionar_Btn.TabIndex = 2;
        Adicionar_Btn.AutoSize = true;
        Adicionar_Btn.Text = "ADICIONAR";
        Adicionar_Btn.UseVisualStyleBackColor = true;
        Adicionar_Btn.Click += Adicionar_Btn_Click;
        //
        // Carteira_Label
        //
        Carteira_Label.Name = "Carteira_Label";
        Carteira_Label.TabIndex = 3;
        Carteira_Label.Anchor = AnchorStyles.Left;
        Carteira_Label.AutoSize = true;
        Carteira_Label.Text = "     Sua carteira deve conter";
        //
        // Meta_Numeric
        //
        Meta_Numeric.Name = "Meta_Numeric";
        Meta_Numeric.TabIndex = 4;
        Meta_Numeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        Meta_Numeric.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        Meta_Numeric.Value = new decimal(new int[] { 10, 0, 0, 0 });
        Meta_Numeric.Width = 60;
        Meta_Numeric.ValueChanged += Opcao_Alterada;
        //
        // TipoDeAtivo_Label
        //
        TipoDeAtivo_Label.Name = "TipoDeAtivo_Label";
        TipoDeAtivo_Label.TabIndex = 5;
        TipoDeAtivo_Label.Anchor = AnchorStyles.Left;
        TipoDeAtivo_Label.AutoSize = true;
        TipoDeAtivo_Label.Text = "AÇÕES";
        //
        // Meta_Label
        //
        Meta_Label.Name = "Meta_Label";
        Meta_Label.TabIndex = 6;
        Meta_Label.Anchor = AnchorStyles.Left;
        Meta_Label.AutoSize = true;
        Meta_Label.Text = "";
        Meta_Label.ForeColor = Color.DarkOrange;
        //
        // Valor_Linha
        //
        Valor_Linha.Controls.Add(Valor_Bloco);
        Valor_Linha.Controls.Add(Arredondamento_Bloco);
        Valor_Linha.Controls.Add(Excedente_Bloco);
        Valor_Linha.Name = "Valor_Linha";
        Valor_Linha.TabIndex = 1;
        Valor_Linha.AutoSize = true;
        Valor_Linha.Margin = new Padding(0);
        Valor_Linha.WrapContents = false;
        Valor_Linha.SizeChanged += Superior_Redimensionado;
        //
        // Valor_Bloco
        //
        Valor_Bloco.Controls.Add(Valor_Label);
        Valor_Bloco.Controls.Add(Valor_TextBox);
        Valor_Bloco.AutoSize = true;
        Valor_Bloco.Margin = new Padding(0);
        Valor_Bloco.Name = "Valor_Bloco";
        Valor_Bloco.TabIndex = 0;
        Valor_Bloco.WrapContents = false;
        //
        // Excedente_Bloco
        //
        Excedente_Bloco.Controls.Add(Excedente_ComboBox);
        Excedente_Bloco.Controls.Add(Excedente_Explicacao_Label);
        Excedente_Bloco.AutoSize = true;
        Excedente_Bloco.FlowDirection = FlowDirection.TopDown;
        Excedente_Bloco.Margin = new Padding(0);
        Excedente_Bloco.Name = "Excedente_Bloco";
        Excedente_Bloco.TabIndex = 2;
        Excedente_Bloco.WrapContents = false;
        //
        // Excedente_Explicacao_Label
        //
        Excedente_Explicacao_Label.AutoSize = true;
        Excedente_Explicacao_Label.Font = new Font("Arial", 9F);
        Excedente_Explicacao_Label.ForeColor = Color.DimGray;
        Excedente_Explicacao_Label.MaximumSize = new Size(360, 0);
        Excedente_Explicacao_Label.Name = "Excedente_Explicacao_Label";
        Excedente_Explicacao_Label.TabIndex = 1;
        //
        // Arredondamento_Bloco
        //
        Arredondamento_Bloco.Controls.Add(Arredondamento_ComboBox);
        Arredondamento_Bloco.Controls.Add(Arredondamento_Explicacao_Label);
        Arredondamento_Bloco.AutoSize = true;
        Arredondamento_Bloco.FlowDirection = FlowDirection.TopDown;
        Arredondamento_Bloco.Margin = new Padding(0);
        Arredondamento_Bloco.Name = "Arredondamento_Bloco";
        Arredondamento_Bloco.TabIndex = 1;
        Arredondamento_Bloco.WrapContents = false;
        //
        // Arredondamento_Explicacao_Label
        //
        Arredondamento_Explicacao_Label.AutoSize = true;
        Arredondamento_Explicacao_Label.Font = new Font("Arial", 9F);
        Arredondamento_Explicacao_Label.ForeColor = Color.DimGray;
        Arredondamento_Explicacao_Label.MaximumSize = new Size(350, 0);
        Arredondamento_Explicacao_Label.Name = "Arredondamento_Explicacao_Label";
        Arredondamento_Explicacao_Label.TabIndex = 1;
        //
        // Valor_Label
        //
        Valor_Label.Name = "Valor_Label";
        Valor_Label.TabIndex = 0;
        Valor_Label.Anchor = AnchorStyles.Left;
        Valor_Label.AutoSize = true;
        Valor_Label.Text = "Novo aporte R$:";
        //
        // Valor_TextBox
        //
        Valor_TextBox.Name = "Valor_TextBox";
        Valor_TextBox.TabIndex = 1;
        Valor_TextBox.TextAlign = HorizontalAlignment.Right;
        Valor_TextBox.Width = 120;
        Valor_TextBox.TextChanged += Valor_TextBox_TextChanged;
        //
        // Excedente_ComboBox
        //
        Excedente_ComboBox.Name = "Excedente_ComboBox";
        Excedente_ComboBox.TabIndex = 0;
        Excedente_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Excedente_ComboBox.FormattingEnabled = true;
        Excedente_ComboBox.Items.AddRange(new object[] { "Manter excedente", "Vender excedente" });
        Excedente_ComboBox.Width = 360;
        Excedente_ComboBox.SelectedIndexChanged += Opcao_Alterada;
        //
        // Arredondamento_ComboBox
        //
        Arredondamento_ComboBox.Name = "Arredondamento_ComboBox";
        Arredondamento_ComboBox.TabIndex = 0;
        Arredondamento_ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        Arredondamento_ComboBox.FormattingEnabled = true;
        Arredondamento_ComboBox.Items.AddRange(new object[] { "Arredondar para cima", "Arredondar para baixo" });
        Arredondamento_ComboBox.Width = 350;
        Arredondamento_ComboBox.SelectedIndexChanged += Opcao_Alterada;
        //
        // Limpar_Linha
        //
        Limpar_Linha.Controls.Add(Limpar_Btn);
        Limpar_Linha.Controls.Add(Aviso_Label);
        Limpar_Linha.Name = "Limpar_Linha";
        Limpar_Linha.TabIndex = 2;
        Limpar_Linha.AutoSize = true;
        Limpar_Linha.Margin = new Padding(0);
        Limpar_Linha.WrapContents = false;
        //
        // Limpar_Btn
        //
        Limpar_Btn.Name = "Limpar_Btn";
        Limpar_Btn.TabIndex = 0;
        Limpar_Btn.AutoSize = true;
        Limpar_Btn.Text = "Limpar recomendações";
        Limpar_Btn.UseVisualStyleBackColor = true;
        Limpar_Btn.Click += Limpar_Btn_Click;
        //
        // Aviso_Label
        //
        Aviso_Label.Name = "Aviso_Label";
        Aviso_Label.TabIndex = 1;
        Aviso_Label.Anchor = AnchorStyles.Left;
        Aviso_Label.AutoSize = true;
        Aviso_Label.Text = "";
        //
        // Inferior_TableLayout
        //
        Inferior_TableLayout.ColumnCount = 1;
        Inferior_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Inferior_TableLayout.Controls.Add(Grid, 0, 0);
        Inferior_TableLayout.Controls.Add(Rodape_TableLayout, 0, 1);
        Inferior_TableLayout.Dock = DockStyle.Fill;
        Inferior_TableLayout.Name = "Inferior_TableLayout";
        Inferior_TableLayout.RowCount = 2;
        Inferior_TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Inferior_TableLayout.RowStyles.Add(new RowStyle());
        Inferior_TableLayout.TabIndex = 1;
        //
        // Grid
        //
        estiloCabecalho.Alignment = DataGridViewContentAlignment.MiddleCenter;
        estiloCabecalho.BackColor = SystemColors.Control;
        estiloCabecalho.Font = new Font("Arial", 10F);
        estiloCabecalho.ForeColor = SystemColors.WindowText;
        estiloCabecalho.SelectionBackColor = SystemColors.Highlight;
        estiloCabecalho.SelectionForeColor = SystemColors.HighlightText;
        estiloCabecalho.WrapMode = DataGridViewTriState.True;
        estiloCelula.Alignment = DataGridViewContentAlignment.MiddleLeft;
        estiloCelula.BackColor = SystemColors.Window;
        estiloCelula.Font = new Font("Arial", 10F);
        estiloCelula.ForeColor = SystemColors.ControlText;
        estiloCelula.SelectionBackColor = SystemColors.Highlight;
        estiloCelula.SelectionForeColor = SystemColors.HighlightText;
        estiloCelula.WrapMode = DataGridViewTriState.False;
        estiloNumero.Alignment = DataGridViewContentAlignment.MiddleRight;
        Grid.AllowUserToAddRows = false;
        Grid.AllowUserToDeleteRows = false;
        Grid.AllowUserToResizeRows = false;
        Grid.ColumnHeadersDefaultCellStyle = estiloCabecalho;
        Grid.ColumnHeadersHeight = 52;
        Grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        Grid.Columns.AddRange(new DataGridViewColumn[] { Ticker, Empresa, Atualizado, PrecoMedio, QtdAtual, Investido, ValorAtual, VariacaoPercentual, VariacaoValor, VariacaoTotal, Status, Ordem, QtdCompra, ValorCompra, QtdVenda, ValorVenda, PercentualAtual, QtdApos, ValorApos, PercentualApos, Excluir });
        Grid.DefaultCellStyle = estiloCelula;
        Grid.Dock = DockStyle.Fill;
        // Sem o estilo do Windows, os cabeçalhos agrupados (desenhados à mão) ficam iguais aos demais.
        Grid.EnableHeadersVisualStyles = false;
        Grid.Name = "Grid";
        Grid.ReadOnly = true;
        Grid.RowHeadersVisible = false;
        Grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        Grid.TabIndex = 0;
        Grid.CellClick += Grid_CellClick;
        Grid.CellContentClick += Grid_CellContentClick;
        Grid.CellDoubleClick += Grid_CellDoubleClick;
        Grid.CurrentCellChanged += Grid_CurrentCellChanged;
        Grid.ColumnWidthChanged += Grid_ColumnWidthChanged;
        //
        // Ticker
        //
        Ticker.HeaderText = "Ticker";
        Ticker.Name = "Ticker";
        Ticker.ReadOnly = true;
        Ticker.SortMode = DataGridViewColumnSortMode.NotSortable;
        Ticker.Width = 62;
        //
        // Empresa
        //
        Empresa.HeaderText = "Empresa";
        Empresa.Name = "Empresa";
        Empresa.ReadOnly = true;
        Empresa.SortMode = DataGridViewColumnSortMode.NotSortable;
        Empresa.Width = 80;
        //
        // Atualizado
        //
        Atualizado.HeaderText = "Atual";
        Atualizado.Name = "Atualizado";
        Atualizado.ReadOnly = true;
        Atualizado.SortMode = DataGridViewColumnSortMode.NotSortable;
        Atualizado.Width = 50;
        //
        // PrecoMedio
        //
        PrecoMedio.DefaultCellStyle = estiloNumero;
        PrecoMedio.HeaderText = "Preço Médio";
        PrecoMedio.Name = "PrecoMedio";
        PrecoMedio.ReadOnly = true;
        PrecoMedio.SortMode = DataGridViewColumnSortMode.NotSortable;
        PrecoMedio.Width = 85;
        //
        // QtdAtual
        //
        QtdAtual.DefaultCellStyle = estiloNumero;
        QtdAtual.HeaderText = "Qtd atual";
        QtdAtual.Name = "QtdAtual";
        QtdAtual.ReadOnly = true;
        QtdAtual.SortMode = DataGridViewColumnSortMode.NotSortable;
        QtdAtual.Width = 70;
        //
        // Investido
        //
        Investido.DefaultCellStyle = estiloNumero;
        Investido.HeaderText = "R$";
        Investido.Name = "Investido";
        Investido.ReadOnly = true;
        Investido.SortMode = DataGridViewColumnSortMode.NotSortable;
        Investido.Width = 90;
        //
        // ValorAtual
        //
        ValorAtual.DefaultCellStyle = estiloNumero;
        ValorAtual.HeaderText = "Valor atual";
        ValorAtual.Name = "ValorAtual";
        ValorAtual.ReadOnly = true;
        ValorAtual.SortMode = DataGridViewColumnSortMode.NotSortable;
        ValorAtual.Width = 85;
        //
        // VariacaoPercentual
        //
        VariacaoPercentual.DefaultCellStyle = estiloNumero;
        VariacaoPercentual.HeaderText = "%";
        VariacaoPercentual.Name = "VariacaoPercentual";
        VariacaoPercentual.ReadOnly = true;
        VariacaoPercentual.SortMode = DataGridViewColumnSortMode.NotSortable;
        VariacaoPercentual.Width = 70;
        //
        // VariacaoValor
        //
        VariacaoValor.DefaultCellStyle = estiloNumero;
        VariacaoValor.HeaderText = "R$";
        VariacaoValor.Name = "VariacaoValor";
        VariacaoValor.ReadOnly = true;
        VariacaoValor.SortMode = DataGridViewColumnSortMode.NotSortable;
        VariacaoValor.Width = 70;
        //
        // VariacaoTotal
        //
        VariacaoTotal.DefaultCellStyle = estiloNumero;
        VariacaoTotal.HeaderText = "Total";
        VariacaoTotal.Name = "VariacaoTotal";
        VariacaoTotal.ReadOnly = true;
        VariacaoTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
        VariacaoTotal.Width = 90;
        //
        // Status
        //
        Status.HeaderText = "Status";
        Status.Name = "Status";
        Status.ReadOnly = true;
        Status.SortMode = DataGridViewColumnSortMode.NotSortable;
        Status.Width = 70;
        //
        // Ordem
        //
        Ordem.HeaderText = "Ação";
        Ordem.Name = "Ordem";
        Ordem.ReadOnly = true;
        Ordem.SortMode = DataGridViewColumnSortMode.NotSortable;
        Ordem.Width = 130;
        //
        // QtdCompra
        //
        QtdCompra.DefaultCellStyle = estiloNumero;
        QtdCompra.HeaderText = "Quantidade";
        QtdCompra.Name = "QtdCompra";
        QtdCompra.ReadOnly = true;
        QtdCompra.SortMode = DataGridViewColumnSortMode.NotSortable;
        QtdCompra.Width = 80;
        //
        // ValorCompra
        //
        ValorCompra.DefaultCellStyle = estiloNumero;
        ValorCompra.HeaderText = "Valor";
        ValorCompra.Name = "ValorCompra";
        ValorCompra.ReadOnly = true;
        ValorCompra.SortMode = DataGridViewColumnSortMode.NotSortable;
        ValorCompra.Width = 90;
        //
        // QtdVenda
        //
        QtdVenda.DefaultCellStyle = estiloNumero;
        QtdVenda.HeaderText = "Quantidade";
        QtdVenda.Name = "QtdVenda";
        QtdVenda.ReadOnly = true;
        QtdVenda.SortMode = DataGridViewColumnSortMode.NotSortable;
        QtdVenda.Width = 80;
        //
        // ValorVenda
        //
        ValorVenda.DefaultCellStyle = estiloNumero;
        ValorVenda.HeaderText = "Valor";
        ValorVenda.Name = "ValorVenda";
        ValorVenda.ReadOnly = true;
        ValorVenda.SortMode = DataGridViewColumnSortMode.NotSortable;
        ValorVenda.Width = 90;
        //
        // PercentualAtual
        //
        PercentualAtual.DefaultCellStyle = estiloNumero;
        PercentualAtual.HeaderText = "% atual";
        PercentualAtual.Name = "PercentualAtual";
        PercentualAtual.ReadOnly = true;
        PercentualAtual.SortMode = DataGridViewColumnSortMode.NotSortable;
        PercentualAtual.Width = 65;
        //
        // QtdApos
        //
        QtdApos.DefaultCellStyle = estiloNumero;
        QtdApos.HeaderText = "Qtd";
        QtdApos.Name = "QtdApos";
        QtdApos.ReadOnly = true;
        QtdApos.SortMode = DataGridViewColumnSortMode.NotSortable;
        QtdApos.Width = 70;
        //
        // ValorApos
        //
        ValorApos.DefaultCellStyle = estiloNumero;
        ValorApos.HeaderText = "Valor";
        ValorApos.Name = "ValorApos";
        ValorApos.ReadOnly = true;
        ValorApos.SortMode = DataGridViewColumnSortMode.NotSortable;
        ValorApos.Width = 90;
        //
        // PercentualApos
        //
        PercentualApos.DefaultCellStyle = estiloNumero;
        PercentualApos.HeaderText = "%";
        PercentualApos.Name = "PercentualApos";
        PercentualApos.ReadOnly = true;
        PercentualApos.SortMode = DataGridViewColumnSortMode.NotSortable;
        PercentualApos.Width = 68;
        //
        // Excluir
        //
        Excluir.HeaderText = "Excluir";
        Excluir.Name = "Excluir";
        Excluir.SortMode = DataGridViewColumnSortMode.NotSortable;
        Excluir.Text = "Excluir";
        Excluir.UseColumnTextForButtonValue = true;
        Excluir.Width = 60;
        //
        // Rodape_TableLayout
        //
        Rodape_TableLayout.AutoSize = true;
        Rodape_TableLayout.ColumnCount = 3;
        Rodape_TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        Rodape_TableLayout.ColumnStyles.Add(new ColumnStyle());
        Rodape_TableLayout.ColumnStyles.Add(new ColumnStyle());
        Rodape_TableLayout.Controls.Add(Totais_Label, 0, 0);
        Rodape_TableLayout.Controls.Add(CriarNota_Btn, 1, 0);
        Rodape_TableLayout.Controls.Add(Exportar_Btn, 2, 0);
        Rodape_TableLayout.Controls.Add(Detalhe_Label, 0, 1);
        Rodape_TableLayout.Dock = DockStyle.Fill;
        Rodape_TableLayout.Margin = new Padding(0);
        Rodape_TableLayout.Name = "Rodape_TableLayout";
        Rodape_TableLayout.RowCount = 2;
        Rodape_TableLayout.RowStyles.Add(new RowStyle());
        Rodape_TableLayout.RowStyles.Add(new RowStyle());
        Rodape_TableLayout.TabIndex = 1;
        //
        // Totais_Label
        //
        Totais_Label.Name = "Totais_Label";
        Totais_Label.TabIndex = 0;
        Totais_Label.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Totais_Label.AutoSize = true;
        Totais_Label.Text = "";
        //
        // Detalhe_Label
        //
        Detalhe_Label.Name = "Detalhe_Label";
        Detalhe_Label.TabIndex = 3;
        Detalhe_Label.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        Detalhe_Label.AutoSize = true;
        Detalhe_Label.ForeColor = Color.MidnightBlue;
        Detalhe_Label.Margin = new Padding(3, 6, 3, 3);
        Detalhe_Label.Text = "";
        //
        // CriarNota_Btn
        //
        CriarNota_Btn.Name = "CriarNota_Btn";
        CriarNota_Btn.TabIndex = 1;
        CriarNota_Btn.AutoSize = true;
        CriarNota_Btn.Text = "Criar Nota de Corretagem";
        CriarNota_Btn.UseVisualStyleBackColor = true;
        CriarNota_Btn.Click += CriarNota_Btn_Click;
        CriarNota_Btn.Anchor = AnchorStyles.Right;
        CriarNota_Btn.Enabled = false;
        //
        // Exportar_Btn
        //
        Exportar_Btn.Name = "Exportar_Btn";
        Exportar_Btn.TabIndex = 2;
        Exportar_Btn.AutoSize = true;
        Exportar_Btn.Text = "Exportar";
        Exportar_Btn.UseVisualStyleBackColor = true;
        Exportar_Btn.Click += Exportar_Btn_Click;
        Exportar_Btn.Anchor = AnchorStyles.Right;
        Exportar_Btn.Enabled = false;
        //
        // AbaRebalanceamento
        //
        Controls.Add(Divisao_TableLayout);
        Font = new Font("Arial", 11F);
        Name = "AbaRebalanceamento";
        Size = new Size(1466, 521);
        ((System.ComponentModel.ISupportInitialize)Grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)Meta_Numeric).EndInit();
        Rodape_TableLayout.ResumeLayout(false);
        Rodape_TableLayout.PerformLayout();
        Inferior_TableLayout.ResumeLayout(false);
        Inferior_TableLayout.PerformLayout();
        Limpar_Linha.ResumeLayout(false);
        Limpar_Linha.PerformLayout();
        Valor_Bloco.ResumeLayout(false);
        Valor_Bloco.PerformLayout();
        Excedente_Bloco.ResumeLayout(false);
        Excedente_Bloco.PerformLayout();
        Arredondamento_Bloco.ResumeLayout(false);
        Arredondamento_Bloco.PerformLayout();
        Valor_Linha.ResumeLayout(false);
        Valor_Linha.PerformLayout();
        Ticker_Linha.ResumeLayout(false);
        Ticker_Linha.PerformLayout();
        Superior_Panel.ResumeLayout(false);
        Superior_Panel.PerformLayout();
        Divisao_TableLayout.ResumeLayout(false);
        Divisao_TableLayout.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel Divisao_TableLayout;
    private FlowLayoutPanel Superior_Panel;
    private FlowLayoutPanel Ticker_Linha;
    private Label Tipo_Label;
    private CheckedListBox Tipo_ListBox;
    private Button Tipo_Btn;
    private Label Ticker_Label;
    private TextBox Ticker_TextBox;
    private Button Adicionar_Btn;
    private Label Carteira_Label;
    private NumericUpDown Meta_Numeric;
    private Label TipoDeAtivo_Label;
    private Label Meta_Label;
    private FlowLayoutPanel Valor_Linha;
    private FlowLayoutPanel Valor_Bloco;
    private FlowLayoutPanel Excedente_Bloco;
    private Label Excedente_Explicacao_Label;
    private FlowLayoutPanel Arredondamento_Bloco;
    private Label Arredondamento_Explicacao_Label;
    private Label Valor_Label;
    private GerenciadorDeInvestimentos.Controles.CaixaDeCentavos Valor_TextBox;
    private ComboBox Excedente_ComboBox;
    private ComboBox Arredondamento_ComboBox;
    private FlowLayoutPanel Limpar_Linha;
    private Button Limpar_Btn;
    private Label Aviso_Label;
    private TableLayoutPanel Inferior_TableLayout;
    private DataGridView Grid;
    private DataGridViewTextBoxColumn Ticker;
    private DataGridViewTextBoxColumn Empresa;
    private DataGridViewTextBoxColumn Atualizado;
    private DataGridViewTextBoxColumn PrecoMedio;
    private DataGridViewTextBoxColumn QtdAtual;
    private DataGridViewTextBoxColumn Investido;
    private DataGridViewTextBoxColumn ValorAtual;
    private DataGridViewTextBoxColumn VariacaoPercentual;
    private DataGridViewTextBoxColumn VariacaoValor;
    private DataGridViewTextBoxColumn VariacaoTotal;
    private DataGridViewTextBoxColumn Status;
    private DataGridViewTextBoxColumn Ordem;
    private DataGridViewTextBoxColumn QtdCompra;
    private DataGridViewTextBoxColumn ValorCompra;
    private DataGridViewTextBoxColumn QtdVenda;
    private DataGridViewTextBoxColumn ValorVenda;
    private DataGridViewTextBoxColumn PercentualAtual;
    private DataGridViewTextBoxColumn QtdApos;
    private DataGridViewTextBoxColumn ValorApos;
    private DataGridViewTextBoxColumn PercentualApos;
    private DataGridViewButtonColumn Excluir;
    private TableLayoutPanel Rodape_TableLayout;
    private Label Totais_Label;
    private Label Detalhe_Label;
    private Button Exportar_Btn;
    private Button CriarNota_Btn;
}
