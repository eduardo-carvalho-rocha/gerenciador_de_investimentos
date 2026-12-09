using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// Uma ordem do Rebalanceamento que vira Item de uma nota.
/// </summary>
/// <param name="Ticker">Código do Ticker.</param>
/// <param name="Operacao">Compra ou venda.</param>
/// <param name="ValorUnitario">Preço atual do Ticker.</param>
/// <param name="Quantidade">Quantidade a comprar ou vender.</param>
public sealed record OrdemParaNota(string Ticker, TipoOperacaoItem Operacao, decimal ValorUnitario, decimal Quantidade);

/// <summary>
/// Monta uma nota de corretagem a partir das ordens do Rebalanceamento.
/// </summary>
public static class NotaDoRebalanceamento
{
    /// <summary>
    /// Cria a nota (ainda sem gravar) com um Item para cada ordem cujo Ticker está cadastrado, com os Custos
    /// visíveis zerados.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados; a nota é adicionada a ele.</param>
    /// <param name="data">Data da nota.</param>
    /// <param name="corretoraId">Id da corretora.</param>
    /// <param name="numero">Número da nota, se o usuário informou.</param>
    /// <param name="ordens">As ordens do Rebalanceamento.</param>
    /// <param name="semCadastro">Códigos das ordens cujo Ticker não está cadastrado e que ficaram de fora.</param>
    /// <returns>A nota criada.</returns>
    public static NotaCorretagem_Model Criar(
        GerenciadorDeInvestimentos_DBContext contexto, DateTime data, int corretoraId, string? numero,
        IEnumerable<OrdemParaNota> ordens, out List<string> semCadastro)
    {
        var lista = ordens.ToList();
        var codigos = lista.Select(o => o.Ticker).Distinct().ToList();
        var tickers = contexto.Ticker_Model.Where(t => codigos.Contains(t.Ticker)).ToDictionary(t => t.Ticker, t => t.Id);

        var nota = CadastroDeNotaCorretagem.NovaNota(contexto, data, corretoraId, numero);
        semCadastro = new List<string>();

        foreach (var ordem in lista)
        {
            if (!tickers.TryGetValue(ordem.Ticker, out var tickerId))
            {
                semCadastro.Add(ordem.Ticker);
                continue;
            }

            CadastroDeNotaCorretagem.AdicionarItem(nota, tickerId, ordem.Operacao, ordem.ValorUnitario, ordem.Quantidade);
        }

        return nota;
    }
}
