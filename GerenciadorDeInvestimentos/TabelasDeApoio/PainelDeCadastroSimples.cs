using System.Globalization;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.DBContext;

namespace GerenciadorDeInvestimentos.TabelasDeApoio;

/// <summary>
/// Lista de uma tabela de apoio (corretoras, tipos de ativo...), com os botões para adicionar, editar, excluir
/// e ocultar ou reexibir. A tabela é a que for passada a <see cref="Configurar"/>.
/// Uma <see cref="ICadastroComPercentualECor"/> ganha as colunas de percentual alvo e de cor.
/// </summary>
public partial class PainelDeCadastroSimples : UserControl
{
    /// <summary>
    /// A tabela exibida; <c>null</c> até <see cref="Configurar"/>.
    /// </summary>
    private ICadastroSimples? _cadastro;

    /// <summary>Nome da coluna do percentual alvo.</summary>
    private const string ColunaPercentual = "Cadastro_Percentual_Coluna";

    /// <summary>Nome da coluna do botão que abre a escolha de cor.</summary>
    private const string ColunaEscolherCor = "Cadastro_EscolherCor_Coluna";

    /// <summary>Nome da coluna que mostra a cor.</summary>
    private const string ColunaCor = "Cadastro_Cor_Coluna";

    /// <summary>
    /// Monta os controles do painel.
    /// </summary>
    public PainelDeCadastroSimples()
    {
        InitializeComponent();
        Cadastro_DataGridView.AutoGenerateColumns = false;
    }

    /// <summary>
    /// Define a tabela que o painel mantém. Deve ser chamado uma vez, antes de <see cref="Carregar"/>.
    /// </summary>
    /// <param name="cadastro">A tabela de apoio.</param>
    public void Configurar(ICadastroSimples cadastro)
    {
        _cadastro = cadastro;
        Cadastro_Oculta_Coluna.HeaderText = cadastro.Feminino ? "Oculta" : "Oculto";
        Cadastro_MostrarOcultas_CheckBox.Text = cadastro.Feminino ? "Mostrar ocultas" : "Mostrar ocultos";

        // A escolha extra (a natureza de um Custo, por exemplo) ganha uma coluna depois do nome.
        if (cadastro.Opcoes.Count > 0)
        {
            Cadastro_DataGridView.Columns.Insert(1, new DataGridViewTextBoxColumn
            {
                Name = "Cadastro_Opcao_Coluna",
                DataPropertyName = nameof(ItemDeCadastro.TextoOpcao),
                HeaderText = cadastro.TituloDaOpcao,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = 120
            });
        }

        if (cadastro is ICadastroComPercentualECor)
            AdicionarColunasDePercentualECor();
    }

    /// <summary>
    /// Acrescenta, depois do nome, as colunas "% Alvo" (editável na célula), o botão de cor e a cor escolhida.
    /// </summary>
    private void AdicionarColunasDePercentualECor()
    {
        // A lista deixa de ser só leitura para a célula do percentual; as outras colunas continuam protegidas.
        Cadastro_DataGridView.ReadOnly = false;
        foreach (DataGridViewColumn coluna in Cadastro_DataGridView.Columns)
            coluna.ReadOnly = true;

        var percentual = new DataGridViewTextBoxColumn
        {
            Name = ColunaPercentual,
            HeaderText = "% Alvo",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Width = 100
        };
        percentual.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        Cadastro_DataGridView.Columns.Insert(1, percentual);
        Cadastro_DataGridView.Columns.Insert(2, new DataGridViewButtonColumn
        {
            Name = ColunaEscolherCor,
            HeaderText = string.Empty,
            ReadOnly = true,
            Width = 50
        });
        Cadastro_DataGridView.Columns.Insert(3, new DataGridViewTextBoxColumn
        {
            Name = ColunaCor,
            HeaderText = "Cor",
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Width = 90
        });

        Cadastro_DataGridView.DataBindingComplete += Cadastro_DataGridView_DataBindingComplete;
        Cadastro_DataGridView.CellClick += Cadastro_DataGridView_CellClick;
        Cadastro_DataGridView.CellEndEdit += Cadastro_DataGridView_CellEndEdit;
        Cadastro_DataGridView.CellPainting += Cadastro_DataGridView_CellPainting;
        Cadastro_DataGridView.CellFormatting += Cadastro_DataGridView_CellFormatting;
    }

    /// <summary>
    /// Formata o percentual alvo como a célula o mostra.
    /// </summary>
    /// <param name="valor">Percentual gravado.</param>
    /// <returns>O número com duas casas, no formato brasileiro.</returns>
    private static string TextoDoPercentual(decimal valor) =>
        valor.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));

    /// <summary>
    /// Preenche os percentuais depois que as linhas são criadas e bloqueia a célula dos ocultos.
    /// </summary>
    /// <param name="sender">A lista.</param>
    /// <param name="e">Dados do evento.</param>
    private void Cadastro_DataGridView_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (DataGridViewRow linha in Cadastro_DataGridView.Rows)
        {
            if (linha.DataBoundItem is not ItemDeCadastro item)
                continue;

            var celula = linha.Cells[ColunaPercentual];
            celula.Value = TextoDoPercentual(item.PercentualAlvo);
            celula.ReadOnly = item.Oculto;
        }
    }

    /// <summary>
    /// Um clique começa a editar o percentual ou abre a escolha de cor.
    /// </summary>
    /// <param name="sender">A lista.</param>
    /// <param name="e">Célula clicada; o cabeçalho (linha -1) é ignorado.</param>
    private void Cadastro_DataGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || Cadastro_DataGridView.Rows[e.RowIndex].DataBoundItem is not ItemDeCadastro item)
            return;

        var coluna = Cadastro_DataGridView.Columns[e.ColumnIndex].Name;

        if (coluna == ColunaPercentual && !item.Oculto)
            Cadastro_DataGridView.BeginEdit(selectAll: true);
        else if (coluna == ColunaEscolherCor)
            EscolherCor(item);
    }

    /// <summary>
    /// Abre a escolha de cor e grava a que o usuário confirmar.
    /// </summary>
    /// <param name="item">Registro da linha clicada.</param>
    private void EscolherCor(ItemDeCadastro item)
    {
        using var janela = new ColorDialog { Color = PaletaDeCores.ParaCor(item.Cor), FullOpen = true };

        if (janela.ShowDialog(this) != DialogResult.OK)
            return;

        var cor = PaletaDeCores.ParaTexto(janela.Color);

        if (Executar(contexto => ((ICadastroComPercentualECor)Cadastro).DefinirCor(contexto, item.Id, cor)))
            Exibir(item.Id);
    }

    /// <summary>
    /// Grava o percentual ao sair da célula e relê a lista, que volta a mostrar o valor gravado.
    /// </summary>
    /// <param name="sender">A lista.</param>
    /// <param name="e">Célula editada.</param>
    private void Cadastro_DataGridView_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        var linha = Cadastro_DataGridView.Rows[e.RowIndex];

        if (Cadastro_DataGridView.Columns[e.ColumnIndex].Name != ColunaPercentual
            || linha.DataBoundItem is not ItemDeCadastro item)
            return;

        var texto = Convert.ToString(linha.Cells[e.ColumnIndex].Value) ?? string.Empty;

        // Abrir a célula e sair sem mudar nada não grava.
        if (texto == TextoDoPercentual(item.PercentualAlvo))
            return;

        var cadastro = (ICadastroComPercentualECor)Cadastro;

        if (Executar(contexto => cadastro.DefinirPercentualAlvo(contexto, item.Id, texto), out var recusa)
            && recusa is not null)
            MessageBox.Show(recusa, "Percentual alvo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // A lista não pode ser trocada enquanto o grid ainda está encerrando a edição.
        BeginInvoke(() => Exibir(Selecionado?.Id));
    }

    /// <summary>
    /// Desenha a paleta de pintor sobre o botão de cor.
    /// </summary>
    /// <param name="sender">A lista.</param>
    /// <param name="e">Célula sendo desenhada.</param>
    private void Cadastro_DataGridView_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Graphics is null
            || Cadastro_DataGridView.Columns[e.ColumnIndex].Name != ColunaEscolherCor)
            return;

        e.Paint(e.CellBounds, DataGridViewPaintParts.All);
        IconeDePaleta.Desenhar(e.Graphics, e.CellBounds);
        e.Handled = true;
    }

    /// <summary>
    /// Pinta a célula "Cor" com a cor do registro, também quando a linha está selecionada.
    /// </summary>
    /// <param name="sender">A lista.</param>
    /// <param name="e">Célula sendo formatada.</param>
    private void Cadastro_DataGridView_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle is null
            || Cadastro_DataGridView.Columns[e.ColumnIndex].Name != ColunaCor
            || Cadastro_DataGridView.Rows[e.RowIndex].DataBoundItem is not ItemDeCadastro item)
            return;

        var cor = PaletaDeCores.ParaCor(item.Cor);
        e.CellStyle.BackColor = cor;
        e.CellStyle.SelectionBackColor = cor;
    }

    /// <summary>
    /// Lê os registros do banco e os mostra.
    /// </summary>
    public void Carregar() => Exibir();

    /// <summary>
    /// A tabela exibida.
    /// </summary>
    /// <exception cref="InvalidOperationException"><see cref="Configurar"/> ainda não foi chamado.</exception>
    private ICadastroSimples Cadastro =>
        _cadastro ?? throw new InvalidOperationException("Chame Configurar antes de usar o painel.");

    /// <summary>
    /// O registro da linha selecionada, ou <c>null</c> se não houver seleção.
    /// </summary>
    private ItemDeCadastro? Selecionado =>
        Cadastro_DataGridView.SelectedRows.Count > 0
            ? Cadastro_DataGridView.SelectedRows[0].DataBoundItem as ItemDeCadastro
            : null;

    /// <summary>
    /// "a" ou "o", conforme o gênero da entidade.
    /// </summary>
    private string Artigo => Cadastro.Feminino ? "a" : "o";

    /// <summary>
    /// Relê o banco, respeitando "Mostrar ocultos", e seleciona uma linha.
    /// </summary>
    /// <param name="idASelecionar">Id do registro a selecionar; <c>null</c> ou ausente da lista seleciona o primeiro.</param>
    private void Exibir(int? idASelecionar = null)
    {
        var mostrarOcultos = Cadastro_MostrarOcultas_CheckBox.Checked;

        if (!Executar(contexto => Cadastro.Listar(contexto, mostrarOcultos), out var itens))
            return;

        var colunaAtual = Cadastro_DataGridView.CurrentCell?.ColumnIndex ?? 0;
        Cadastro_Oculta_Coluna.Visible = mostrarOcultos;
        Cadastro_DataGridView.DataSource = itens;

        var indice = itens.FindIndex(c => c.Id == idASelecionar);
        if (itens.Count > 0)
        {
            var linha = Cadastro_DataGridView.Rows[Math.Max(0, indice)];
            Cadastro_DataGridView.CurrentCell = linha.Cells[linha.Cells[colunaAtual].Visible ? colunaAtual : 0];
        }

        AtualizarBotoes();
    }

    /// <summary>
    /// Habilita os botões que dependem de uma seleção e ajusta o texto de "Ocultar"/"Reexibir".
    /// </summary>
    private void AtualizarBotoes()
    {
        var selecionado = Selecionado;

        Cadastro_Editar_Btn.Enabled = selecionado is not null;
        Cadastro_Excluir_Btn.Enabled = selecionado is not null;
        Cadastro_Ocultar_Btn.Enabled = selecionado is not null;
        Cadastro_Ocultar_Btn.Text = selecionado?.Oculto == true ? "Reexibir" : "Ocultar";
    }

    /// <summary>
    /// Executa uma operação no banco, avisando o usuário se ela falhar.
    /// </summary>
    /// <typeparam name="T">Tipo do resultado.</typeparam>
    /// <param name="operacao">O que fazer com o contexto.</param>
    /// <param name="resultado">O que a operação retornou; só é válido quando o método retorna verdadeiro.</param>
    /// <returns>Falso se a operação falhou.</returns>
    private bool Executar<T>(Func<GerenciadorDeInvestimentos_DBContext, T> operacao, out T resultado)
    {
        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            resultado = operacao(contexto);
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao acessar o cadastro ({Cadastro.Entidade}): {ex.Message}");
            resultado = default!;
            return false;
        }
    }

    /// <summary>
    /// Executa no banco uma operação sem resultado, avisando o usuário se ela falhar.
    /// </summary>
    /// <param name="operacao">O que fazer com o contexto.</param>
    /// <returns>Falso se a operação falhou.</returns>
    private bool Executar(Action<GerenciadorDeInvestimentos_DBContext> operacao) =>
        Executar(contexto =>
        {
            operacao(contexto);
            return true;
        }, out _);

    /// <summary>
    /// Pede o nome e grava. Enquanto o nome for recusado, avisa e pede de novo, mantendo o que foi digitado.
    /// </summary>
    /// <param name="item">Registro a renomear; <c>null</c> para adicionar um novo.</param>
    private void PedirNomeEGravar(ItemDeCadastro? item)
    {
        var id = item?.Id ?? -1;

        using var janela = new Frm_NomeDeCadastro(
            $"{(item is null ? "Adicionar" : "Editar")} {Cadastro.Entidade}", item?.Nome ?? string.Empty,
            Cadastro.TituloDaOpcao, Cadastro.Opcoes, item?.Opcao ?? 0);

        while (janela.ShowDialog(this) == DialogResult.OK)
        {
            var nome = janela.Nome;
            var opcao = janela.Opcao;

            if (!Executar(contexto => item is null
                    ? Cadastro.Adicionar(contexto, nome, opcao)
                    : Cadastro.Renomear(contexto, id, nome, opcao), out var resultado))
                return;

            switch (resultado)
            {
                case ResultadoCadastro.NomeVazio:
                    MessageBox.Show($"Informe o nome d{Artigo} {Cadastro.Entidade}.");
                    continue;

                case ResultadoCadastro.NomeRepetido:
                    if (TratarNomeRepetido(nome, id))
                        return;
                    continue;

                case ResultadoCadastro.NaturezaEmUso:
                    MessageBox.Show($"{char.ToUpper(Cadastro.TituloDaOpcao[0])}{Cadastro.TituloDaOpcao[1..].ToLower()} não pode mudar: há notas de corretagem que usam {Artigo} {Cadastro.Entidade}.");
                    continue;
            }

            // Gravado ou já não existe: nos dois casos a lista é relida.
            Executar(contexto => Cadastro.BuscarPorNome(contexto, nome, -1)?.Id, out var idGravado);
            Exibir(idGravado);
            return;
        }
    }

    /// <summary>
    /// Avisa que o nome já existe e, se o registro existente estiver oculto, oferece reexibi-lo.
    /// </summary>
    /// <param name="nome">Nome que o usuário tentou gravar.</param>
    /// <param name="idIgnorado">Id do registro que está sendo renomeado; -1 ao adicionar.</param>
    /// <returns>
    /// Verdadeiro se o assunto está encerrado (o existente foi reexibido ou houve erro);
    /// falso se o usuário deve informar outro nome.
    /// </returns>
    private bool TratarNomeRepetido(string nome, int idIgnorado)
    {
        if (!Executar(contexto => Cadastro.BuscarPorNome(contexto, nome, idIgnorado), out var existente))
            return true;

        if (existente is not { Oculto: true })
        {
            MessageBox.Show($"Já existe {Artigo} {Cadastro.Entidade} \"{existente?.Nome ?? nome.Trim()}\".");
            return false;
        }

        var oculto = Cadastro.Feminino ? "oculta" : "oculto";
        var pronome = Cadastro.Feminino ? "la" : "lo";
        var resposta = MessageBox.Show(
            $"Já existe {Artigo} {Cadastro.Entidade} \"{existente.Nome}\", que está {oculto}. Deseja reexibi-{pronome}?",
            $"{char.ToUpper(Cadastro.Entidade[0])}{Cadastro.Entidade[1..]} {oculto}",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (resposta != DialogResult.Yes)
            return false;

        if (Executar(contexto => Cadastro.DefinirOculto(contexto, existente.Id, oculto: false)))
            Exibir(existente.Id);

        return true;
    }

    /// <summary>
    /// Adiciona um registro.
    /// </summary>
    /// <param name="sender">Botão "Adicionar".</param>
    /// <param name="e">Dados do evento.</param>
    private void Cadastro_Adicionar_Btn_Click(object? sender, EventArgs e) => PedirNomeEGravar(null);

    /// <summary>
    /// Renomeia o registro selecionado.
    /// </summary>
    /// <param name="sender">Botão "Editar".</param>
    /// <param name="e">Dados do evento.</param>
    private void Cadastro_Editar_Btn_Click(object? sender, EventArgs e)
    {
        if (Selecionado is { } item)
            PedirNomeEGravar(item);
    }

    /// <summary>
    /// Duplo clique numa linha também abre a edição, menos nas colunas de percentual e de cor.
    /// </summary>
    /// <param name="sender">A lista.</param>
    /// <param name="e">Célula clicada; o cabeçalho (linha -1) é ignorado.</param>
    private void Cadastro_DataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0
            && Cadastro_DataGridView.Columns[e.ColumnIndex].Name is not (ColunaPercentual or ColunaEscolherCor or ColunaCor)
            && Selecionado is { } item)
            PedirNomeEGravar(item);
    }

    /// <summary>
    /// Apaga o registro selecionado, depois de confirmar. A tabela pode recusar e explicar o motivo.
    /// </summary>
    /// <param name="sender">Botão "Excluir".</param>
    /// <param name="e">Dados do evento.</param>
    private void Cadastro_Excluir_Btn_Click(object? sender, EventArgs e)
    {
        if (Selecionado is not { } item)
            return;

        var resposta = MessageBox.Show(
            $"Excluir {Artigo} {Cadastro.Entidade} \"{item.Nome}\"? Esta ação não pode ser desfeita.",
            $"Excluir {Cadastro.Entidade}", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

        if (resposta != DialogResult.Yes || !Executar(contexto => Cadastro.Excluir(contexto, item.Id), out var recusa))
            return;

        if (recusa is not null)
            MessageBox.Show(recusa, $"Excluir {Cadastro.Entidade}", MessageBoxButtons.OK, MessageBoxIcon.Information);

        Exibir();
    }

    /// <summary>
    /// Oculta o registro selecionado, ou o reexibe se já estiver oculto.
    /// </summary>
    /// <param name="sender">Botão "Ocultar"/"Reexibir".</param>
    /// <param name="e">Dados do evento.</param>
    private void Cadastro_Ocultar_Btn_Click(object? sender, EventArgs e)
    {
        if (Selecionado is not { } item)
            return;

        if (Executar(contexto => Cadastro.DefinirOculto(contexto, item.Id, !item.Oculto)))
            Exibir(item.Id);
    }

    /// <summary>
    /// Mostra ou esconde os registros ocultos, mantendo a seleção quando possível.
    /// </summary>
    /// <param name="sender">Caixa "Mostrar ocultas".</param>
    /// <param name="e">Dados do evento.</param>
    private void Cadastro_MostrarOcultas_CheckBox_CheckedChanged(object? sender, EventArgs e) =>
        Exibir(Selecionado?.Id);

    /// <summary>
    /// Ajusta os botões à linha selecionada.
    /// </summary>
    /// <param name="sender">A lista.</param>
    /// <param name="e">Dados do evento.</param>
    private void Cadastro_DataGridView_SelectionChanged(object? sender, EventArgs e) => AtualizarBotoes();
}
