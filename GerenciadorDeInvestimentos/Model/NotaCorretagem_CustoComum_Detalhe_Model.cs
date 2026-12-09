using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// O valor de um Custo numa nota de corretagem. É sempre positivo: quem diz se é cobrado ou devolvido é a
/// natureza do Custo.
/// </summary>
public class NotaCorretagem_CustoComum_Detalhe_Model
{
    /// <summary>
    /// Identificador único do registro no banco de dados.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Data e hora em que a linha foi criada.
    /// </summary>
    public DateTime DataCriacao { get; set; }

    /// <summary>
    /// Id da nota. Fica na coluna "NotaCorretagem_Fk".
    /// </summary>
    public int NotaCorretagemId { get; set; }

    /// <summary>
    /// A nota a que o valor pertence.
    /// </summary>
    public NotaCorretagem_Model? NotaCorretagem { get; set; }

    /// <summary>
    /// Id do Custo. Fica na coluna "NotaCorretagem_CustoComum_Fk".
    /// </summary>
    public int CustoComumId { get; set; }

    /// <summary>
    /// O Custo.
    /// </summary>
    public NotaCorretagem_CustoComum_Model? CustoComum { get; set; }

    /// <summary>
    /// Valor em reais cobrado ou devolvido.
    /// </summary>
    public decimal Valor { get; set; }

    /// <summary>
    /// Verdadeiro quando o valor é dividido entre os Itens da nota (Rateio); falso quando não é.
    /// </summary>
    public bool RateioProporcional { get; set; } = true;

    /// <summary>
    /// Nome do Custo, para as telas.
    /// </summary>
    [NotMapped]
    public string CustoNome => CustoComum?.Nome ?? string.Empty;

    /// <summary>
    /// "Débito" ou "Crédito", para as telas.
    /// </summary>
    [NotMapped]
    public string NaturezaTexto => CustoComum?.TipoOperacao == TipoOperacaoCusto.Credito ? "Crédito" : "Débito";

    /// <summary>
    /// A parte do valor que cabe a cada Item, quando há Rateio.
    /// </summary>
    public List<NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model> Rateios { get; set; } = new();
}
