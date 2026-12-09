using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// O que uma atualização muda na posição de um Ticker.
/// </summary>
/// <param name="Codigo">Código do Ticker.</param>
/// <param name="QtdAntes">Quantidade antes (0 se não havia Posição).</param>
/// <param name="PrecoAntes">Preço médio antes.</param>
/// <param name="QtdDepois">Quantidade depois (0 se a Posição deixa de existir).</param>
/// <param name="PrecoDepois">Preço médio depois.</param>
public sealed record EfeitoNaPosicao(
    string Codigo, decimal QtdAntes, decimal PrecoAntes, decimal QtdDepois, decimal PrecoDepois)
{
    /// <summary>
    /// O efeito escrito para o usuário, como "PETR4: 100 → 150 ações, preço médio R$ 30,00 → R$ 32,00".
    /// </summary>
    /// <returns>O texto do efeito.</returns>
    public override string ToString() => QtdDepois == 0
        ? $"{Codigo}: {QtdAntes:N0} → 0 (a posição deixa de existir)"
        : $"{Codigo}: {QtdAntes:N0} → {QtdDepois:N0}, preço médio {PrecoAntes:C2} → {PrecoDepois:C2}";
}

/// <summary>
/// A posição de um Ticker enquanto o plano é calculado: quantidade e valor de custo total (a base).
/// </summary>
public sealed class PosicaoSimulada
{
    /// <summary>Código do Ticker.</summary>
    public string Codigo { get; init; } = string.Empty;

    /// <summary>Id do Ticker da Posição.</summary>
    public int TickerId { get; init; }

    /// <summary>Quantidade antes de qualquer passo; 0 se não havia Posição.</summary>
    public decimal QtdInicial { get; init; }

    /// <summary>Preço médio antes de qualquer passo.</summary>
    public decimal PrecoInicial { get; init; }

    /// <summary>Quantidade atual da simulação.</summary>
    public decimal Qtd { get; private set; }

    /// <summary>Valor de custo total atual (preço médio vezes quantidade).</summary>
    public decimal Base { get; private set; }

    /// <summary>Preço médio atual da simulação.</summary>
    public decimal PrecoMedio => Qtd > 0 ? Base / Qtd : 0;

    /// <summary>
    /// Começa a simulação no estado inicial.
    /// </summary>
    public void Iniciar()
    {
        Qtd = QtdInicial;
        Base = QtdInicial * PrecoInicial;
    }

    /// <summary>
    /// Lança uma compra: soma a quantidade e o custo.
    /// </summary>
    /// <param name="quantidade">Quantidade comprada.</param>
    /// <param name="custo">Total pago, com a parte dos Custos da nota.</param>
    public void Comprar(decimal quantidade, decimal custo)
    {
        Qtd += quantidade;
        Base += custo;
    }

    /// <summary>
    /// Lança uma venda: tira a quantidade e a parte proporcional do custo; o preço médio não muda.
    /// </summary>
    /// <param name="quantidade">Quantidade vendida.</param>
    /// <param name="custoRetirado">O custo que saiu da posição.</param>
    /// <returns>Mensagem de erro se a venda é maior que a posição; <c>null</c> se deu certo.</returns>
    public string? Vender(decimal quantidade, out decimal custoRetirado)
    {
        custoRetirado = 0;
        if (quantidade > Qtd)
            return $"{Codigo}: a venda de {quantidade:N0} é maior que a posição ({Qtd:N0}).";

        custoRetirado = Qtd > 0 ? quantidade * Base / Qtd : 0;
        Qtd -= quantidade;
        Base = Qtd == 0 ? 0 : Base - custoRetirado;
        return null;
    }

    /// <summary>
    /// Desfaz uma compra já lançada, subtraindo exatamente o que ela somou.
    /// </summary>
    /// <param name="quantidade">Quantidade lançada na compra.</param>
    /// <param name="custo">Custo lançado na compra.</param>
    /// <returns>Mensagem de erro se subtrair deixaria a posição negativa; <c>null</c> se deu certo.</returns>
    public string? DesfazerCompra(decimal quantidade, decimal custo)
    {
        if (quantidade > Qtd || Base - custo < -0.01m)
            return $"{Codigo}: não dá para desfazer a compra de {quantidade:N0}, porque a posição atual ({Qtd:N0}) é menor.";

        Qtd -= quantidade;
        Base = Qtd == 0 ? 0 : Math.Max(0, Base - custo);
        return null;
    }

    /// <summary>
    /// Desfaz uma venda já lançada, devolvendo exatamente o que ela tirou.
    /// </summary>
    /// <param name="quantidade">Quantidade lançada na venda.</param>
    /// <param name="custo">Custo que saiu na venda.</param>
    public void DesfazerVenda(decimal quantidade, decimal custo)
    {
        Qtd += quantidade;
        Base += custo;
    }
}

/// <summary>
/// O resultado de calcular o que uma nota muda em "Minha posição": o efeito em cada Ticker, os erros que impedem
/// a atualização e o que gravar. Nada é gravado até <see cref="Aplicar"/>.
/// </summary>
public sealed class PlanoDePosicao
{
    /// <summary>Guarda o efeito lançado em um Item, para poder desfazê-lo.</summary>
    internal sealed record Lancamento(NotaCorretagem_Item_Model Item, int TickerId, TipoOperacaoItem Operacao, decimal Qtd, decimal Custo);

    /// <summary>Itens cujo efeito foi lançado neste plano.</summary>
    internal List<Lancamento> Lancamentos { get; } = new();

    /// <summary>Itens que deixaram de ser aplicados (foram desfeitos e não relançados).</summary>
    internal List<NotaCorretagem_Item_Model> Desfeitos { get; } = new();

    /// <summary>As posições simuladas que o plano toca.</summary>
    internal List<PosicaoSimulada> Posicoes { get; } = new();

    /// <summary>O que muda em cada Ticker; vazio se o plano não muda nada.</summary>
    public List<EfeitoNaPosicao> Efeitos { get; } = new();

    /// <summary>Motivos pelos quais a posição não pode ser atualizada; vazio se pode.</summary>
    public List<string> Erros { get; } = new();

    /// <summary>
    /// Verdadeiro se há alguma coisa a lançar ou desfazer.
    /// </summary>
    public bool TemEfeito => Efeitos.Count > 0 || Lancamentos.Count > 0 || Desfeitos.Count > 0;

    /// <summary>
    /// Grava no contexto as Posições novas, alteradas ou removidas e marca os Itens como aplicados (ou não). Quem
    /// chama salva o contexto, para que a nota e a posição vão juntas.
    /// </summary>
    /// <param name="contexto">Contexto que acompanha a nota.</param>
    /// <exception cref="InvalidOperationException">O plano tem erros e não pode ser aplicado.</exception>
    public void Aplicar(GerenciadorDeInvestimentos_DBContext contexto)
    {
        if (Erros.Count > 0)
            throw new InvalidOperationException("O plano tem erros e não pode ser aplicado.");

        var agora = DateTime.Now;

        foreach (var simulada in Posicoes)
        {
            var existente = contexto.PosicaoAtual_Model.FirstOrDefault(p => p.TickerId == simulada.TickerId);

            if (simulada.Qtd == 0)
            {
                if (existente is not null)
                    contexto.PosicaoAtual_Model.Remove(existente);
                continue;
            }

            if (existente is null)
            {
                existente = new PosicaoAtual_Model { TickerId = simulada.TickerId };
                contexto.PosicaoAtual_Model.Add(existente);
            }

            existente.Qtd = simulada.Qtd;
            existente.PrecoMedio = simulada.PrecoMedio;
            existente.DtCadastro = agora; // data e hora da criação ou da última atualização
        }

        foreach (var item in Desfeitos)
        {
            item.Aplicado = false;
            item.TickerAplicadoId = null;
            item.OperacaoAplicada = null;
            item.QtdAplicada = 0;
            item.CustoAplicado = 0;
        }

        foreach (var lancamento in Lancamentos)
        {
            var item = lancamento.Item;
            item.Aplicado = true;
            item.TickerAplicadoId = lancamento.TickerId;
            item.OperacaoAplicada = lancamento.Operacao;
            item.QtdAplicada = lancamento.Qtd;
            item.CustoAplicado = lancamento.Custo;
        }
    }
}
