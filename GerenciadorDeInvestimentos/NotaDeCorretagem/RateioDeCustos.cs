namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// O que o Rateio precisa saber de cada Item da nota.
/// </summary>
/// <param name="Volume">Valor financeiro do Item (valor unitário vezes quantidade); é o peso no Rateio.</param>
/// <param name="Manual">Verdadeiro se o usuário fixou o valor em reais deste Item.</param>
/// <param name="ValorManual">O valor fixado, em reais; só conta se <paramref name="Manual"/> for verdadeiro.</param>
public sealed record ItemDoRateio(decimal Volume, bool Manual, decimal ValorManual);

/// <summary>
/// A parte de um Custo que coube a um Item.
/// </summary>
/// <param name="Monetario">Valor em reais, com 2 casas.</param>
/// <param name="Percentual">Quanto isso é do valor total do Custo, de 0 a 100.</param>
public sealed record ParteDoRateio(decimal Monetario, decimal Percentual);

/// <summary>
/// O resultado de dividir um Custo entre os Itens.
/// </summary>
/// <param name="Partes">A parte de cada Item, na mesma ordem em que foram informados.</param>
/// <param name="Excedeu">Verdadeiro se a soma dos valores fixados à mão passa do valor do Custo.</param>
/// <param name="Falta">Quanto do Custo ficou sem Item para receber (só acontece quando todos são manuais).</param>
public sealed record ResultadoDoRateio(IReadOnlyList<ParteDoRateio> Partes, bool Excedeu, decimal Falta);

/// <summary>
/// A regra do Rateio de um Custo entre os Itens de uma nota. Não lê nem grava nada.
/// </summary>
public static class RateioDeCustos
{
    /// <summary>
    /// Divide o valor de um Custo entre os Itens. Os Itens fixados à mão ficam com o valor digitado; o que sobra é
    /// dividido entre os demais, proporcional ao volume de cada um. Os valores têm 2 casas, e a diferença de
    /// arredondamento vai para o Item de maior volume, para que a soma feche com o total.
    /// </summary>
    /// <param name="total">Valor do Custo na nota, em reais.</param>
    /// <param name="itens">Os Itens da nota (compras e vendas juntas).</param>
    /// <returns>A parte de cada Item, mais se os valores fixados passaram do total e quanto ficou sem destino.</returns>
    public static ResultadoDoRateio Ratear(decimal total, IReadOnlyList<ItemDoRateio> itens)
    {
        total = Math.Round(Math.Max(0, total), 2);
        var valores = new decimal[itens.Count];

        var somaManual = 0m;
        for (var i = 0; i < itens.Count; i++)
        {
            if (!itens[i].Manual)
                continue;

            valores[i] = Math.Round(Math.Max(0, itens[i].ValorManual), 2);
            somaManual += valores[i];
        }

        var excedeu = somaManual > total;
        var restante = excedeu ? 0m : total - somaManual;
        var automaticos = Enumerable.Range(0, itens.Count).Where(i => !itens[i].Manual).ToList();

        if (automaticos.Count > 0)
        {
            var volumeTotal = automaticos.Sum(i => Math.Max(0, itens[i].Volume));

            foreach (var i in automaticos)
            {
                valores[i] = volumeTotal > 0
                    ? Math.Round(restante * Math.Max(0, itens[i].Volume) / volumeTotal, 2)
                    : Math.Round(restante / automaticos.Count, 2);
            }

            // A diferença de centavos fica com o Item de maior volume (o primeiro, num empate).
            var diferenca = restante - automaticos.Sum(i => valores[i]);
            if (diferenca != 0)
            {
                var maior = automaticos.OrderByDescending(i => itens[i].Volume).First();
                valores[maior] += diferenca;
            }
        }

        var falta = excedeu ? 0m : Math.Max(0, total - valores.Sum());
        var partes = valores
            .Select(v => new ParteDoRateio(v, total > 0 ? Math.Round(v / total * 100, 4) : 0))
            .ToList();

        return new ResultadoDoRateio(partes, excedeu, falta);
    }
}
