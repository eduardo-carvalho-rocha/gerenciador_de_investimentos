using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// Calcula o que uma nota de corretagem muda em "Minha posição". A compra soma quantidade e entra no preço médio
/// junto com a parte dos Custos; a venda só diminui a quantidade. Cada Item guarda o efeito que causou, e por isso
/// alterar ou excluir um Item aplicado desfaz exatamente esse efeito antes de lançar o novo.
/// </summary>
public static class AtualizacaoDaPosicao
{
    /// <summary>
    /// Calcula o que gravar para deixar a posição de acordo com a nota. Considera os Itens novos ou ainda não
    /// aplicados, os Itens aplicados que foram alterados e os Itens aplicados que saíram da nota. Não grava nada.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados (a nota está nele ou foi lida dele).</param>
    /// <param name="nota">A nota, com Itens, Custos e Rateio carregados e o Rateio em dia.</param>
    /// <param name="removidos">Itens aplicados que o usuário tirou da nota nesta edição.</param>
    /// <returns>O plano, com os efeitos ou os erros.</returns>
    public static PlanoDePosicao Planejar(
        GerenciadorDeInvestimentos_DBContext contexto, NotaCorretagem_Model nota, IEnumerable<NotaCorretagem_Item_Model> removidos)
    {
        var plano = new PlanoDePosicao();
        var desfazer = new List<NotaCorretagem_Item_Model>(removidos.Where(i => i.Aplicado));
        var aplicar = new List<NotaCorretagem_Item_Model>();

        foreach (var item in nota.Itens)
        {
            if (!item.Aplicado)
                aplicar.Add(item);
            else if (MudouDesdeAAplicacao(item))
            {
                desfazer.Add(item);
                aplicar.Add(item);
            }
        }

        Simular(contexto, plano, desfazer, aplicar);
        return plano;
    }

    /// <summary>
    /// Calcula o que gravar para desfazer da posição tudo que a nota lançou, antes de ela ser excluída.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nota">A nota, com os Itens carregados.</param>
    /// <returns>O plano, com os efeitos ou os erros; sem efeito se a nota não tinha nada aplicado.</returns>
    public static PlanoDePosicao PlanejarExclusao(GerenciadorDeInvestimentos_DBContext contexto, NotaCorretagem_Model nota)
    {
        var plano = new PlanoDePosicao();
        Simular(contexto, plano, nota.Itens.Where(i => i.Aplicado).ToList(), []);
        return plano;
    }

    /// <summary>
    /// Diz se um Item aplicado deixou de bater com o que foi lançado.
    /// </summary>
    /// <param name="item">Item aplicado, com o Rateio em dia.</param>
    /// <returns>Verdadeiro se o Ticker, a operação, a quantidade ou (numa compra) o custo mudaram.</returns>
    private static bool MudouDesdeAAplicacao(NotaCorretagem_Item_Model item) =>
        item.TickerId != item.TickerAplicadoId
        || item.TipoOperacao != item.OperacaoAplicada
        || item.Quantidade != item.QtdAplicada
        || (item.TipoOperacao == TipoOperacaoItem.Compra
            && Math.Round(CustoDeCompra(item), 2) != Math.Round(item.CustoAplicado, 2));

    /// <summary>
    /// O custo de uma compra: o total pago mais a parte dos Custos de débito, menos a dos de crédito.
    /// </summary>
    /// <param name="item">Item de compra, com o Rateio em dia.</param>
    /// <returns>O custo, em reais.</returns>
    private static decimal CustoDeCompra(NotaCorretagem_Item_Model item) =>
        item.Total + item.Rateios.Sum(r =>
            r.CustoDetalhe?.CustoComum?.TipoOperacao == TipoOperacaoCusto.Credito ? -r.ValorMonetario : r.ValorMonetario);

    /// <summary>
    /// Executa os passos nas posições simuladas: primeiro desfaz o que mudou, depois lança as compras e por fim as
    /// vendas. Preenche o plano com os efeitos, os erros e o que gravar.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="plano">O plano a preencher.</param>
    /// <param name="desfazer">Itens aplicados cujo efeito deve ser desfeito.</param>
    /// <param name="aplicar">Itens cujo efeito deve ser lançado.</param>
    private static void Simular(
        GerenciadorDeInvestimentos_DBContext contexto, PlanoDePosicao plano,
        List<NotaCorretagem_Item_Model> desfazer, List<NotaCorretagem_Item_Model> aplicar)
    {
        if (desfazer.Count == 0 && aplicar.Count == 0)
            return;

        var ids = desfazer.Select(i => i.TickerAplicadoId ?? i.TickerId)
            .Concat(aplicar.Select(i => i.TickerId)).Distinct().ToList();
        var tickers = contexto.Ticker_Model.AsNoTracking().Where(t => ids.Contains(t.Id)).ToDictionary(t => t.Id);
        var simuladas = new Dictionary<int, PosicaoSimulada>();

        PosicaoSimulada Posicao(int tickerId)
        {
            if (simuladas.TryGetValue(tickerId, out var existente))
                return existente;

            var atual = contexto.PosicaoAtual_Model.AsNoTracking().FirstOrDefault(p => p.TickerId == tickerId);
            var nova = new PosicaoSimulada
            {
                Codigo = tickers[tickerId].Ticker,
                TickerId = tickerId,
                QtdInicial = atual?.Qtd ?? 0,
                PrecoInicial = atual?.PrecoMedio ?? 0
            };
            nova.Iniciar();
            simuladas[tickerId] = nova;
            plano.Posicoes.Add(nova);
            return nova;
        }

        foreach (var item in desfazer)
        {
            var posicao = Posicao(item.TickerAplicadoId ?? item.TickerId);
            if (item.OperacaoAplicada == TipoOperacaoItem.Venda)
                posicao.DesfazerVenda(item.QtdAplicada, item.CustoAplicado);
            else if (posicao.DesfazerCompra(item.QtdAplicada, item.CustoAplicado) is { } erro)
                plano.Erros.Add(erro);

            plano.Desfeitos.Add(item);
        }

        foreach (var item in aplicar.Where(i => i.TipoOperacao == TipoOperacaoItem.Compra))
        {
            var custo = CustoDeCompra(item);
            Posicao(item.TickerId).Comprar(item.Quantidade, custo);
            plano.Lancamentos.Add(new PlanoDePosicao.Lancamento(item, item.TickerId, TipoOperacaoItem.Compra, item.Quantidade, custo));
        }

        foreach (var item in aplicar.Where(i => i.TipoOperacao == TipoOperacaoItem.Venda))
        {
            if (Posicao(item.TickerId).Vender(item.Quantidade, out var retirado) is { } erro)
                plano.Erros.Add(erro);

            plano.Lancamentos.Add(new PlanoDePosicao.Lancamento(item, item.TickerId, TipoOperacaoItem.Venda, item.Quantidade, retirado));
        }

        // O que foi desfeito e relançado no mesmo plano continua aplicado: só deixa de estar aplicado o que não voltou.
        plano.Desfeitos.RemoveAll(d => plano.Lancamentos.Any(l => ReferenceEquals(l.Item, d)));

        foreach (var posicao in plano.Posicoes)
        {
            if (posicao.Qtd != posicao.QtdInicial || posicao.PrecoMedio != posicao.PrecoInicial)
                plano.Efeitos.Add(new EfeitoNaPosicao(
                    posicao.Codigo, posicao.QtdInicial, posicao.PrecoInicial, posicao.Qtd, posicao.PrecoMedio));
        }
    }
}
