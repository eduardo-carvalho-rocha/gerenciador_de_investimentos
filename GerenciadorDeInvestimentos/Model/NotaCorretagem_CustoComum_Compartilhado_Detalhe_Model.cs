using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// A parte de um Custo da nota que cabe a um Item (o Rateio). Existe uma linha para cada Item e cada Custo da
/// nota; quando o Custo não tem Rateio, as linhas ficam zeradas.
/// </summary>
public class NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model
{
    /// <summary>
    /// Identificador único do registro no banco de dados.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Id do Item. Fica na coluna "NotaCorretagem_Item_Fk".
    /// </summary>
    public int ItemId { get; set; }

    /// <summary>
    /// O Item que recebe a parte.
    /// </summary>
    public NotaCorretagem_Item_Model? Item { get; set; }

    /// <summary>
    /// Id do valor do Custo na nota. Fica na coluna "NotaCorretagem_CustoComum_Detalhe_Fk".
    /// </summary>
    public int CustoDetalheId { get; set; }

    /// <summary>
    /// O valor do Custo na nota que está sendo dividido.
    /// </summary>
    public NotaCorretagem_CustoComum_Detalhe_Model? CustoDetalhe { get; set; }

    /// <summary>
    /// Código do Ticker do Item, para as telas.
    /// </summary>
    [NotMapped]
    public string TickerCodigo => Item?.TickerCodigo ?? string.Empty;

    /// <summary>
    /// Nome do tipo de ativo do Ticker do Item, para as telas.
    /// </summary>
    [NotMapped]
    public string TipoAtivoNome => Item?.TipoAtivoNome ?? string.Empty;

    /// <summary>
    /// Valor de referência do Rateio: o volume do Item (valor unitário vezes quantidade), que é o peso dele na
    /// divisão do Custo.
    /// </summary>
    [NotMapped]
    public decimal ValorReferencia => Item?.Total ?? 0;

    /// <summary>
    /// Texto da operação do Item ("Compra" ou "Venda"), para a tela.
    /// </summary>
    [NotMapped]
    public string OperacaoTexto => Item?.TipoOperacao == TipoOperacaoItem.Venda ? "Venda" : "Compra";

    /// <summary>
    /// Quanto do valor do Custo cabe ao Item, em porcentagem (0 a 100).
    /// </summary>
    public decimal ValorPercentual { get; set; }

    /// <summary>
    /// Quanto do valor do Custo cabe ao Item, em reais.
    /// </summary>
    public decimal ValorMonetario { get; set; }

    /// <summary>
    /// Falso quando o programa calculou a parte; verdadeiro quando o usuário fixou o valor em reais.
    /// </summary>
    public bool CalculoManual { get; set; }
}
