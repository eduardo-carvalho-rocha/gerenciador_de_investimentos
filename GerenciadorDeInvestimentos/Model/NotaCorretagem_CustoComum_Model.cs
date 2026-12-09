namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// Um Custo que pode aparecer numa nota de corretagem (Corretagem, ISS...). Cada nota nova recebe uma linha
/// (<see cref="NotaCorretagem_CustoComum_Detalhe_Model"/>) para cada Custo visível.
/// </summary>
public class NotaCorretagem_CustoComum_Model
{
    /// <summary>
    /// Identificador único do registro no banco de dados.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome do Custo, sem espaços nas pontas e com até 50 caracteres. Não há dois com o mesmo nome.
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Se a corretora cobra (Débito) ou devolve (Crédito) o valor. Não muda depois que uma nota usa o Custo.
    /// </summary>
    public TipoOperacaoCusto TipoOperacao { get; set; } = TipoOperacaoCusto.Debito;

    /// <summary>
    /// Verdadeiro quando o Custo continua cadastrado, mas deixa de ser oferecido às notas novas.
    /// </summary>
    public bool Oculto { get; set; }
}
