using System.Globalization;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.DBContext;

namespace GerenciadorDeInvestimentos.Consolidados;

/// <summary>
/// Aba "Consolidados": a carteira por tipo de ativo, numa tabela e num gráfico de pizza.
/// Os controles são criados no designer; nada é lido do banco antes de <see cref="Carregar"/>.
/// </summary>
public partial class AbaConsolidados : UserControl
{
    /// <summary>Cultura dos números exibidos.</summary>
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");

    /// <summary>
    /// Monta os controles da aba.
    /// </summary>
    public AbaConsolidados()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Lê a carteira e a mostra pela primeira vez.
    /// </summary>
    public void Carregar() => Recarregar();

    /// <summary>
    /// Relê o banco: preços, posições e tipos de ativo podem ter mudado em outra aba.
    /// </summary>
    public void Recarregar()
    {
        ResultadoConsolidado resultado;

        try
        {
            using var contexto = new GerenciadorDeInvestimentos_DBContext();
            resultado = LeitorDeConsolidados.Ler(contexto);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao consolidar a carteira: {ex.Message}");
            return;
        }

        Exibir(resultado);
    }

    /// <summary>
    /// Preenche a tabela, com a linha Total, as observações e o gráfico.
    /// </summary>
    /// <param name="resultado">A carteira consolidada.</param>
    private void Exibir(ResultadoConsolidado resultado)
    {
        Consolidados_DataGridView.Rows.Clear();

        foreach (var linha in resultado.Linhas)
        {
            var indice = Consolidados_DataGridView.Rows.Add(
                linha.Nome, Percentual(linha.PercentualAlvo), Moeda(linha.ValorAtual),
                Percentual(linha.PercentualAtual), TextoNecessario(linha));

            var celula = Consolidados_DataGridView.Rows[indice].Cells[Consolidados_Necessario_Coluna.Index];
            celula.Style.ForeColor = linha.Situacao switch
            {
                SituacaoDoTipo.Comprar => Color.Red,
                SituacaoDoTipo.Vender => Color.Blue,
                _ => Color.Empty
            };
        }

        var total = Consolidados_DataGridView.Rows.Add(
            "Total", Percentual(resultado.SomaDosAlvos), Moeda(resultado.Total),
            Percentual(resultado.Total > 0 ? 100 : 0), string.Empty);
        Consolidados_DataGridView.Rows[total].DefaultCellStyle.Font =
            new Font(Consolidados_DataGridView.Font, FontStyle.Bold);
        Consolidados_DataGridView.ClearSelection();

        Consolidados_Observacoes_Label.Text =
            string.Join(Environment.NewLine, ObservacoesDeConsolidados.Montar(resultado));

        Consolidados_Grafico.Fatias = resultado.Linhas
            .Select(l => new FatiaDePizza(l.Nome, l.PercentualAtual, PaletaDeCores.ParaCor(l.Cor)))
            .ToList();
    }

    /// <summary>
    /// Texto da coluna "R$ Necessário".
    /// </summary>
    /// <param name="linha">Linha do tipo.</param>
    /// <returns>O valor a comprar ou vender, "OK" ou "—".</returns>
    private static string TextoNecessario(LinhaConsolidada linha) => linha.Situacao switch
    {
        SituacaoDoTipo.Ok => "OK",
        SituacaoDoTipo.SemAlvo => "—",
        _ => Moeda(linha.ValorNecessario)
    };

    /// <summary>
    /// Formata um valor em reais.
    /// </summary>
    /// <param name="valor">Valor.</param>
    /// <returns>O texto, como "R$ 1.234,56".</returns>
    private static string Moeda(decimal valor) => valor.ToString("C2", Cultura);

    /// <summary>
    /// Formata um percentual.
    /// </summary>
    /// <param name="valor">Percentual de 0 a 100.</param>
    /// <returns>O texto, como "12,50%".</returns>
    private static string Percentual(decimal valor) => valor.ToString("N2", Cultura) + "%";
}
