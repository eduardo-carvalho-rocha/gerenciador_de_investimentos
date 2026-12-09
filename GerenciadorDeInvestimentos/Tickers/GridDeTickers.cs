using System.ComponentModel;
using System.Globalization;
using GerenciadorDeInvestimentos.Configuracao;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Tickers;

/// <summary>
/// Cuida do grid de tickers: as colunas de indicadores (acrescentadas às colunas fixas, que vêm do designer),
/// a ordenação e as linhas exibidas.
/// </summary>
internal sealed class GridDeTickers
{
    private readonly DataGridView _grid;

    /// <summary>
    /// Cultura brasileira usada para formatar os valores do grid (vírgula decimal, "R$" etc.).
    /// </summary>
    private readonly CultureInfo _culturaBr = new("pt-BR");

    public GridDeTickers(DataGridView grid)
    {
        _grid = grid;
        _grid.AutoGenerateColumns = false;
    }

    /// <summary>Nome da propriedade de <see cref="Ticker_Model"/> pela qual o grid está ordenado.</summary>
    public string OrdenarPor { get; private set; } = nameof(Ticker_Model.Ticker);

    /// <summary>Sentido da ordenação (verdadeiro = crescente).</summary>
    public bool OrdemCrescente { get; private set; } = true;

    /// <summary>
    /// As colunas de indicadores, na ordem em que aparecem no grid, com a largura de cada uma.
    /// As colunas fixas (Ticker, Empresa e Tipo) não fazem parte.
    /// </summary>
    public List<ColunaConfigurada> ColunasConfiguradas() =>
        _grid.Columns.Cast<DataGridViewColumn>()
            .Where(c => CatalogoColunasTicker.Obter(c.Name) is not null)
            .OrderBy(c => c.DisplayIndex)
            .Select(c => new ColunaConfigurada { Propriedade = c.Name, Largura = c.Width })
            .ToList();

    public bool Contem(string propriedade) => _grid.Columns.Contains(propriedade);

    /// <summary>
    /// Substitui as colunas de indicadores do grid pelas da configuração (na ordem e com as larguras salvas)
    /// e aplica a ordenação da configuração. Se a ordenação apontar para uma coluna que não existe no grid,
    /// usa a ordenação padrão por ticker. A coluna Tipo volta à sua posição original (logo após Empresa).
    /// Não atualiza as linhas do grid nem grava a configuração: isso fica a cargo de quem chamou.
    /// </summary>
    /// <param name="configuracao">Configuração a aplicar.</param>
    public void Aplicar(ConfiguracaoTickers configuracao)
    {
        // Remove os indicadores atuais (as colunas fixas não pertencem ao catálogo e permanecem).
        foreach (var existente in _grid.Columns.Cast<DataGridViewColumn>()
                     .Where(c => CatalogoColunasTicker.Obter(c.Name) is not null).ToList())
            _grid.Columns.Remove(existente);

        // Colunas de indicadores da configuração, na ordem salva.
        foreach (var coluna in configuracao.Colunas)
        {
            var campo = CatalogoColunasTicker.Obter(coluna.Propriedade);
            if (campo is not null)
                Adicionar(campo, coluna.Largura);
        }

        _grid.Columns[nameof(Ticker_Model.TipoAtivoNome)]!.DisplayIndex = 2;

        // Ordenação da configuração; se não for uma coluna do grid, usa a ordenação padrão por ticker.
        var valida = Contem(configuracao.OrdenarPor);
        OrdenarPor = valida ? configuracao.OrdenarPor : nameof(Ticker_Model.Ticker);
        OrdemCrescente = valida ? configuracao.OrdemCrescente : true;
    }

    /// <summary>
    /// Acrescenta ao grid, como última coluna, o indicador informado.
    /// O valor ausente (<c>null</c>) é exibido como zero e o tooltip do cabeçalho mostra a descrição do indicador.
    /// </summary>
    /// <param name="campo">Indicador do catálogo a exibir.</param>
    /// <param name="largura">Largura da coluna em pixels; <c>null</c> usa a largura padrão (140, ou 240 para colunas de texto).</param>
    public void Adicionar(ColunaTicker campo, int? largura = null)
    {
        // Não duplica uma coluna que já está no grid.
        if (Contem(campo.Propriedade))
            return;

        var ehTexto = campo.Formato == FormatoColunaTicker.Texto;
        var ehDataHora = campo.Formato == FormatoColunaTicker.DataHora;

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = campo.Propriedade,
            DataPropertyName = campo.Propriedade,
            HeaderText = campo.Titulo,
            ToolTipText = campo.Descricao,
            ReadOnly = true,
            Width = largura ?? (ehTexto ? 240 : ehDataHora ? 170 : 140),
            SortMode = DataGridViewColumnSortMode.Programmatic,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = campo.FormatoGrid,
                FormatProvider = _culturaBr,
                // O grid não aplica o formato ao NullValue, então o zero já vai formatado (ex.: "0,00%").
                // Colunas de texto não têm zero: o valor ausente aparece em branco, alinhado à esquerda.
                NullValue = ehTexto || ehDataHora ? string.Empty : 0m.ToString(campo.FormatoGrid, _culturaBr),
                Alignment = ehTexto ? DataGridViewContentAlignment.MiddleLeft
                    : ehDataHora ? DataGridViewContentAlignment.MiddleCenter
                    : DataGridViewContentAlignment.MiddleRight
            }
        });
    }

    /// <summary>
    /// Remove do grid a coluna do indicador informado.
    /// </summary>
    /// <returns>
    /// Verdadeiro se o grid estava ordenado por essa coluna: a ordenação volta a ser por ticker e as linhas
    /// precisam ser exibidas de novo.
    /// </returns>
    public bool Remover(string propriedade)
    {
        if (!Contem(propriedade))
            return false;

        _grid.Columns.Remove(propriedade);

        if (OrdenarPor != propriedade)
            return false;

        OrdenarPor = nameof(Ticker_Model.Ticker);
        OrdemCrescente = true;
        return true;
    }

    /// <summary>Ordena por essa coluna; repetir a mesma coluna inverte o sentido.</summary>
    public void AlternarOrdenacao(int indiceColuna)
    {
        var propriedade = _grid.Columns[indiceColuna].DataPropertyName;

        if (propriedade == OrdenarPor)
        {
            OrdemCrescente = !OrdemCrescente;
        }
        else
        {
            OrdenarPor = propriedade;
            OrdemCrescente = true;
        }
    }

    /// <summary>Ordena os tickers informados e os coloca como fonte de dados do grid.</summary>
    public void Exibir(IEnumerable<Ticker_Model> tickers)
    {
        var lista = FiltroDeTickers.Ordenar(tickers, OrdenarPor, OrdemCrescente);
        _grid.DataSource = new BindingList<Ticker_Model>(lista);
        AtualizarSetaOrdenacao();
    }

    /// <summary>
    /// Mostra a seta de ordenação apenas no cabeçalho da coluna ordenada.
    /// Também é chamada ao concluir a ligação com os dados: se o grid ainda não tinha sido exibido,
    /// ele refaz a ligação ao aparecer e apagaria as setas.
    /// </summary>
    public void AtualizarSetaOrdenacao()
    {
        foreach (DataGridViewColumn coluna in _grid.Columns)
        {
            coluna.HeaderCell.SortGlyphDirection = coluna.DataPropertyName == OrdenarPor
                ? (OrdemCrescente ? SortOrder.Ascending : SortOrder.Descending)
                : SortOrder.None;
        }
    }
}
