using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// Um Custo cujo Rateio não fecha com o valor dele.
/// </summary>
/// <param name="Custo">O Custo da nota.</param>
/// <param name="Excedeu">Verdadeiro se os valores fixados à mão passam do total do Custo.</param>
/// <param name="Falta">Quanto do Custo ficou sem Item para receber.</param>
public sealed record ProblemaDeRateio(NotaCorretagem_CustoComum_Detalhe_Model Custo, bool Excedeu, decimal Falta);

/// <summary>
/// Mantém o Rateio dos Custos de uma nota em dia: cria as linhas que faltam e recalcula as partes.
/// Trabalha só nos objetos recebidos; quem chama grava.
/// </summary>
public static class RateioDaNota
{
    /// <summary>
    /// Garante uma linha de Rateio para cada Item e cada Custo da nota e recalcula as partes. Um Custo sem Rateio
    /// tem as partes zeradas e sem cálculo manual.
    /// </summary>
    /// <param name="nota">A nota, com os Itens e os Custos carregados.</param>
    /// <returns>Os Custos cujo Rateio não fecha; vazio se todos fecham.</returns>
    public static List<ProblemaDeRateio> Recalcular(NotaCorretagem_Model nota)
    {
        var problemas = new List<ProblemaDeRateio>();

        foreach (var custo in nota.Custos)
        {
            var linhas = nota.Itens.Select(item => ObterOuCriarLinha(custo, item)).ToList();

            if (!custo.RateioProporcional)
            {
                foreach (var linha in linhas)
                {
                    linha.ValorMonetario = 0;
                    linha.ValorPercentual = 0;
                    linha.CalculoManual = false;
                }

                continue;
            }

            var resultado = RateioDeCustos.Ratear(custo.Valor, nota.Itens
                .Select((item, i) => new ItemDoRateio(item.Total, linhas[i].CalculoManual, linhas[i].ValorMonetario))
                .ToList());

            for (var i = 0; i < linhas.Count; i++)
            {
                linhas[i].ValorMonetario = resultado.Partes[i].Monetario;
                linhas[i].ValorPercentual = resultado.Partes[i].Percentual;
            }

            if (resultado.Excedeu || resultado.Falta > 0)
                problemas.Add(new ProblemaDeRateio(custo, resultado.Excedeu, resultado.Falta));
        }

        return problemas;
    }

    /// <summary>
    /// Procura a linha de Rateio de um Item num Custo e, se não houver, cria e liga às duas pontas.
    /// </summary>
    /// <param name="custo">O Custo da nota.</param>
    /// <param name="item">O Item da nota.</param>
    /// <returns>A linha existente ou a recém-criada.</returns>
    private static NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model ObterOuCriarLinha(
        NotaCorretagem_CustoComum_Detalhe_Model custo, NotaCorretagem_Item_Model item)
    {
        var linha = custo.Rateios.FirstOrDefault(r => ReferenceEquals(r.Item, item) || (item.Id != 0 && r.ItemId == item.Id));
        if (linha is not null)
            return linha;

        linha = new NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model { Item = item, CustoDetalhe = custo };
        custo.Rateios.Add(linha);
        item.Rateios.Add(linha);
        return linha;
    }
}
