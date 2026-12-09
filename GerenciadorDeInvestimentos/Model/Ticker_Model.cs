using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// Representa um ticker (ação ou fundo imobiliário) importado de uma fonte ou cadastrado à mão,
/// com o preço atual, a liquidez diária e os indicadores fundamentalistas.
/// Todos os indicadores são opcionais (<c>null</c> = a informação não é conhecida para o ativo);
/// a interface exibe <c>null</c> como zero.
/// </summary>
public class Ticker_Model
{
    /// <summary>
    /// Identificador único do registro no banco de dados.
    /// </summary>
    public int Id { get; set; }

    private string? _ticker;

    /// <summary>
    /// Código de negociação do ativo na bolsa de valores (ex.: PETR4, KNCR11).
    /// É a chave natural usada para atualizar (upsert) o registro a cada importação.
    /// </summary>
    public string Ticker
    {
        get => _ticker ?? string.Empty;
        set => _ticker = value;
    }

    private string? _empresa;

    /// <summary>
    /// Nome da empresa (ação) ou do fundo (FII), conforme exibido no site.
    /// </summary>
    public string Empresa
    {
        get => _empresa ?? string.Empty;
        set => _empresa = value;
    }

    /// <summary>
    /// Id do tipo do ativo (chave estrangeira para <see cref="Tipo_Ativo_Model.Id"/>). Fica na coluna "TipoAtivo",
    /// que já guardava 0 para ações e 1 para FIIs.
    /// </summary>
    public int TipoAtivoId { get; set; } = Tipo_Ativo_Model.IdAcao;

    /// <summary>
    /// O tipo do ativo. Só vem preenchido quando a consulta usa <c>Include</c>.
    /// </summary>
    public Tipo_Ativo_Model? TipoAtivo { get; set; }

    /// <summary>
    /// Nome do tipo, para o grid; vazio quando <see cref="TipoAtivo"/> não foi carregado.
    /// </summary>
    [NotMapped]
    public string TipoAtivoNome => TipoAtivo?.Nome ?? string.Empty;

    private string? _tipoSetor;

    /// <summary>
    /// Classificação do ativo no site: para FIIs é o "Tipo de fundo" (ex.: Fundo de Papel, Fundo de Tijolo);
    /// para ações é o "Setor" (ex.: Financeiro, Materiais Básicos).
    /// Fica vazio quando o site não informa o dado.
    /// </summary>
    public string Tipo_Setor
    {
        get => _tipoSetor ?? string.Empty;
        set => _tipoSetor = value;
    }

    private string? _fonte;

    /// <summary>
    /// Quem fez a última gravação: o código da fonte de importação (ex.: <see cref="FonteTicker.Investidor10"/>) ou
    /// <see cref="FonteTicker.Manual"/> (digitado pelo usuário). Linhas anteriores a este campo foram todas
    /// importadas do Investidor10.
    /// </summary>
    public string Fonte
    {
        get => _fonte ?? FonteTicker.Investidor10;
        set => _fonte = value;
    }

    /// <summary>
    /// Vacância do FII, em percentual: parte dos imóveis que está sem inquilino (ex.: 2,7 = 2,7%).
    /// Só existe para FIIs importados do site; <c>null</c> quando o site não informa (e em ações).
    /// Fundos de papel (recebíveis) aparecem com 0%.
    /// </summary>
    public decimal? FII_Vacancia { get; set; }

    /// <summary>
    /// Data e hora da última atualização: importação que trouxe o preço ou cadastro manual.
    /// <c>null</c> quando o ticker nunca recebeu um preço.
    /// </summary>
    public DateTime? AtualizadoEm { get; set; }

    /// <summary>
    /// Preço atual: última cotação do ativo (R$).
    /// </summary>
    public decimal? PrecoAtual { get; set; }

    /// <summary>
    /// Liquidez diária: volume financeiro médio negociado por dia (R$).
    /// Quanto maior, mais fácil comprar ou vender o ativo sem afetar o preço.
    /// </summary>
    public decimal? Liquidez_Diaria { get; set; }

    // ------------------------------------------------------------------
    // VALUATION
    // ------------------------------------------------------------------

    /// <summary>
    /// <b>P/VP</b><br/>
    /// Compara o preço da ação com o valor patrimonial da empresa. Um P/VP de 1 significa que a ação está sendo negociada próxima ao valor contábil da empresa.
    /// </summary>
    public decimal? VALUATION_P_VP { get; set; }

    /// <summary>
    /// <b>P/L</b><br/>
    /// Mostra quantos anos de lucro a empresa precisaria gerar para "pagar" o valor atual da ação. Em geral, quanto menor o P/L, mais barata a ação pode parecer em relação ao lucro da empresa.
    /// </summary>
    public decimal? VALUATION_P_L { get; set; }

    /// <summary>
    /// <b>P/Receita (PSR)</b><br/>
    /// Compara o valor da empresa na bolsa com sua receita anual. Em geral, quanto menor o indicador, menor é o preço pago por cada real de faturamento.
    /// </summary>
    public decimal? VALUATION_P_Receita { get; set; }

    /// <summary>
    /// <b>EV/EBITDA</b><br/>
    /// Compara o valor total da empresa com sua geração operacional de caixa. Em geral, valores menores podem indicar uma empresa mais barata em relação à sua operação.
    /// </summary>
    public decimal? VALUATION_EV_EBITDA { get; set; }

    /// <summary>
    /// <b>EV/EBIT</b><br/>
    /// Compara o valor total da empresa com seu lucro operacional. É utilizado para avaliar quanto o mercado está pagando pela operação da empresa.
    /// </summary>
    public decimal? VALUATION_EV_EBIT { get; set; }

    /// <summary>
    /// <b>P/EBITDA</b><br/>
    /// Compara o preço da ação com a geração operacional de caixa da empresa. Pode ajudar a identificar empresas negociadas a preços mais atrativos.
    /// </summary>
    public decimal? VALUATION_P_EBITDA { get; set; }

    /// <summary>
    /// <b>P/EBIT</b><br/>
    /// Compara o preço da ação com o lucro operacional da empresa. Quanto menor o indicador, menor tende a ser o preço pago pelo lucro operacional.
    /// </summary>
    public decimal? VALUATION_P_EBIT { get; set; }

    /// <summary>
    /// <b>P/Ativo</b><br/>
    /// Mostra quanto o mercado paga pelos ativos da empresa. Quanto menor o indicador, menor tende a ser o preço pago por cada real em ativos.
    /// </summary>
    public decimal? VALUATION_P_Ativo { get; set; }

    /// <summary>
    /// <b>P/Ativo Circ. Líq.</b><br/>
    /// Compara o valor da empresa com seus recursos de curto prazo, descontadas as obrigações de curto prazo. É um indicador usado para avaliar o valor da empresa em relação à sua liquidez.
    /// </summary>
    public decimal? VALUATION_P_Ativo_Circ_Liq { get; set; }

    /// <summary>
    /// <b>P/Cap. Giro</b><br/>
    /// Compara o valor da empresa com os recursos utilizados para financiar suas operações do dia a dia. Pode indicar o nível de valorização da empresa em relação ao seu capital de giro.
    /// </summary>
    public decimal? VALUATION_P_Cap_Giro { get; set; }

    /// <summary>
    /// <b>LPA</b><br/>
    /// Lucro por ação. Mostra quanto lucro a empresa gerou para cada ação durante o período analisado.
    /// </summary>
    public decimal? VALUATION_LPA { get; set; }

    /// <summary>
    /// <b>VPA</b><br/>
    /// Valor patrimonial por ação. Mostra quanto do patrimônio líquido da empresa corresponde a cada ação emitida.
    /// </summary>
    public decimal? VALUATION_VPA { get; set; }

    // ------------------------------------------------------------------
    // EFICIÊNCIA
    // ------------------------------------------------------------------

    /// <summary>
    /// <b>Margem Bruta</b><br/>
    /// Mostra quanto sobra das vendas após descontar apenas os custos dos produtos ou serviços vendidos. Ajuda a avaliar a capacidade da empresa de gerar lucro em sua atividade principal.
    /// </summary>
    public decimal? EFICIENCIA_Margem_Bruta { get; set; }

    /// <summary>
    /// <b>Margem EBITDA</b><br/>
    /// Mostra a geração de caixa da operação antes de juros, impostos, depreciação e amortização. É uma das métricas mais utilizadas para avaliar a eficiência operacional.
    /// </summary>
    public decimal? EFICIENCIA_Margem_EBITDA { get; set; }

    /// <summary>
    /// <b>Margem EBIT</b><br/>
    /// Mostra a rentabilidade da operação da empresa antes de despesas financeiras e impostos. Quanto maior a margem, maior tende a ser a eficiência operacional.
    /// </summary>
    public decimal? EFICIENCIA_Margem_EBIT { get; set; }

    /// <summary>
    /// <b>Margem Líquida</b><br/>
    /// Mostra quanto sobra de lucro para a empresa após pagar todas as despesas. Quanto maior a margem, mais eficiente tende a ser a operação.
    /// </summary>
    public decimal? EFICIENCIA_Margem_Liquida { get; set; }

    /// <summary>
    /// <b>Giro de Ativos</b><br/>
    /// Mostra a capacidade da empresa de gerar receitas utilizando seus ativos. Quanto maior o indicador, maior tende a ser a eficiência na utilização dos recursos.
    /// </summary>
    public decimal? EFICIENCIA_Giro_de_Ativos { get; set; }

    // ------------------------------------------------------------------
    // RENTABILIDADE
    // ------------------------------------------------------------------

    /// <summary>
    /// <b>ROE</b><br/>
    /// Mostra o retorno gerado sobre o patrimônio dos acionistas. Quanto maior o ROE, maior tende a ser a capacidade da empresa de gerar lucro com o capital investido.
    /// </summary>
    public decimal? RENTABILIDADE_ROE { get; set; }

    /// <summary>
    /// <b>ROA</b><br/>
    /// Mostra o retorno gerado pelos ativos da empresa. Indica a eficiência da companhia em transformar seus recursos em lucro.
    /// </summary>
    public decimal? RENTABILIDADE_ROA { get; set; }

    /// <summary>
    /// <b>ROIC</b><br/>
    /// Mostra o retorno obtido sobre o capital investido na empresa. Ajuda a avaliar a eficiência da empresa na alocação de recursos.
    /// </summary>
    public decimal? RENTABILIDADE_ROIC { get; set; }

    // ------------------------------------------------------------------
    // DIVIDENDOS
    // ------------------------------------------------------------------

    /// <summary>
    /// <b>Dividend Yield</b><br/>
    /// Mostra o percentual de dividendos pagos em relação ao preço atual da ação. Ajuda a estimar o retorno gerado pelos proventos, mas não garante pagamentos futuros.
    /// </summary>
    public decimal? DIVIDENDOS_Dividend_Yield { get; set; }

    /// <summary>
    /// <b>Payout</b><br/>
    /// Percentual do lucro distribuído aos acionistas na forma de dividendos e juros sobre capital próprio. Quanto maior o payout, maior é a parcela do lucro destinada aos investidores.
    /// </summary>
    public decimal? DIVIDENDOS_Payout { get; set; }

    // ------------------------------------------------------------------
    // ENDIVIDAMENTO
    // ------------------------------------------------------------------

    /// <summary>
    /// <b>Liquidez Corrente</b><br/>
    /// Mostra a capacidade da empresa de pagar suas obrigações de curto prazo. Valores acima de 1 geralmente indicam maior capacidade de pagamento.
    /// </summary>
    public decimal? ENDIVIDAMENTO_Liquidez_Corrente { get; set; }

    /// <summary>
    /// <b>Dívida Líquida / EBITDA</b><br/>
    /// Mostra em quantos anos a empresa poderia quitar sua dívida líquida usando sua geração operacional de caixa atual. Em geral, quanto menor o indicador, mais confortável tende a ser a situação financeira.
    /// </summary>
    public decimal? ENDIVIDAMENTO_Divida_Liquida_EBITDA { get; set; }

    /// <summary>
    /// <b>Dívida Líquida / EBIT</b><br/>
    /// Mostra a relação entre a dívida líquida e o lucro operacional da empresa. Ajuda a avaliar a capacidade de pagamento das dívidas.
    /// </summary>
    public decimal? ENDIVIDAMENTO_Divida_Liquida_EBIT { get; set; }

    /// <summary>
    /// <b>Dívida Líquida / Patrimônio</b><br/>
    /// Compara o endividamento da empresa com seu patrimônio líquido. Quanto menor o indicador, menor tende a ser a dependência de capital de terceiros.
    /// </summary>
    public decimal? ENDIVIDAMENTO_Divida_Liquida_Patrimonio { get; set; }

    /// <summary>
    /// <b>Dívida Bruta / Patrimônio</b><br/>
    /// Compara o total das dívidas com o patrimônio líquido da empresa. Indica o nível de alavancagem financeira da companhia.
    /// </summary>
    public decimal? ENDIVIDAMENTO_Divida_Bruta_Por_Patrimonio { get; set; }

    /// <summary>
    /// <b>Patrimônio / Ativos</b><br/>
    /// Mostra qual parte dos ativos da empresa foi financiada pelos acionistas. Quanto maior o percentual, menor tende a ser a dependência de dívidas.
    /// </summary>
    public decimal? ENDIVIDAMENTO_Patrimonio_Por_Ativos { get; set; }

    /// <summary>
    /// <b>Passivos / Ativos</b><br/>
    /// Mostra qual parte dos ativos da empresa é financiada por obrigações e dívidas. Quanto menor o indicador, menor tende a ser o endividamento.
    /// </summary>
    public decimal? ENDIVIDAMENTO_Passivos_Ativos { get; set; }
}
