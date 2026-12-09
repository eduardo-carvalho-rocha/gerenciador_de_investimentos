using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Helper;

/// <summary>
/// Forma de exibir o valor numérico de uma coluna do grid de tickers.
/// </summary>
public enum FormatoColunaTicker
{
    /// <summary>
    /// Número com duas casas decimais (ex.: 4,44).
    /// </summary>
    Decimal,

    /// <summary>
    /// Número com duas casas decimais seguido de "%" (ex.: 7,87%).
    /// </summary>
    Percentual,

    /// <summary>
    /// Valor em reais com duas casas decimais (ex.: R$ 45,63).
    /// </summary>
    Moeda,

    /// <summary>
    /// Valor em reais sem casas decimais, para valores grandes (ex.: R$ 3.170.390.000).
    /// </summary>
    MoedaInteira,

    /// <summary>
    /// Texto livre (ex.: "Financeiro"), alinhado à esquerda e sem formatação numérica.
    /// </summary>
    Texto,

    /// <summary>
    /// Data e hora no formato dd/MM/yyyy HH:mm:ss (ex.: 08/11/2026 14:30:05); o valor ausente fica em branco.
    /// </summary>
    DataHora
}

/// <summary>
/// Descreve uma coluna que pode ser exibida no grid de tickers.
/// </summary>
/// <param name="Propriedade">Nome da propriedade de <see cref="Ticker_Model"/> exibida na coluna.</param>
/// <param name="Titulo">Título da coluna, com o nome do indicador como aparece no site (ex.: "Dívida Líquida / EBITDA").</param>
/// <param name="Grupo">Grupo do indicador (Valuation, Eficiência, Rentabilidade, Dividendos, Endividamento ou Geral).</param>
/// <param name="Formato">Forma de exibir o valor.</param>
/// <param name="Descricao">Explicação do indicador, exibida como tooltip do cabeçalho.</param>
public sealed record ColunaTicker(
    string Propriedade,
    string Titulo,
    string Grupo,
    FormatoColunaTicker Formato,
    string Descricao)
{
    /// <summary>
    /// Formato de exibição de data e hora usado nos grids e na exportação: dd/MM/yyyy HH:mm:ss.
    /// </summary>
    public const string FormatoDataHora = "dd/MM/yyyy HH:mm:ss";

    /// <summary>
    /// Formato (<see cref="string.Format(string,object)"/>) usado pelo grid para exibir o valor da coluna.
    /// </summary>
    public string FormatoGrid => Formato switch
    {
        FormatoColunaTicker.Percentual => "#,##0.00\"%\"",
        FormatoColunaTicker.Moeda => "C2",
        FormatoColunaTicker.MoedaInteira => "C0",
        FormatoColunaTicker.Texto => string.Empty,
        FormatoColunaTicker.DataHora => FormatoDataHora,
        _ => "N2"
    };
}

/// <summary>
/// Catálogo de todas as colunas de indicadores do grid de tickers (preço, liquidez e indicadores fundamentalistas),
/// com título, formato e a descrição usada nos tooltips.
/// </summary>
public static class CatalogoColunasTicker
{
    /// <summary>
    /// Todas as colunas disponíveis, na ordem em que aparecem na lista de campos.
    /// </summary>
    public static IReadOnlyList<ColunaTicker> Todas { get; } = new List<ColunaTicker>
    {
        new(nameof(Ticker_Model.PrecoAtual), "Preço atual", "Geral", FormatoColunaTicker.Moeda,
            "Última cotação do ativo (R$)."),
        new(nameof(Ticker_Model.Liquidez_Diaria), "Liquidez diária", "Geral", FormatoColunaTicker.MoedaInteira,
            "Volume financeiro médio negociado por dia (R$). Quanto maior, mais fácil comprar ou vender o ativo sem afetar o preço."),
        new(nameof(Ticker_Model.Tipo_Setor), "Tipo / Setor", "Geral", FormatoColunaTicker.Texto,
            "Para FIIs, o tipo de fundo (ex.: Fundo de Papel, Fundo de Tijolo); para ações, o setor de atuação da empresa (ex.: Financeiro)."),
        new(nameof(Ticker_Model.FII_Vacancia), "Vacância", "Geral", FormatoColunaTicker.Percentual,
            "Só para FIIs: percentual dos imóveis do fundo sem inquilino. Quanto menor, mais imóveis estão gerando aluguel. Fundos de papel aparecem com 0%."),
        new(nameof(Ticker_Model.Fonte), "Fonte", "Geral", FormatoColunaTicker.Texto,
            "Quem fez a última gravação: a fonte de importação (ex.: INVESTIDOR10) ou MANUAL (digitado pelo usuário)."),
        new(nameof(Ticker_Model.AtualizadoEm), "Atualizado em", "Geral", FormatoColunaTicker.DataHora,
            "Data e hora da última atualização: importação que trouxe o preço ou cadastro manual."),

        // Valuation
        new(nameof(Ticker_Model.VALUATION_P_VP), "P/VP", "Valuation", FormatoColunaTicker.Decimal,
            "Compara o preço da ação com o valor patrimonial da empresa. Um P/VP de 1 significa que a ação está sendo negociada próxima ao valor contábil da empresa."),
        new(nameof(Ticker_Model.VALUATION_P_L), "P/L", "Valuation", FormatoColunaTicker.Decimal,
            "Mostra quantos anos de lucro a empresa precisaria gerar para \"pagar\" o valor atual da ação. Em geral, quanto menor o P/L, mais barata a ação pode parecer em relação ao lucro da empresa."),
        new(nameof(Ticker_Model.VALUATION_P_Receita), "P/Receita (PSR)", "Valuation", FormatoColunaTicker.Decimal,
            "Compara o valor da empresa na bolsa com sua receita anual. Em geral, quanto menor o indicador, menor é o preço pago por cada real de faturamento."),
        new(nameof(Ticker_Model.VALUATION_EV_EBITDA), "EV/EBITDA", "Valuation", FormatoColunaTicker.Decimal,
            "Compara o valor total da empresa com sua geração operacional de caixa. Em geral, valores menores podem indicar uma empresa mais barata em relação à sua operação."),
        new(nameof(Ticker_Model.VALUATION_EV_EBIT), "EV/EBIT", "Valuation", FormatoColunaTicker.Decimal,
            "Compara o valor total da empresa com seu lucro operacional. É utilizado para avaliar quanto o mercado está pagando pela operação da empresa."),
        new(nameof(Ticker_Model.VALUATION_P_EBITDA), "P/EBITDA", "Valuation", FormatoColunaTicker.Decimal,
            "Compara o preço da ação com a geração operacional de caixa da empresa. Pode ajudar a identificar empresas negociadas a preços mais atrativos."),
        new(nameof(Ticker_Model.VALUATION_P_EBIT), "P/EBIT", "Valuation", FormatoColunaTicker.Decimal,
            "Compara o preço da ação com o lucro operacional da empresa. Quanto menor o indicador, menor tende a ser o preço pago pelo lucro operacional."),
        new(nameof(Ticker_Model.VALUATION_P_Ativo), "P/Ativo", "Valuation", FormatoColunaTicker.Decimal,
            "Mostra quanto o mercado paga pelos ativos da empresa. Quanto menor o indicador, menor tende a ser o preço pago por cada real em ativos."),
        new(nameof(Ticker_Model.VALUATION_P_Ativo_Circ_Liq), "P/Ativo Circ. Líq.", "Valuation", FormatoColunaTicker.Decimal,
            "Compara o valor da empresa com seus recursos de curto prazo, descontadas as obrigações de curto prazo. É um indicador usado para avaliar o valor da empresa em relação à sua liquidez."),
        new(nameof(Ticker_Model.VALUATION_P_Cap_Giro), "P/Cap. Giro", "Valuation", FormatoColunaTicker.Decimal,
            "Compara o valor da empresa com os recursos utilizados para financiar suas operações do dia a dia. Pode indicar o nível de valorização da empresa em relação ao seu capital de giro."),
        new(nameof(Ticker_Model.VALUATION_LPA), "LPA", "Valuation", FormatoColunaTicker.Moeda,
            "Lucro por ação. Mostra quanto lucro a empresa gerou para cada ação durante o período analisado."),
        new(nameof(Ticker_Model.VALUATION_VPA), "VPA", "Valuation", FormatoColunaTicker.Moeda,
            "Valor patrimonial por ação. Mostra quanto do patrimônio líquido da empresa corresponde a cada ação emitida."),

        // Eficiência
        new(nameof(Ticker_Model.EFICIENCIA_Margem_Bruta), "Margem Bruta", "Eficiência", FormatoColunaTicker.Percentual,
            "Mostra quanto sobra das vendas após descontar apenas os custos dos produtos ou serviços vendidos. Ajuda a avaliar a capacidade da empresa de gerar lucro em sua atividade principal."),
        new(nameof(Ticker_Model.EFICIENCIA_Margem_EBITDA), "Margem EBITDA", "Eficiência", FormatoColunaTicker.Percentual,
            "Mostra a geração de caixa da operação antes de juros, impostos, depreciação e amortização. É uma das métricas mais utilizadas para avaliar a eficiência operacional."),
        new(nameof(Ticker_Model.EFICIENCIA_Margem_EBIT), "Margem EBIT", "Eficiência", FormatoColunaTicker.Percentual,
            "Mostra a rentabilidade da operação da empresa antes de despesas financeiras e impostos. Quanto maior a margem, maior tende a ser a eficiência operacional."),
        new(nameof(Ticker_Model.EFICIENCIA_Margem_Liquida), "Margem Líquida", "Eficiência", FormatoColunaTicker.Percentual,
            "Mostra quanto sobra de lucro para a empresa após pagar todas as despesas. Quanto maior a margem, mais eficiente tende a ser a operação."),
        new(nameof(Ticker_Model.EFICIENCIA_Giro_de_Ativos), "Giro de Ativos", "Eficiência", FormatoColunaTicker.Decimal,
            "Mostra a capacidade da empresa de gerar receitas utilizando seus ativos. Quanto maior o indicador, maior tende a ser a eficiência na utilização dos recursos."),

        // Rentabilidade
        new(nameof(Ticker_Model.RENTABILIDADE_ROE), "ROE", "Rentabilidade", FormatoColunaTicker.Percentual,
            "Mostra o retorno gerado sobre o patrimônio dos acionistas. Quanto maior o ROE, maior tende a ser a capacidade da empresa de gerar lucro com o capital investido."),
        new(nameof(Ticker_Model.RENTABILIDADE_ROA), "ROA", "Rentabilidade", FormatoColunaTicker.Percentual,
            "Mostra o retorno gerado pelos ativos da empresa. Indica a eficiência da companhia em transformar seus recursos em lucro."),
        new(nameof(Ticker_Model.RENTABILIDADE_ROIC), "ROIC", "Rentabilidade", FormatoColunaTicker.Percentual,
            "Mostra o retorno obtido sobre o capital investido na empresa. Ajuda a avaliar a eficiência da empresa na alocação de recursos."),

        // Dividendos
        new(nameof(Ticker_Model.DIVIDENDOS_Dividend_Yield), "Dividend Yield", "Dividendos", FormatoColunaTicker.Percentual,
            "Mostra o percentual de dividendos pagos em relação ao preço atual da ação. Ajuda a estimar o retorno gerado pelos proventos, mas não garante pagamentos futuros."),
        new(nameof(Ticker_Model.DIVIDENDOS_Payout), "Payout", "Dividendos", FormatoColunaTicker.Percentual,
            "Percentual do lucro distribuído aos acionistas na forma de dividendos e juros sobre capital próprio. Quanto maior o payout, maior é a parcela do lucro destinada aos investidores."),

        // Endividamento
        new(nameof(Ticker_Model.ENDIVIDAMENTO_Liquidez_Corrente), "Liquidez Corrente", "Endividamento", FormatoColunaTicker.Decimal,
            "Mostra a capacidade da empresa de pagar suas obrigações de curto prazo. Valores acima de 1 geralmente indicam maior capacidade de pagamento."),
        new(nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Liquida_EBITDA), "Dívida Líquida / EBITDA", "Endividamento", FormatoColunaTicker.Decimal,
            "Mostra em quantos anos a empresa poderia quitar sua dívida líquida usando sua geração operacional de caixa atual. Em geral, quanto menor o indicador, mais confortável tende a ser a situação financeira."),
        new(nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Liquida_EBIT), "Dívida Líquida / EBIT", "Endividamento", FormatoColunaTicker.Decimal,
            "Mostra a relação entre a dívida líquida e o lucro operacional da empresa. Ajuda a avaliar a capacidade de pagamento das dívidas."),
        new(nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Liquida_Patrimonio), "Dívida Líquida / Patrimônio", "Endividamento", FormatoColunaTicker.Decimal,
            "Compara o endividamento da empresa com seu patrimônio líquido. Quanto menor o indicador, menor tende a ser a dependência de capital de terceiros."),
        new(nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Bruta_Por_Patrimonio), "Dívida Bruta / Patrimônio", "Endividamento", FormatoColunaTicker.Decimal,
            "Compara o total das dívidas com o patrimônio líquido da empresa. Indica o nível de alavancagem financeira da companhia."),
        new(nameof(Ticker_Model.ENDIVIDAMENTO_Patrimonio_Por_Ativos), "Patrimônio / Ativos", "Endividamento", FormatoColunaTicker.Decimal,
            "Mostra qual parte dos ativos da empresa foi financiada pelos acionistas. Quanto maior o percentual, menor tende a ser a dependência de dívidas."),
        new(nameof(Ticker_Model.ENDIVIDAMENTO_Passivos_Ativos), "Passivos / Ativos", "Endividamento", FormatoColunaTicker.Decimal,
            "Mostra qual parte dos ativos da empresa é financiada por obrigações e dívidas. Quanto menor o indicador, menor tende a ser o endividamento.")
    };

    /// <summary>
    /// Propriedades exibidas inicialmente no grid, na ordem das colunas.
    /// </summary>
    public static IReadOnlyList<string> Iniciais { get; } = new List<string>
    {
        nameof(Ticker_Model.Fonte),
        nameof(Ticker_Model.VALUATION_P_VP),
        nameof(Ticker_Model.VALUATION_P_L),
        nameof(Ticker_Model.EFICIENCIA_Margem_Bruta),
        nameof(Ticker_Model.EFICIENCIA_Margem_EBITDA),
        nameof(Ticker_Model.EFICIENCIA_Margem_EBIT),
        nameof(Ticker_Model.EFICIENCIA_Margem_Liquida),
        nameof(Ticker_Model.DIVIDENDOS_Dividend_Yield),
        nameof(Ticker_Model.ENDIVIDAMENTO_Liquidez_Corrente),
        nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Liquida_EBITDA),
        nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Liquida_EBIT)
    };

    /// <summary>
    /// Procura a coluna do catálogo pelo nome da propriedade do <see cref="Ticker_Model"/>.
    /// </summary>
    /// <param name="propriedade">Nome da propriedade (ex.: "VALUATION_P_VP").</param>
    /// <returns>A coluna encontrada ou <c>null</c> se não existir no catálogo.</returns>
    public static ColunaTicker? Obter(string propriedade)
    {
        return Todas.FirstOrDefault(c => c.Propriedade == propriedade);
    }
}
