using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Consolidados;

/// <summary>
/// O que fazer com um tipo de ativo para ele chegar ao percentual alvo.
/// </summary>
public enum SituacaoDoTipo
{
    /// <summary>Não há o que calcular: nenhum percentual alvo definido ou carteira sem valor.</summary>
    SemAlvo,

    /// <summary>A diferença para o alvo está dentro da tolerância.</summary>
    Ok,

    /// <summary>Falta valor no tipo.</summary>
    Comprar,

    /// <summary>Sobra valor no tipo.</summary>
    Vender
}

/// <summary>
/// Uma posição a consolidar, já com o preço atual do ticker.
/// </summary>
/// <param name="Ticker">Código do ticker.</param>
/// <param name="TipoAtivoId">Tipo de ativo do ticker.</param>
/// <param name="Qtd">Quantidade na carteira.</param>
/// <param name="PrecoAtual">Última cotação; <c>null</c> ou zero conta como sem preço.</param>
public sealed record PosicaoConsolidavel(string Ticker, int TipoAtivoId, decimal Qtd, decimal? PrecoAtual);

/// <summary>
/// A linha de um tipo de ativo visível.
/// </summary>
/// <param name="Nome">Nome do tipo.</param>
/// <param name="Cor">Cor "#RRGGBB" do tipo.</param>
/// <param name="PercentualAlvo">Percentual alvo, de 0 a 100.</param>
/// <param name="ValorAtual">Quantidade vezes preço atual, somados.</param>
/// <param name="PercentualAtual">Parte do total da carteira, de 0 a 100, sem arredondar.</param>
/// <param name="Situacao">O que fazer.</param>
/// <param name="ValorNecessario">Quanto comprar ou vender, sempre positivo; zero se não for um dos dois.</param>
public sealed record LinhaConsolidada(
    string Nome, string Cor, decimal PercentualAlvo, decimal ValorAtual, decimal PercentualAtual,
    SituacaoDoTipo Situacao, decimal ValorNecessario);

/// <summary>
/// A carteira repartida por tipo de ativo.
/// </summary>
/// <param name="Linhas">Um item por tipo visível, na ordem de criação.</param>
/// <param name="Total">Valor atual dos tipos visíveis.</param>
/// <param name="SomaDosAlvos">Soma dos percentuais alvo.</param>
/// <param name="ValorEmOcultos">Valor atual das posições de tipos ocultos, fora do total.</param>
/// <param name="SemPreco">Códigos das posições de tipos visíveis que ficaram fora por não terem preço.</param>
public sealed record ResultadoConsolidado(
    IReadOnlyList<LinhaConsolidada> Linhas, decimal Total, decimal SomaDosAlvos, decimal ValorEmOcultos,
    IReadOnlyList<string> SemPreco);

/// <summary>
/// Calcula, sem banco nem tela, quanto a carteira tem em cada tipo de ativo e quanto falta ou sobra em cada um.
/// </summary>
public static class CalculoDeConsolidados
{
    /// <summary>
    /// Diferença, em pontos percentuais, até a qual o tipo é considerado no alvo.
    /// </summary>
    public const decimal Tolerancia = 2;

    /// <summary>
    /// Reparte a carteira por tipo. Tipos ocultos e posições sem preço ficam fora do total.
    /// </summary>
    /// <param name="tipos">Todos os tipos de ativo, inclusive os ocultos.</param>
    /// <param name="posicoes">Todas as posições; as de quantidade zero são ignoradas.</param>
    /// <returns>As linhas e os totais; sem linhas se não houver tipo visível.</returns>
    public static ResultadoConsolidado Calcular(
        IReadOnlyList<Tipo_Ativo_Model> tipos, IReadOnlyList<PosicaoConsolidavel> posicoes)
    {
        var visiveis = tipos.Where(t => !t.Oculto).OrderBy(t => t.Id).ToList();
        var idsVisiveis = visiveis.Select(t => t.Id).ToHashSet();
        var comQuantidade = posicoes.Where(p => p.Qtd != 0).ToList();

        var valores = comQuantidade
            .Where(p => p.PrecoAtual > 0)
            .GroupBy(p => p.TipoAtivoId)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.Qtd * p.PrecoAtual!.Value));

        var total = visiveis.Sum(t => valores.GetValueOrDefault(t.Id));
        var somaDosAlvos = visiveis.Sum(t => t.PercentualAlvo);

        var linhas = visiveis.Select(tipo =>
        {
            var valor = valores.GetValueOrDefault(tipo.Id);
            var percentual = total > 0 ? valor / total * 100 : 0;
            var situacao = SituacaoDoTipo.SemAlvo;
            var necessario = 0m;

            if (total > 0 && somaDosAlvos > 0)
            {
                // A tolerância é conferida com o percentual como aparece na tela, com duas casas.
                var diferenca = tipo.PercentualAlvo - Math.Round(percentual, 2, MidpointRounding.AwayFromZero);

                if (Math.Abs(diferenca) <= Tolerancia)
                {
                    situacao = SituacaoDoTipo.Ok;
                }
                else
                {
                    situacao = diferenca > 0 ? SituacaoDoTipo.Comprar : SituacaoDoTipo.Vender;
                    necessario = Math.Abs(tipo.PercentualAlvo / 100 * total - valor);
                }
            }

            return new LinhaConsolidada(
                tipo.Nome, tipo.Cor, tipo.PercentualAlvo, valor, percentual, situacao, necessario);
        }).ToList();

        var semPreco = comQuantidade
            .Where(p => idsVisiveis.Contains(p.TipoAtivoId) && p.PrecoAtual is not > 0)
            .Select(p => p.Ticker)
            .Distinct()
            .Order()
            .ToList();

        var emOcultos = valores.Where(v => !idsVisiveis.Contains(v.Key)).Sum(v => v.Value);

        return new ResultadoConsolidado(linhas, total, somaDosAlvos, emOcultos, semPreco);
    }
}
