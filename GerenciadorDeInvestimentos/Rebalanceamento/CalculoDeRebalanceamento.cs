namespace GerenciadorDeInvestimentos.Rebalanceamento;

/// <summary>Como a quantidade a comprar é arredondada para ações inteiras. A ordem é a dos itens do combo.</summary>
public enum Arredondamento
{
    ParaCima,
    ParaBaixo
}

/// <summary>O que fazer com o que passa do alvo. A ordem é a dos itens do combo.</summary>
public enum Excedente
{
    Manter,
    Vender
}

/// <summary>Situação de um ticker no rebalanceamento. A ordem dos valores é a ordem das linhas na tela.</summary>
public enum StatusRebalanceamento
{
    NOVO,
    MANTER,
    VENDER
}

/// <summary>O que fazer com um ticker (coluna "Ação").</summary>
public enum Ordem
{
    COMPRAR,

    /// <summary>A venda zera a posição.</summary>
    VenderTudo,

    /// <summary>Há venda, mas parte continua na carteira.</summary>
    VenderParcial
}

/// <summary>Como cada ordem é apresentada, na tela e no Excel.</summary>
public static class ApresentacaoDaOrdem
{
    public static string Texto(this Ordem ordem) => ordem switch
    {
        Ordem.VenderTudo => "VENDER TUDO",
        Ordem.VenderParcial => "VENDER PARCIAL",
        _ => "COMPRAR"
    };

    public static Color Cor(this Ordem ordem) => ordem switch
    {
        Ordem.VenderTudo => Color.Red,
        Ordem.VenderParcial => Color.DarkOrange,
        _ => Color.Blue
    };
}

/// <summary>
/// Um ticker que está recomendado, em carteira ou ambos.
/// </summary>
/// <param name="Ticker">Código de negociação.</param>
/// <param name="Empresa">Nome da empresa; vazio se o ticker não está cadastrado.</param>
/// <param name="PrecoAtual">Última cotação; <c>null</c> ou zero conta como sem cotação.</param>
/// <param name="RecomendadoTickerId">Id do ticker quando ele é recomendado; <c>null</c> caso contrário.</param>
/// <param name="TemPosicao">Se o ticker está em carteira.</param>
/// <param name="PrecoMedio">Preço médio de compra (zero sem posição).</param>
/// <param name="Qtd">Quantidade em carteira (zero sem posição).</param>
/// <param name="AtualizadoEm">Quando o ticker (e o preço) foi atualizado; <c>null</c> se não se sabe.</param>
public sealed record AtivoRebalanceamento(
    string Ticker,
    string Empresa,
    decimal? PrecoAtual,
    int? RecomendadoTickerId,
    bool TemPosicao,
    decimal PrecoMedio,
    decimal Qtd,
    DateTime? AtualizadoEm = null)
{
    /// <summary>Se o preço foi atualizado no dia informado (ou depois).</summary>
    public bool EstaAtual(DateTime hoje) => AtualizadoEm >= hoje.Date;
}

/// <summary>
/// Uma linha do rebalanceamento. Campos <c>null</c> ficam em branco na tela.
/// </summary>
public sealed record LinhaRebalanceamento(AtivoRebalanceamento Ativo, StatusRebalanceamento Status, Ordem Ordem)
{
    /// <summary>Preço atual menos preço médio.</summary>
    public decimal? VariacaoValor { get; init; }

    /// <summary>Variação em percentual do preço médio (-20 = caiu 20%).</summary>
    public decimal? VariacaoPercentual { get; init; }

    /// <summary>Ganho (positivo) ou perda (negativo) de toda a posição.</summary>
    public decimal? VariacaoTotal { get; init; }

    /// <summary>Quantidade a comprar ou a vender, conforme a <see cref="Ordem"/>.</summary>
    public decimal? Quantidade { get; init; }

    public decimal? ValorCompra { get; init; }

    public decimal? ValorVenda { get; init; }

    public decimal? PercentualAtual { get; init; }

    /// <summary>Quantidade em carteira depois da compra ou venda; <c>null</c> ao vender tudo ou sem cotação.</summary>
    public decimal? QtdApos { get; init; }

    /// <summary><see cref="QtdApos"/> vezes o preço atual; <c>null</c> nos mesmos casos.</summary>
    public decimal? ValorApos { get; init; }

    /// <summary>Quanto <see cref="ValorApos"/> representa da carteira depois das operações; <c>null</c> nos mesmos casos.</summary>
    public decimal? PercentualApos { get; init; }
}

/// <summary>Linhas e totais do rebalanceamento.</summary>
/// <param name="Linhas">Ordenadas por status (NOVO, MANTER, VENDER) e ticker.</param>
/// <param name="TotalCompras">Soma das compras.</param>
/// <param name="DinheiroParaCompras">Novo aporte, mais as vendas das não recomendadas, mais o excedente vendido.</param>
/// <param name="VendasNaoRecomendadas">Valor das posições com status VENDER.</param>
/// <param name="VendasDeExcesso">Valor do excedente vendido das recomendadas; zero quando é mantido.</param>
/// <param name="TotalRecomendados">Quantidade de ações recomendadas (para conferir a meta).</param>
/// <param name="RecomendadosSemCotacao">Recomendadas que ficaram fora do cálculo por falta de preço.</param>
public sealed record ResultadoRebalanceamento(
    IReadOnlyList<LinhaRebalanceamento> Linhas,
    decimal TotalCompras,
    decimal DinheiroParaCompras,
    decimal VendasNaoRecomendadas,
    decimal VendasDeExcesso,
    int TotalRecomendados,
    IReadOnlyList<string> RecomendadosSemCotacao)
{
    // Os dados abaixo são do equilíbrio de um tipo de ativo; não são preenchidos quando vários tipos são juntados.

    /// <summary>Em quantas partes o total é dividido: o maior entre a meta e o número de recomendadas.</summary>
    public int Divisor { get; init; }

    /// <summary>Quantas recomendadas têm excedente (ao menos uma ação inteira acima do alvo).</summary>
    public int TickersComExcedente { get; init; }

    /// <summary>
    /// Quanto manter o excedente exige investir a mais que vendê-lo: o necessário para todas as partes chegarem ao
    /// valor da maior posição. É calculado qualquer que seja a opção; zero sem excedente.
    /// </summary>
    public decimal ValorAMaisParaManter { get; init; }

    /// <summary>Parte do total que cabe aos tickers que faltam para a meta.</summary>
    public decimal ValorReservado { get; init; }

    /// <summary>Quanto as recomendadas com cotação valem hoje, antes das operações.</summary>
    public decimal ValorAtualRecomendados { get; init; }

    /// <summary>Se há mais recomendadas que a meta; então são elas que definem o divisor.</summary>
    public bool PassouDaMeta { get; init; }

    /// <summary>
    /// Total sobre o qual o percentual após a operação é calculado: as recomendadas depois das operações, mais a parte
    /// reservada a quem falta ou está sem cotação.
    /// </summary>
    public decimal ValorTotalApos { get; init; }

    /// <summary>O peso de equilíbrio de cada ticker, em percentual (5 = 5%); zero sem divisor.</summary>
    public decimal PercentualDeEquilibrio => Divisor > 0 ? 100m / Divisor : 0;

    /// <summary>Quantas recomendações faltam para a meta; zero quando ela foi atingida ou passada.</summary>
    public int TickersFaltantes => Math.Max(0, Divisor - TotalRecomendados);
}

/// <summary>
/// Rebalanceamento: todas as ações recomendadas devem pesar o mesmo. Classe pura (sem banco ou tela).
/// </summary>
public static class CalculoDeRebalanceamento
{
    /// <summary>Casas usadas para eliminar o resíduo das divisões antes de arredondar para ações inteiras.</summary>
    private const int CasasDoResiduo = 8;

    /// <summary>
    /// Calcula o rebalanceamento. O alvo de cada ação é (valor atual das recomendadas + dinheiro disponível)
    /// dividido pelo maior entre a meta e o número de recomendadas; mantendo um excedente, o alvo sobe para o valor
    /// da maior posição recomendada. As compras completam cada ação até o alvo, mesmo passando do dinheiro; as não
    /// recomendadas são sempre vendidas e o dinheiro delas entra nas compras.
    /// Parâmetros: ativos, valorInformado, meta, excedente e arredondamento.
    /// Retorno: as linhas e os totais do rebalanceamento.
    /// </summary>
    /// <param name="ativos">Recomendadas e posições.</param>
    /// <param name="valorInformado">Novo aporte.</param>
    /// <param name="meta">Quantidade de tickers que a carteira deve conter.</param>
    /// <param name="excedente">Se o que passa do alvo é vendido ou mantido.</param>
    /// <param name="arredondamento">Arredondamento das compras (o excedente vendido é sempre para baixo).</param>
    /// <returns>As linhas e os totais; sem recomendadas, só as vendas.</returns>
    public static ResultadoRebalanceamento Calcular(
        IReadOnlyList<AtivoRebalanceamento> ativos,
        decimal valorInformado,
        int meta,
        Excedente excedente,
        Arredondamento arredondamento)
    {
        var vendasNaoRecomendadas = ativos
            .Where(a => a.RecomendadoTickerId is null)
            .Sum(a => a.Qtd * (a.PrecoAtual ?? 0));
        var disponivel = valorInformado + vendasNaoRecomendadas;

        var participantes = ativos.Where(a => a.RecomendadoTickerId is not null && TemCotacao(a)).ToList();
        var valorAtual = participantes.Sum(Valor);
        var totalRecomendados = ativos.Count(a => a.RecomendadoTickerId is not null);
        var divisor = Math.Max(1, Math.Max(meta, totalRecomendados));
        var alvo = (valorAtual + disponivel) / divisor;

        // O excedente é calculado mesmo quando é mantido, para informar quanto a venda dele mudaria.
        var excessos = new Dictionary<AtivoRebalanceamento, decimal>();
        foreach (var ativo in participantes.Where(a => Valor(a) > alvo))
        {
            var qtd = Math.Min(Math.Floor(ativo.Qtd), Math.Floor(Acoes(Valor(ativo) - alvo, ativo)));
            if (qtd > 0)
                excessos[ativo] = qtd;
        }

        var tickersComExcedente = excessos.Count;
        var maiorValor = tickersComExcedente > 0 ? participantes.Max(Valor) : alvo;
        var valorAMaisParaManter = (maiorValor - alvo) * divisor;
        var vendasDeExcesso = excedente == Excedente.Vender ? excessos.Sum(e => e.Value * e.Key.PrecoAtual!.Value) : 0;

        // Sem vender, o equilíbrio só vem levando os demais até o valor da maior posição.
        if (excedente == Excedente.Manter)
        {
            excessos.Clear();
            alvo = maiorValor;
        }

        var compras = new Dictionary<AtivoRebalanceamento, decimal>();
        foreach (var ativo in participantes)
        {
            var acoes = Acoes(Math.Max(0, alvo - Valor(ativo)), ativo);
            compras[ativo] = arredondamento == Arredondamento.ParaCima ? Math.Ceiling(acoes) : Math.Floor(acoes);
        }

        var totalCompras = compras.Sum(c => c.Value * c.Key.PrecoAtual!.Value);

        // A parte de quem falta (ou está sem cotação) entra no total dos percentuais, para o alvo aparecer como é.
        var valorApos = valorAtual + totalCompras - vendasDeExcesso + alvo * (divisor - participantes.Count);

        var linhas = ativos
            .Select(a => MontarLinha(a, compras, excessos, valorAtual, valorApos))
            .OrderBy(l => l.Status)
            .ThenBy(l => l.Ativo.Ticker, StringComparer.Ordinal)
            .ToList();

        return new ResultadoRebalanceamento(
            linhas,
            totalCompras,
            disponivel + vendasDeExcesso,
            vendasNaoRecomendadas,
            vendasDeExcesso,
            totalRecomendados,
            ativos.Where(a => a.RecomendadoTickerId is not null && !TemCotacao(a))
                  .Select(a => a.Ticker).Order(StringComparer.Ordinal).ToList())
        {
            Divisor = divisor,
            PassouDaMeta = totalRecomendados > meta,
            ValorTotalApos = valorApos,
            ValorAtualRecomendados = valorAtual,
            TickersComExcedente = tickersComExcedente,
            ValorAMaisParaManter = valorAMaisParaManter,
            ValorReservado = alvo * Math.Max(0, divisor - totalRecomendados)
        };
    }

    private static bool TemCotacao(AtivoRebalanceamento ativo) => ativo.PrecoAtual > 0;

    private static decimal Valor(AtivoRebalanceamento ativo) => ativo.Qtd * ativo.PrecoAtual!.Value;

    private static decimal Acoes(decimal valor, AtivoRebalanceamento ativo) =>
        Math.Round(valor / ativo.PrecoAtual!.Value, CasasDoResiduo);

    private static LinhaRebalanceamento MontarLinha(
        AtivoRebalanceamento ativo,
        IReadOnlyDictionary<AtivoRebalanceamento, decimal> compras,
        IReadOnlyDictionary<AtivoRebalanceamento, decimal> excessos,
        decimal valorAtual,
        decimal valorApos)
    {
        var recomendado = ativo.RecomendadoTickerId is not null;
        var status = !recomendado ? StatusRebalanceamento.VENDER
            : ativo.TemPosicao ? StatusRebalanceamento.MANTER
            : StatusRebalanceamento.NOVO;
        var vendeExcesso = excessos.TryGetValue(ativo, out var qtdExcesso);

        // A não recomendada sai inteira; no excesso, o que decide é sobrar ou não alguma coisa na carteira.
        var ordem = !recomendado ? Ordem.VenderTudo
            : !vendeExcesso ? Ordem.COMPRAR
            : qtdExcesso >= ativo.Qtd ? Ordem.VenderTudo
            : Ordem.VenderParcial;
        var linha = new LinhaRebalanceamento(ativo, status, ordem);

        // A quantidade a vender de uma não recomendada é conhecida mesmo sem preço.
        if (!recomendado)
            linha = linha with { Quantidade = ativo.Qtd };

        if (!TemCotacao(ativo))
            return linha;

        var preco = ativo.PrecoAtual!.Value;

        if (ativo.TemPosicao && ativo.PrecoMedio > 0)
        {
            var variacao = preco - ativo.PrecoMedio;
            linha = linha with
            {
                VariacaoValor = variacao,
                VariacaoPercentual = variacao / ativo.PrecoMedio * 100,
                VariacaoTotal = variacao * ativo.Qtd
            };
        }

        if (!recomendado)
            return linha with { ValorVenda = Valor(ativo) };

        var compra = compras[ativo];
        var venda = vendeExcesso ? qtdExcesso : 0;

        // Quem vende tudo não fica com nada na carteira: as colunas de depois ficam em branco.
        decimal? qtdApos = ordem == Ordem.VenderTudo ? null : ativo.Qtd + compra - venda;

        return linha with
        {
            Quantidade = vendeExcesso ? venda : compra,
            ValorCompra = vendeExcesso ? null : compra * preco,
            ValorVenda = vendeExcesso ? venda * preco : null,
            PercentualAtual = valorAtual > 0 ? Valor(ativo) / valorAtual * 100 : 0,
            QtdApos = qtdApos,
            ValorApos = qtdApos * preco,
            PercentualApos = qtdApos is null ? null : valorApos > 0 ? qtdApos * preco / valorApos * 100 : 0
        };
    }
}
