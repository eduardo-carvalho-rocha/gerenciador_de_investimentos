using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// Representa a posição de cada ativo (ação) que está na carteira atual do investidor, 
/// incluindo informações como quantidade de ações, preço médio de compra, valor total investido e data da última atualização.
/// </summary>
public class PosicaoAtual_Model
{
    public int Id { get; set; } = 0;

    /// <summary>
    /// Id do ticker da posição (chave estrangeira para <see cref="Ticker_Model.Id"/>). Há no máximo uma posição por
    /// ticker; o código, o nome, o preço e o tipo de ativo vêm dele.
    /// </summary>
    public int TickerId { get; set; }

    /// <summary>
    /// O ticker da posição. Só vem preenchido quando a consulta usa <c>Include</c>.
    /// </summary>
    public Ticker_Model? Ticker { get; set; }

    /// <summary>
    /// Código do ticker, para as telas; vazio se <see cref="Ticker"/> não foi carregado.
    /// </summary>
    [NotMapped]
    public string TickerCodigo => Ticker?.Ticker ?? string.Empty;

    /// <summary> 
    /// Preço médio de compra.
    /// </summary>
    public decimal PrecoMedio { get; set; }

    /// <summary> 
    /// Quantidade em estoque
    /// </summary>
    public decimal Qtd { get; set; }

    /// <summary>
    /// Data e hora em que foi feito o cadastro
    /// </summary>
    public DateTime? DtCadastro { get; set; }

    [NotMapped]
    public decimal? TotalInvestido { get { return PrecoMedio * Qtd; } }
}
