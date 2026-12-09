using System.Globalization;

namespace GerenciadorDeInvestimentos.Consolidados;

/// <summary>
/// Os textos mostrados abaixo da tabela de Consolidados.
/// </summary>
public static class ObservacoesDeConsolidados
{
    /// <summary>
    /// Monta a explicação da tabela e os avisos que o resultado pedir.
    /// </summary>
    /// <param name="resultado">A carteira consolidada.</param>
    /// <returns>Uma linha de texto por observação; a primeira, sobre a tolerância, sempre existe.</returns>
    public static IReadOnlyList<string> Montar(ResultadoConsolidado resultado)
    {
        var cultura = CultureInfo.GetCultureInfo("pt-BR");
        var textos = new List<string>
        {
            "R$ Necessário: vermelho = comprar; azul = vender. Uma diferença de até "
            + $"{CalculoDeConsolidados.Tolerancia.ToString("0.##", cultura)} pontos percentuais entre % Atual e "
            + "% Alvo é considerada OK."
        };

        if (resultado.SomaDosAlvos == 0)
            textos.Add("Nenhum percentual alvo definido. Informe-os em Configurações, em Tipos de ativo.");
        else if (resultado.SomaDosAlvos < 100)
            textos.Add($"Os percentuais alvo somam {resultado.SomaDosAlvos.ToString("N2", cultura)}%.");

        if (resultado.ValorEmOcultos > 0)
            textos.Add($"Fora do total: {resultado.ValorEmOcultos.ToString("C2", cultura)} em tipos de ativo ocultos.");

        if (resultado.SemPreco.Count > 0)
            textos.Add($"Fora do total, por não terem preço: {string.Join(", ", resultado.SemPreco)}.");

        return textos;
    }
}
