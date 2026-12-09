using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// A compra ou a venda de um Ticker numa nota de corretagem.
/// </summary>
public class NotaCorretagem_Item_Model
{
    /// <summary>
    /// Identificador único do registro no banco de dados.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Id da nota. Fica na coluna "NotaCorretagem_Fk".
    /// </summary>
    public int NotaCorretagemId { get; set; }

    /// <summary>
    /// A nota a que o item pertence.
    /// </summary>
    public NotaCorretagem_Model? NotaCorretagem { get; set; }

    /// <summary>
    /// Id do Ticker comprado ou vendido. Fica na coluna "Ticker_Fk".
    /// </summary>
    public int TickerId { get; set; }

    /// <summary>
    /// O Ticker comprado ou vendido.
    /// </summary>
    public Ticker_Model? Ticker { get; set; }

    /// <summary>
    /// Se foi compra ou venda.
    /// </summary>
    public TipoOperacaoItem TipoOperacao { get; set; } = TipoOperacaoItem.Compra;

    /// <summary>
    /// Valor de cada unidade comprada ou vendida, em reais.
    /// </summary>
    public decimal ValorUnitario { get; set; }

    /// <summary>
    /// Quantidade comprada ou vendida.
    /// </summary>
    public decimal Quantidade { get; set; }

    /// <summary>
    /// Verdadeiro se o efeito deste Item já foi lançado em "Minha posição". Quando verdadeiro, os quatro campos
    /// "aplicado" abaixo guardam o que foi lançado, para poder desfazer exatamente.
    /// </summary>
    public bool Aplicado { get; set; }

    /// <summary>
    /// Id do Ticker que recebeu o efeito; só vale se <see cref="Aplicado"/>.
    /// </summary>
    public int? TickerAplicadoId { get; set; }

    /// <summary>
    /// Se o efeito lançado foi de compra ou de venda; só vale se <see cref="Aplicado"/>.
    /// </summary>
    public TipoOperacaoItem? OperacaoAplicada { get; set; }

    /// <summary>
    /// Quantidade lançada na posição; só vale se <see cref="Aplicado"/>.
    /// </summary>
    public decimal QtdAplicada { get; set; }

    /// <summary>
    /// Valor de custo movimentado na posição: numa compra, o total pago com a parte dos Custos; numa venda, o custo
    /// (preço médio vezes quantidade) que saiu da posição. Só vale se <see cref="Aplicado"/>.
    /// </summary>
    public decimal CustoAplicado { get; set; }

    /// <summary>
    /// Valor financeiro do item (valor unitário vezes quantidade), sem os Custos.
    /// </summary>
    [NotMapped]
    public decimal Total => ValorUnitario * Quantidade;

    /// <summary>
    /// Código do Ticker, para as telas.
    /// </summary>
    [NotMapped]
    public string TickerCodigo => Ticker?.Ticker ?? string.Empty;

    /// <summary>
    /// Nome da empresa ou do fundo do Ticker, para a tela. Vazio se o Ticker não foi carregado.
    /// </summary>
    [NotMapped]
    public string TickerEmpresa => Ticker?.Empresa ?? string.Empty;

    /// <summary>
    /// Nome do tipo de ativo do Ticker (Ação, FII ou um criado pelo usuário), para a tela. Vazio se o tipo não foi
    /// carregado.
    /// </summary>
    [NotMapped]
    public string TipoAtivoNome => Ticker?.TipoAtivoNome ?? string.Empty;

    /// <summary>
    /// A parte de cada Custo que cabe ao item.
    /// </summary>
    public List<NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model> Rateios { get; set; } = new();
}
