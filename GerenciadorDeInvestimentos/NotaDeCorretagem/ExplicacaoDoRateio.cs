using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// Escreve, passo a passo e com os valores, como o Rateio chegou à parte de um Item num Custo. É só texto: refaz as
/// contas de <see cref="RateioDeCustos"/> a partir do que está na nota, sem alterar nada.
/// </summary>
public static class ExplicacaoDoRateio
{
    /// <summary>
    /// Explica a parte de um Item num Custo.
    /// </summary>
    /// <param name="nota">A nota, com os Itens e os Rateios já calculados.</param>
    /// <param name="custo">O Custo da nota.</param>
    /// <param name="linha">A linha de Rateio escolhida (o Item dentro do Custo).</param>
    /// <returns>O texto, uma linha por passo; para um valor fixado à mão, só o aviso de que foi informado.</returns>
    public static string Explicar(
        NotaCorretagem_Model nota,
        NotaCorretagem_CustoComum_Detalhe_Model custo,
        NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model linha)
    {
        if (linha.CalculoManual)
            return $"Informado manualmente pelo usuário: Valor {linha.ValorMonetario:C2} e {linha.ValorPercentual:N2}%";

        var item = linha.Item;
        var linhas = nota.Itens
            .Select(i => (Item: i, Linha: custo.Rateios.FirstOrDefault(r => ReferenceEquals(r.Item, i))))
            .Where(p => p.Linha is not null)
            .ToList();

        var manuais = linhas.Where(p => p.Linha!.CalculoManual).ToList();
        var automaticos = linhas.Where(p => !p.Linha!.CalculoManual).ToList();
        var somaManuais = manuais.Sum(p => p.Linha!.ValorMonetario);
        var total = Math.Round(custo.Valor, 2);
        var restante = somaManuais > total ? 0m : total - somaManuais;
        var volumeAutomaticos = automaticos.Sum(p => Math.Max(0, p.Item.Total));
        var volume = item?.Total ?? 0;
        var operacao = item?.TipoOperacao == TipoOperacaoItem.Venda ? "venda" : "compra";

        var passos = new List<string>
        {
            $"Custo {custo.CustoNome}: {total:C2} a dividir entre {linhas.Count} {(linhas.Count == 1 ? "item" : "itens")} da nota, proporcionalmente ao volume de cada um (valor unitário × quantidade).",
            manuais.Count == 0
                ? $"1) Nenhum valor foi informado manualmente: restante a ratear = {restante:C2}."
                : $"1) Informados manualmente: {somaManuais:C2} em {manuais.Count} {(manuais.Count == 1 ? "item" : "itens")}; restante a ratear = {total:C2} − {somaManuais:C2} = {restante:C2}.",
            $"2) Volume de {linha.TickerCodigo} ({operacao}): {item?.ValorUnitario:C2} × {item?.Quantidade:N0} = {volume:C2}.",
            $"3) Volume dos {automaticos.Count} {(automaticos.Count == 1 ? "item" : "itens")} sem valor manual: {volumeAutomaticos:C2}."
        };

        decimal bruto;
        if (volumeAutomaticos > 0)
        {
            bruto = restante * volume / volumeAutomaticos;
            passos.Add($"4) Parte = {restante:C2} × {volume:C2} ÷ {volumeAutomaticos:C2} = {bruto:C2} ({volume / volumeAutomaticos:P2} do restante).");
        }
        else
        {
            bruto = automaticos.Count > 0 ? restante / automaticos.Count : 0;
            passos.Add($"4) Todos os volumes são zero: o restante é dividido em partes iguais: {restante:C2} ÷ {automaticos.Count} = {bruto:C2}.");
        }

        var ajuste = linha.ValorMonetario - Math.Round(bruto, 2);
        if (ajuste != 0)
            passos.Add($"5) Ajuste de centavos: {ajuste:+0.00;-0.00} R$, porque a diferença de arredondamento fica com o item de maior volume e a soma precisa fechar com o custo.");

        passos.Add($"Resultado: {linha.ValorMonetario:C2}, que é {linha.ValorMonetario:C2} ÷ {total:C2} = {linha.ValorPercentual:N2}% do custo.");
        return string.Join(Environment.NewLine, passos);
    }
}
