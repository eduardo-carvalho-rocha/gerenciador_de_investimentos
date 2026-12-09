using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.Configuracao;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Exportacao;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// Aba "Nota de Corretagem": a lista de todas as notas, com filtro por Corretora, ordenação pelas colunas,
/// exportação para o Excel e a lixeira. Dois cliques numa linha abrem o detalhe da nota. Os controles são criados
/// no designer; nada é lido do banco antes de <see cref="Carregar"/>.
/// </summary>
public partial class AbaNotaCorretagem : UserControl
{
    /// <summary>
    /// Uma opção do filtro de Corretora.
    /// </summary>
    /// <param name="Id">Id da Corretora; <c>null</c> para "Todas".</param>
    /// <param name="Nome">Texto exibido.</param>
    private sealed record OpcaoDeCorretora(int? Id, string Nome);

    /// <summary>
    /// As notas exibidas, na ordem escolhida.
    /// </summary>
    private List<LinhaDeNota> _linhas = new();

    /// <summary>
    /// Nome da propriedade pela qual a lista está ordenada.
    /// </summary>
    private string _ordenarPor = nameof(LinhaDeNota.Data);

    /// <summary>
    /// Verdadeiro se a ordem é crescente.
    /// </summary>
    private bool _crescente;

    /// <summary>
    /// Verdadeiro enquanto o filtro é preenchido pelo código (o evento de seleção é ignorado).
    /// </summary>
    private bool _preenchendo;

    /// <summary>Chave da seção desta aba no arquivo de configurações (largura das colunas).</summary>
    private const string ChaveDaConfiguracao = "JanelaListaDeNotas";

    /// <summary>Verdadeiro enquanto as larguras salvas são aplicadas pelo código (ignora o evento).</summary>
    private bool _aplicandoLarguras;

    /// <summary>Espera o usuário parar de arrastar a coluna para gravar a largura uma só vez.</summary>
    private readonly System.Windows.Forms.Timer _gravarLarguras = new() { Interval = 500 };

    /// <summary>
    /// Monta os controles da aba.
    /// </summary>
    public AbaNotaCorretagem()
    {
        InitializeComponent();
        _gravarLarguras.Tick += (_, _) => SalvarLarguras();
    }

    /// <summary>
    /// Aplica a largura das colunas guardada da última vez e lê as corretoras e as notas do banco.
    /// </summary>
    public void Carregar()
    {
        AplicarLarguras();
        Recarregar();
    }

    /// <summary>
    /// Aplica a largura das colunas guardada no arquivo de configurações.
    /// </summary>
    private void AplicarLarguras()
    {
        var configuracao = ConfiguracaoDeJanela.Carregar(ChaveDaConfiguracao);

        _aplicandoLarguras = true;
        try
        {
            foreach (DataGridViewColumn coluna in Notas_DataGridView.Columns)
            {
                if (configuracao.Colunas.TryGetValue(coluna.Name, out var largura))
                    coluna.Width = largura;
            }
        }
        finally
        {
            _aplicandoLarguras = false;
        }
    }

    /// <summary>
    /// O usuário mudou a largura de uma coluna: agenda a gravação para quando ele parar de arrastar.
    /// </summary>
    /// <param name="sender">O grid.</param>
    /// <param name="e">Coluna alterada.</param>
    private void Notas_DataGridView_ColumnWidthChanged(object? sender, DataGridViewColumnEventArgs e)
    {
        if (_aplicandoLarguras)
            return;

        _gravarLarguras.Stop();
        _gravarLarguras.Start();
    }

    /// <summary>
    /// Grava a largura das colunas, avisando o usuário se não for possível.
    /// </summary>
    private void SalvarLarguras()
    {
        _gravarLarguras.Stop();
        try
        {
            var configuracao = new ConfiguracaoDeJanela();
            foreach (DataGridViewColumn coluna in Notas_DataGridView.Columns)
                configuracao.Colunas[coluna.Name] = coluna.Width;

            configuracao.Salvar(ChaveDaConfiguracao);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Não foi possível salvar a largura das colunas: {ex.Message}");
        }
    }

    /// <summary>
    /// Relê o filtro de corretoras e as notas, mantendo a corretora filtrada se ela ainda existe. Chamado ao entrar
    /// na aba, porque corretoras e tickers podem ter mudado em outra.
    /// </summary>
    public void Recarregar()
    {
        var escolhida = (Notas_Corretora_ComboBox.SelectedItem as OpcaoDeCorretora)?.Id;

        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            var opcoes = new List<OpcaoDeCorretora> { new(null, "Todas") };
            opcoes.AddRange(CadastroDeCorretora.Listar(contexto, incluirOcultas: true)
                .Select(c => new OpcaoDeCorretora(c.Id, c.Nome)));

            _preenchendo = true;
            Notas_Corretora_ComboBox.DataSource = opcoes;
            Notas_Corretora_ComboBox.SelectedIndex = Math.Max(0, opcoes.FindIndex(o => o.Id == escolhida));
            _preenchendo = false;

            _linhas = CadastroDeNotaCorretagem.Listar(contexto, (Notas_Corretora_ComboBox.SelectedItem as OpcaoDeCorretora)?.Id);
        }
        catch (Exception ex)
        {
            _preenchendo = false;
            MessageBox.Show($"Erro ao ler as notas de corretagem: {ex.Message}");
            return;
        }

        Exibir();
    }

    /// <summary>
    /// Relê só as notas (a corretora filtrada continua a mesma) e as exibe.
    /// </summary>
    private void AtualizarNotas()
    {
        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            _linhas = CadastroDeNotaCorretagem.Listar(contexto, (Notas_Corretora_ComboBox.SelectedItem as OpcaoDeCorretora)?.Id);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao ler as notas de corretagem: {ex.Message}");
            return;
        }

        Exibir();
    }

    /// <summary>
    /// Ordena as notas pela coluna escolhida e as mostra no grid, mantendo a seleção na mesma nota quando possível.
    /// </summary>
    private void Exibir()
    {
        var selecionada = (Notas_DataGridView.CurrentRow?.DataBoundItem as LinhaDeNota)?.Id;

        Func<LinhaDeNota, object> chave = _ordenarPor switch
        {
            nameof(LinhaDeNota.AtualizadoEm) => l => l.AtualizadoEm,
            nameof(LinhaDeNota.Corretora) => l => l.Corretora.ToUpperInvariant(),
            nameof(LinhaDeNota.TotalComprado) => l => l.TotalComprado,
            nameof(LinhaDeNota.TotalVendido) => l => l.TotalVendido,
            _ => l => l.Data
        };

        var ordenadas = _crescente ? _linhas.OrderBy(chave) : _linhas.OrderByDescending(chave);
        _linhas = ordenadas.ToList();
        Notas_DataGridView.DataSource = _linhas;

        foreach (DataGridViewColumn coluna in Notas_DataGridView.Columns)
        {
            coluna.HeaderCell.SortGlyphDirection = coluna.DataPropertyName == _ordenarPor
                ? (_crescente ? SortOrder.Ascending : SortOrder.Descending)
                : SortOrder.None;
        }

        var indice = _linhas.FindIndex(l => l.Id == selecionada);
        if (_linhas.Count > 0)
            Notas_DataGridView.CurrentCell = Notas_DataGridView.Rows[Math.Max(0, indice)].Cells[0];
    }

    /// <summary>
    /// Mostra só as notas da corretora escolhida.
    /// </summary>
    /// <param name="sender">O filtro.</param>
    /// <param name="e">Dados do evento.</param>
    private void Notas_Corretora_ComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_preenchendo)
            AtualizarNotas();
    }

    /// <summary>
    /// Clicar no título de uma coluna ordena por ela; clicar de novo inverte a ordem.
    /// </summary>
    /// <param name="sender">O grid.</param>
    /// <param name="e">Coluna clicada.</param>
    private void Notas_DataGridView_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        var propriedade = Notas_DataGridView.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrEmpty(propriedade))
            return;

        _crescente = propriedade == _ordenarPor && !_crescente;
        _ordenarPor = propriedade;
        Exibir();
    }

    /// <summary>
    /// Abre o detalhe da nota que recebeu o duplo clique.
    /// </summary>
    /// <param name="sender">O grid.</param>
    /// <param name="e">Célula clicada; o cabeçalho (linha -1) e a lixeira são ignorados.</param>
    private void Notas_DataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || Notas_DataGridView.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            return;

        if (Notas_DataGridView.Rows[e.RowIndex].DataBoundItem is LinhaDeNota linha)
            AbrirNota(linha.Id);
    }

    /// <summary>
    /// Abre a tela de detalhe e, se a nota foi gravada, atualiza a lista.
    /// </summary>
    /// <param name="id">Id da nota a editar; <c>null</c> para uma nota nova.</param>
    private void AbrirNota(int? id)
    {
        try
        {
            using var janela = new Frm_NotaCorretagem(id);
            janela.ShowDialog(this);
            if (janela.Gravada)
                Recarregar();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(this, ex.Message);
            Recarregar();
        }
    }

    /// <summary>
    /// Começa uma nota nova, preenchida à mão.
    /// </summary>
    /// <param name="sender">Botão "Adicionar nota".</param>
    /// <param name="e">Dados do evento.</param>
    private void Notas_Adicionar_Btn_Click(object? sender, EventArgs e) => AbrirNota(null);

    /// <summary>
    /// A lixeira apaga a nota da linha, depois de confirmar.
    /// </summary>
    /// <param name="sender">O grid.</param>
    /// <param name="e">Célula clicada.</param>
    private void Notas_DataGridView_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || Notas_DataGridView.Rows[e.RowIndex].DataBoundItem is not LinhaDeNota linha)
            return;

        if (Notas_DataGridView.Columns[e.ColumnIndex] == Notas_ExportarNota_Coluna)
        {
            ExportarNota(linha);
            return;
        }

        if (Notas_DataGridView.Columns[e.ColumnIndex] != Notas_Excluir_Coluna)
            return;

        var resposta = MessageBox.Show(this,
            $"Excluir a nota de {linha.Data:dd/MM/yyyy} da corretora {linha.Corretora}? Os itens e os custos dela também serão apagados. Esta ação não pode ser desfeita.",
            "Excluir nota de corretagem", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

        if (resposta != DialogResult.Yes)
            return;

        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();

            // Se a nota mexeu em "Minha posição", pergunta se o efeito dela deve ser desfeito.
            PlanoDePosicao? plano = null;
            if (CadastroDeNotaCorretagem.Obter(contexto, linha.Id) is { } nota)
            {
                var desfazer = AtualizacaoDaPosicao.PlanejarExclusao(contexto, nota);
                var decisao = PerguntaDePosicao.Perguntar(this, desfazer, "Desfazer também o efeito desta nota em Minha posição?",
                    "a nota será excluída e a posição continua como está.");
                if (decisao == DecisaoDePosicao.Cancelar)
                    return;

                plano = decisao == DecisaoDePosicao.Aplicar ? desfazer : null;
            }

            CadastroDeNotaCorretagem.Excluir(contexto, linha.Id, plano);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Não foi possível excluir a nota: {ex.Message}");
            return;
        }

        AtualizarNotas();
    }

    /// <summary>
    /// Exporta uma nota inteira para o Excel: resumo com os custos, operações e rateio, cada um numa planilha.
    /// </summary>
    /// <param name="linha">A nota da linha clicada.</param>
    private void ExportarNota(LinhaDeNota linha)
    {
        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            if (CadastroDeNotaCorretagem.Obter(contexto, linha.Id) is not { } nota)
            {
                MessageBox.Show(this, "A nota não existe mais.");
                Recarregar();
                return;
            }

            var corretora = string.Concat(linha.Corretora.Select(c => Path.GetInvalidFileNameChars().Contains(c) || c == ' ' ? '_' : c));
            DialogoDeExportacao.Exportar(this, $"Nota_{corretora}_{linha.Data:yyyy-MM-dd}",
                caminho => ExportadorNotaCorretagem.Salvar(caminho, nota));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Não foi possível exportar a nota: {ex.Message}");
        }
    }

    /// <summary>
    /// Exporta para o Excel as notas que estão na tela, na ordem exibida.
    /// </summary>
    /// <param name="sender">Botão "Exportar para Excel".</param>
    /// <param name="e">Dados do evento.</param>
    private void Notas_ExportarExcel_Btn_Click(object? sender, EventArgs e) =>
        DialogoDeExportacao.Exportar(this, "Notas_de_Corretagem",
            caminho => GridParaExcel.Exportar(Notas_DataGridView, caminho, "Notas de corretagem"));
}
