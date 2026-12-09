namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// O que foi feito com o Ticker num Item da nota de corretagem. Os valores são gravados no banco e não podem mudar.
/// </summary>
public enum TipoOperacaoItem
{
    /// <summary>O usuário comprou o Ticker.</summary>
    Compra = 1,

    /// <summary>O usuário vendeu o Ticker.</summary>
    Venda = 2
}
