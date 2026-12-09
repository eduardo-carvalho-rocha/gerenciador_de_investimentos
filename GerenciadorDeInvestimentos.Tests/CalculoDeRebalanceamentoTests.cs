using GerenciadorDeInvestimentos.Rebalanceamento;

namespace GerenciadorDeInvestimentos.Tests;

public class CalculoDeRebalanceamentoTests
{
    // Carteira dos exemplos: PETR4 recomendada com R$ 3.000, VALE3 recomendada e nova,
    // ITUB4 não recomendada com R$ 2.000.
    private static readonly AtivoRebalanceamento Petr4 = new("PETR4", "Petrobras", 10m, 1, true, 8m, 300m);
    private static readonly AtivoRebalanceamento Vale3 = new("VALE3", "Vale", 10m, 2, false, 0m, 0m);
    private static readonly AtivoRebalanceamento Itub4 = new("ITUB4", "Itaú", 20m, null, true, 25m, 100m);

    /// <summary>Calcula com a carteira dos exemplos, ou com os ativos informados.</summary>
    /// <param name="excedente">Manter ou vender o excedente.</param>
    /// <param name="valor">Novo aporte.</param>
    /// <param name="meta">Tickers que a carteira deve conter.</param>
    /// <param name="arredondamento">Arredondamento das compras.</param>
    /// <param name="ativos">Vazio usa PETR4, VALE3 e ITUB4.</param>
    /// <returns>O resultado do cálculo.</returns>
    private static ResultadoRebalanceamento Calcular(
        Excedente excedente = Excedente.Manter,
        decimal valor = 1000m,
        int meta = 2,
        Arredondamento arredondamento = Arredondamento.ParaBaixo,
        params AtivoRebalanceamento[] ativos) =>
        CalculoDeRebalanceamento.Calcular(
            ativos.Length > 0 ? ativos : [Petr4, Vale3, Itub4], valor, meta, excedente, arredondamento);

    private static LinhaRebalanceamento Linha(ResultadoRebalanceamento resultado, string ticker) =>
        resultado.Linhas.Single(l => l.Ativo.Ticker == ticker);

    [Fact]
    public void DefineStatusEOrdemEOrdenaAsLinhas()
    {
        var resultado = Calcular();

        Assert.Equal(
            [("VALE3", StatusRebalanceamento.NOVO, Ordem.COMPRAR),
             ("PETR4", StatusRebalanceamento.MANTER, Ordem.COMPRAR),
             ("ITUB4", StatusRebalanceamento.VENDER, Ordem.VenderTudo)],
            resultado.Linhas.Select(l => (l.Ativo.Ticker, l.Status, l.Ordem)));
        Assert.Equal(2, resultado.TotalRecomendados);
    }

    /// <summary>Mantendo o excedente, as compras completam o alvo e as vendas entram no dinheiro.</summary>
    [Fact]
    public void ComprasCompletamOAlvoEAsVendasEntramNoDinheiro()
    {
        // Total 3.000 + 1.000 + 2.000 das vendas = 6.000; alvo 3.000.
        var resultado = Calcular();

        Assert.Equal(2000m, resultado.VendasNaoRecomendadas);
        Assert.Equal(3000m, resultado.DinheiroParaCompras);
        Assert.Equal(3000m, resultado.TotalCompras);
        Assert.Equal(0m, resultado.VendasDeExcesso);
        Assert.Equal(50m, resultado.PercentualDeEquilibrio);
    }

    /// <summary>Mantendo o excedente, os demais são comprados até o valor da maior posição.</summary>
    [Fact]
    public void MantendoOExcedenteOsDemaisChegamAoValorDaMaiorPosicao()
    {
        var resultado = Calcular(valor: 200m, ativos: [Petr4 with { Qtd = 70m }, Vale3 with { TemPosicao = true, Qtd = 10m }]);

        Assert.Equal(1, resultado.TickersComExcedente);
        Assert.Equal(400m, resultado.ValorAMaisParaManter);
        Assert.Equal(600m, resultado.TotalCompras);
        Assert.Equal(200m, resultado.DinheiroParaCompras);
        Assert.All(resultado.Linhas, l => Assert.Equal(50m, l.PercentualApos));
    }

    /// <summary>A parte de quem falta também acompanha a maior posição.</summary>
    [Fact]
    public void MantendoOExcedenteQuemFaltaTambemPrecisaDoValorDaMaiorPosicao()
    {
        var resultado = Calcular(valor: 0m, meta: 4, ativos: [Petr4, Vale3]);

        Assert.Equal(3000m, resultado.TotalCompras);
        Assert.Equal(6000m, resultado.ValorReservado);
        Assert.Equal(25m, Linha(resultado, "PETR4").PercentualApos);

        // 12.000 no fim = 3.000 que já tem + 3.000 em compras + 6.000 de quem falta; só há 0 disponível.
        var rodape = ResumoDeRebalanceamento.Rodape(resultado, Excedente.Manter, 0m, "Ações");
        Assert.Contains("valor total de R$ 12.000,00", rodape);
        Assert.Contains("faltam R$ 9.000,00 além do disponível", rodape);
    }

    /// <summary>Com menos recomendadas que a meta, a parte de quem falta fica reservada.</summary>
    [Fact]
    public void MetaMaiorQueAsRecomendadasReservaAParteDeQuemFalta()
    {
        var resultado = Calcular(meta: 4, ativos: [Vale3]);

        Assert.Equal(250m, resultado.TotalCompras);
        Assert.Equal(750m, resultado.ValorReservado);
        Assert.Equal(3, resultado.TickersFaltantes);
        Assert.Equal(25m, Linha(resultado, "VALE3").PercentualApos);
    }

    /// <summary>Com mais recomendadas que a meta, o total é dividido por elas.</summary>
    [Fact]
    public void MaisRecomendadasQueAMetaDivideEntreTodas()
    {
        var resultado = Calcular(meta: 1);

        Assert.Equal(50m, resultado.PercentualDeEquilibrio);
        Assert.Equal(0, resultado.TickersFaltantes);
    }

    /// <summary>O rodapé diz o valor final da carteira e quanto falta ou sobra para chegar a ele.</summary>
    [Fact]
    public void RodapeInformaOValorFinalEOQueFaltaOuSobra()
    {
        var falta = ResumoDeRebalanceamento.Rodape(
            Calcular(valor: 200m, ativos: [Petr4 with { Qtd = 70m }, Vale3]), Excedente.Manter, 200m, "Ações");
        var reserva = ResumoDeRebalanceamento.Rodape(Calcular(meta: 4, ativos: [Vale3]), Excedente.Vender, 1000m, "Ações");

        Assert.Contains("1 Ticker está acima de 50% da carteira", falta);
        Assert.Contains("vai manter o excedente", falta);
        Assert.Contains("que você já tem em recomendados", falta);
        Assert.Contains("para chegar a esse valor faltam", falta);
        Assert.Contains("(sobram R$ 0,00)", reserva);
        Assert.Contains("os 3 Tickers que faltam", reserva);
    }

    /// <summary>O detalhe do ticker mostra a operação e quanto ele passa a representar.</summary>
    [Fact]
    public void DetalheExplicaACompraAVendaEONaoRecomendado()
    {
        var resultado = Calcular(Excedente.Vender);

        var compra = ResumoDeRebalanceamento.Detalhe(resultado, Linha(resultado, "VALE3"), "Ações");
        var saida = ResumoDeRebalanceamento.Detalhe(resultado, Linha(resultado, "ITUB4"), "Ações");

        Assert.StartsWith("Como você deseja ter 2 Tickers, cada um deve representar 50,00% da carteira de Ações", compra);
        Assert.Contains("Para 'VALE3' é necessário comprar 300 unidades", compra);
        Assert.Contains("vai representar 50,00%", compra);
        Assert.Contains("Para 'ITUB4', que não é recomendado, é necessário vender 100 unidades", saida);
        Assert.Contains("vai representar 0,00%", saida);
    }

    [Fact]
    public void VendeOExcessoEUsaODinheiroNasCompras()
    {
        var resultado = Calcular(Excedente.Vender, ativos: [Petr4, Vale3]);

        var petr4 = Linha(resultado, "PETR4");
        Assert.Equal(StatusRebalanceamento.MANTER, petr4.Status);
        Assert.Equal(Ordem.VenderParcial, petr4.Ordem);
        Assert.Equal(100m, petr4.Quantidade);
        Assert.Equal(1000m, petr4.ValorVenda);
        Assert.Null(petr4.ValorCompra);
        Assert.Equal(200m, Linha(resultado, "VALE3").Quantidade);
        Assert.Equal(2000m, resultado.DinheiroParaCompras);
        Assert.Equal(1000m, resultado.VendasDeExcesso);
        Assert.Equal(50m, petr4.PercentualApos);
        Assert.Equal(50m, Linha(resultado, "VALE3").PercentualApos);
    }

    [Fact]
    public void ExcessoEVendidoEmAcoesInteirasParaBaixo()
    {
        // Alvo 2.000; o excesso de 1.000 vira 3 ações de R$ 300 (R$ 900).
        var cara = new AtivoRebalanceamento("CARA3", "", 300m, 1, true, 300m, 10m);

        var resultado = Calcular(Excedente.Vender, ativos: [cara, Vale3]);

        Assert.Equal(900m, resultado.VendasDeExcesso);
        Assert.Equal(1900m, resultado.DinheiroParaCompras);
        Assert.Equal(2000m, resultado.TotalCompras);
    }

    [Theory]
    [InlineData(Arredondamento.ParaBaixo, 33)]
    [InlineData(Arredondamento.ParaCima, 34)]
    public void ArredondaACompraParaAcoesInteiras(Arredondamento arredondamento, int esperado)
    {
        var novo = Vale3 with { PrecoAtual = 30m };

        var resultado = Calcular(meta: 1, arredondamento: arredondamento, ativos: [novo]);

        Assert.Equal(esperado, Linha(resultado, "VALE3").Quantidade);
    }

    [Fact]
    public void DivisaoNaoExataNaoPerdeUmaAcao()
    {
        var ativos = new[] { "AAAA3", "BBBB3", "CCCC3" }
            .Select((t, i) => new AtivoRebalanceamento(t, "", 1m, i + 1, false, 0m, 0m))
            .ToArray();

        var resultado = Calcular(valor: 300m, meta: 3, ativos: ativos);

        Assert.All(resultado.Linhas, l => Assert.Equal(100m, l.Quantidade));
    }

    [Fact]
    public void VariacaoEPrecoAtualMenosPrecoMedio()
    {
        var resultado = Calcular();

        var perda = Linha(resultado, "ITUB4");
        Assert.Equal(-5m, perda.VariacaoValor);
        Assert.Equal(-20m, perda.VariacaoPercentual);
        Assert.Equal(-500m, perda.VariacaoTotal);
        Assert.Equal(25m, Linha(resultado, "PETR4").VariacaoPercentual);
        Assert.Null(Linha(resultado, "VALE3").VariacaoValor);
    }

    [Fact]
    public void NaoRecomendadaVendeAPosicaoInteiraEFicaSemPercentuais()
    {
        var linha = Linha(Calcular(), "ITUB4");

        Assert.Equal(100m, linha.Quantidade);
        Assert.Equal(2000m, linha.ValorVenda);
        Assert.Null(linha.PercentualAtual);
        Assert.Null(linha.PercentualApos);
    }

    /// <summary>Depois da operação: o que se tem mais a compra ou menos a venda; vendendo tudo, em branco.</summary>
    [Fact]
    public void AposAOperacaoMostraQuantidadeEValorMenosParaQuemVendeTudo()
    {
        var resultado = Calcular(Excedente.Vender);

        var petr4 = Linha(resultado, "PETR4");
        var vale3 = Linha(resultado, "VALE3");
        var itub4 = Linha(resultado, "ITUB4");

        Assert.Equal(300m, petr4.QtdApos);
        Assert.Equal(3000m, petr4.ValorApos);
        Assert.Equal(vale3.Quantidade, vale3.QtdApos);
        Assert.Equal(vale3.ValorCompra, vale3.ValorApos);
        Assert.Null(itub4.QtdApos);
        Assert.Null(itub4.ValorApos);
    }

    [Fact]
    public void RecomendadaSemCotacaoFicaForaDoCalculo()
    {
        var semPreco = new AtivoRebalanceamento("XXXX3", "", null, 3, false, 0m, 0m);

        var resultado = Calcular(ativos: [Vale3, semPreco]);

        Assert.Equal(["XXXX3"], resultado.RecomendadosSemCotacao);
        Assert.Equal(50m, Linha(resultado, "VALE3").Quantidade);
        Assert.Null(Linha(resultado, "XXXX3").Quantidade);
        Assert.Equal(2, resultado.TotalRecomendados);
    }

    [Fact]
    public void NaoRecomendadaSemCotacaoMandaVenderTudoComAQuantidade()
    {
        var semPreco = Itub4 with { PrecoAtual = null };

        var linha = Linha(Calcular(ativos: [semPreco]), "ITUB4");

        Assert.Equal("VENDER TUDO", linha.Ordem.Texto());
        Assert.Equal(100m, linha.Quantidade);
        Assert.Null(linha.ValorVenda);
    }

    [Fact]
    public void SemRecomendadasSoRestamVendas()
    {
        var resultado = Calcular(Excedente.Vender, ativos: [Itub4]);

        Assert.Equal(0m, resultado.TotalCompras);
        Assert.Equal(2000m, resultado.VendasNaoRecomendadas);
    }
}
