namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// Uma nota de corretagem: as compras e vendas de um dia numa Corretora, com os Custos cobrados.
/// </summary>
public class NotaCorretagem_Model
{
    /// <summary>
    /// Identificador único do registro no banco de dados.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Data e hora em que a nota foi criada.
    /// </summary>
    public DateTime DataCriacao { get; set; }

    /// <summary>
    /// Data e hora em que a nota foi criada ou alterada pela última vez.
    /// </summary>
    public DateTime DataModificacao { get; set; }

    /// <summary>
    /// Data da operação, sem horário.
    /// </summary>
    public DateTime Data { get; set; }

    /// <summary>
    /// Id da Corretora que emitiu a nota. Fica na coluna "Corretora_Fk".
    /// </summary>
    public int CorretoraId { get; set; }

    /// <summary>
    /// A Corretora que emitiu a nota.
    /// </summary>
    public Corretora_Model? Corretora { get; set; }

    /// <summary>
    /// Número impresso na nota, se o usuário o informou. Pode se repetir: o programa só avisa.
    /// </summary>
    public string? NumeroCorretagem { get; set; }

    /// <summary>
    /// As compras e vendas da nota.
    /// </summary>
    public List<NotaCorretagem_Item_Model> Itens { get; set; } = new();

    /// <summary>
    /// Os Custos da nota, com o valor de cada um.
    /// </summary>
    public List<NotaCorretagem_CustoComum_Detalhe_Model> Custos { get; set; } = new();
}
