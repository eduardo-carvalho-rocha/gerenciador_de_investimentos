namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// A natureza de um Custo da nota de corretagem. Os valores são gravados no banco e não podem mudar.
/// </summary>
public enum TipoOperacaoCusto
{
    /// <summary>A corretora devolve o valor ao usuário.</summary>
    Credito = 1,

    /// <summary>A corretora cobra o valor do usuário.</summary>
    Debito = 2
}
