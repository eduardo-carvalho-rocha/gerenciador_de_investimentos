using GerenciadorDeInvestimentos.Configuracao;
using static GerenciadorDeInvestimentos.Rebalanceamento.FormatoDeRebalanceamento;

namespace GerenciadorDeInvestimentos.Rebalanceamento;

/// <summary>
/// Os textos que resumem um cálculo, no rodapé da tela e na planilha "Resumo".
/// </summary>
public static class ResumoDeRebalanceamento
{
    /// <summary>Quanto falta (ou sobra) de recomendações em relação à meta; vazio quando bate.</summary>
    public static string Meta(int meta, int totalRecomendados)
    {
        var diferenca = meta - totalRecomendados;
        return diferenca switch
        {
            1 => "falta 1 recomendação",
            > 1 => $"faltam {diferenca} recomendações",
            < 0 => $"há {-diferenca} a mais",
            _ => string.Empty
        };
    }

    /// <param name="resultado">Cálculo exibido.</param>
    /// <param name="valorInvalido">O texto digitado em "Novo aporte R$" não pôde ser lido.</param>
    public static string Avisos(ResultadoRebalanceamento resultado, bool valorInvalido)
    {
        var avisos = new List<string>();
        if (valorInvalido)
            avisos.Add("Novo aporte inválido: considerado R$ 0,00.");
        if (resultado.RecomendadosSemCotacao.Count > 0)
            avisos.Add($"Sem cotação, fora do cálculo: {string.Join(", ", resultado.RecomendadosSemCotacao)}.");
        return string.Join("  ", avisos);
    }

    /// <summary>
    /// Uso: o parágrafo de um tipo de ativo, no rodapé e na planilha "Resumo".
    /// Parâmetros: resultado, excedente, aporte e nomeDoTipo. Retorno: o parágrafo.
    /// </summary>
    /// <param name="resultado">Cálculo de um só tipo de ativo.</param>
    /// <param name="excedente">Opção em uso.</param>
    /// <param name="aporte">Novo aporte já interpretado.</param>
    /// <param name="nomeDoTipo">Nome do tipo de ativo.</param>
    /// <returns>O texto com as vendas, o dinheiro disponível, o valor final da carteira e quanto falta para ele.</returns>
    public static string Rodape(ResultadoRebalanceamento resultado, Excedente excedente, decimal aporte, string nomeDoTipo)
    {
        var percentual = PercentualCurto(resultado.PercentualDeEquilibrio);
        var sobreExcedente = excedente == Excedente.Vender
            ? $"vai vender {Moeda(resultado.VendasDeExcesso)} em excedentes"
            : "vai manter o excedente";

        // A parte de quem falta para a meta também precisa de dinheiro, mesmo sem compra na tabela.
        var saldo = resultado.DinheiroParaCompras - resultado.TotalCompras - resultado.ValorReservado;
        var conclusao = saldo >= 0
            ? $"e o disponível é suficiente (sobram {Moeda(saldo)})"
            : $"e para chegar a esse valor faltam {Moeda(-saldo)} além do disponível";

        return
            $"{ExplicacaoDasOpcoes.TickersAcima(resultado.TickersComExcedente, percentual)}, " +
            $"você vai vender {Moeda(resultado.VendasNaoRecomendadas)} para zerar a posição em Tickers não recomendados, " +
            $"{sobreExcedente} e após as vendas terá disponível um valor de {Moeda(resultado.DinheiroParaCompras)} " +
            $"({Moeda(aporte)} aporte + {Moeda(resultado.DinheiroParaCompras - aporte)} vendas). " +
            $"Depois de reequilibrada em aproximadamente {percentual} por Ticker do tipo {nomeDoTipo}, sua carteira " +
            $"terá um valor total de {Moeda(resultado.ValorTotalApos)} ({Composicao(resultado)}), {conclusao}.";
    }

    /// <summary>
    /// Uso: mostra, no rodapé, as parcelas que somam o valor final da carteira.
    /// Parâmetros: resultado. Retorno: as parcelas em texto.
    /// </summary>
    /// <param name="resultado">Cálculo de um só tipo de ativo.</param>
    /// <returns>O valor atual e as compras, mais as demais parcelas que não forem zero.</returns>
    private static string Composicao(ResultadoRebalanceamento resultado)
    {
        var texto = $"{Moeda(resultado.ValorAtualRecomendados)} que você já tem em recomendados + " +
            $"{Moeda(resultado.TotalCompras)} em compras";

        if (resultado.VendasDeExcesso > 0)
            texto += $" - {Moeda(resultado.VendasDeExcesso)} em excedentes vendidos";

        var faltantes = resultado.TickersFaltantes;
        if (faltantes > 0)
        {
            var quem = faltantes == 1 ? "o Ticker que falta" : $"os {faltantes} Tickers que faltam";
            texto += $" + {Moeda(resultado.ValorReservado)} para {quem}";
        }

        // O que sobra do total é a parte das recomendadas sem cotação, que não dá para comprar nem avaliar.
        var semCotacao = resultado.ValorTotalApos - resultado.ValorAtualRecomendados - resultado.TotalCompras
            + resultado.VendasDeExcesso - resultado.ValorReservado;
        if (resultado.RecomendadosSemCotacao.Count > 0 && semCotacao > 0)
            texto += $" + {Moeda(semCotacao)} da parte dos Tickers sem cotação";

        return texto;
    }

    /// <summary>
    /// Uso: explica, ao clicar num ticker, como se chegou à quantidade a comprar ou vender.
    /// Parâmetros: resultado, linha e nomeDoTipo. Retorno: o texto.
    /// </summary>
    /// <param name="resultado">Cálculo do tipo de ativo da linha (não o de vários tipos juntos).</param>
    /// <param name="linha">Linha clicada, desse mesmo cálculo.</param>
    /// <param name="nomeDoTipo">Nome do tipo de ativo.</param>
    /// <returns>O peso de equilíbrio seguido da operação do ticker e do quanto ele passa a representar.</returns>
    public static string Detalhe(ResultadoRebalanceamento resultado, LinhaRebalanceamento linha, string nomeDoTipo)
    {
        var ativo = linha.Ativo;

        // Com mais recomendados que a meta, quem define o peso é o número deles.
        var origem = resultado.PassouDaMeta
            ? $"Como há mais recomendados que a meta e a carteira terá {resultado.Divisor}"
            : $"Como você deseja ter {resultado.Divisor}";
        var texto = $"{origem} {(resultado.Divisor == 1 ? "Ticker" : "Tickers")}, cada um deve representar " +
            $"{Percentual(resultado.PercentualDeEquilibrio)} da carteira de {nomeDoTipo} em valor total " +
            "(quantidade * preço atual). ";

        var vende = linha.Ordem != Ordem.COMPRAR;
        var quantidade = linha.Quantidade ?? 0;
        var quem = $"Para '{ativo.Ticker}'" + (ativo.RecomendadoTickerId is null ? ", que não é recomendado," : string.Empty);

        if (ativo.PrecoAtual is not > 0)
        {
            return texto + (vende
                ? $"{quem} é necessário vender {Unidades(quantidade)}; sem cotação, não há como calcular o valor."
                : $"{quem} não há cotação: ele fica fora do cálculo.");
        }

        var preco = ativo.PrecoAtual.Value;
        var valorDepois = (ativo.Qtd + (vende ? -quantidade : quantidade)) * preco;
        var operacao = quantidade == 0
            ? $"não é necessário comprar nem vender no valor atual de {Moeda(preco)}"
            : $"é necessário {(vende ? "vender" : "comprar")} {Unidades(quantidade)} no valor atual de {Moeda(preco)}";

        return texto + $"{quem} {operacao}, de forma que o valor total de {Moeda(valorDepois)} vai representar " +
            $"{Percentual(linha.PercentualApos ?? 0)} do valor total de {Moeda(resultado.ValorTotalApos)}.";
    }

    /// <summary>
    /// Uso: quantidade dentro de uma frase. Parâmetros: quantidade. Retorno: o número com a palavra.
    /// </summary>
    /// <param name="quantidade">Quantidade de cotas ou ações.</param>
    /// <returns>Por exemplo, "1 unidade" ou "1.200 unidades".</returns>
    private static string Unidades(decimal quantidade) =>
        $"{Quantidade(quantidade)} {(quantidade == 1 ? "unidade" : "unidades")}";

    /// <summary>
    /// Uso: monta as linhas da planilha "Resumo", com as opções e o parágrafo de cada tipo.
    /// Parâmetros: tipos. Retorno: os pares rótulo/valor.
    /// </summary>
    /// <param name="tipos">Para cada tipo: o nome, as opções em uso, o novo aporte já interpretado e o cálculo.</param>
    /// <returns>Os pares rótulo/valor da planilha.</returns>
    public static (string, object)[] Planilha(
        IReadOnlyList<(string Nome, ConfiguracaoRebalanceamento Configuracao, decimal Valor, ResultadoRebalanceamento Resultado)> tipos)
    {
        var linhas = new List<(string, object)> { ("Data e hora", DateTime.Now) };

        foreach (var (nome, configuracao, valor, resultado) in tipos)
        {
            linhas.Add(($"Meta de {nome}", configuracao.Meta));
            linhas.Add(($"Novo aporte de {nome} R$", valor));
            linhas.Add(($"Arredondamento de {nome}",
                configuracao.Arredondamento == Arredondamento.ParaCima ? "Arredondar para cima" : "Arredondar para baixo"));
            linhas.Add(($"Excedente de {nome}",
                configuracao.Excedente == Excedente.Vender ? "Vender excedente" : "Manter excedente"));
            linhas.Add(($"Resumo de {nome}", Rodape(resultado, configuracao.Excedente, valor, nome)));
        }

        return linhas.ToArray();
    }
}
