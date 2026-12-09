using System.Text.Json.Serialization;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Configuracao;

/// <summary>
/// Uma coluna de indicador escolhida pelo usuário para o grid de Tickers.
/// </summary>
public class ColunaConfigurada
{
    /// <summary>
    /// Nome da propriedade de <see cref="Ticker_Model"/> exibida na coluna (mesma chave de <see cref="CatalogoColunasTicker"/>).
    /// </summary>
    public string Propriedade { get; set; } = string.Empty;

    /// <summary>
    /// Largura da coluna em pixels; <c>null</c> mantém a largura automática padrão.
    /// </summary>
    public int? Largura { get; set; }
}

/// <summary>
/// Configuração do aplicativo que é salva entre execuções:
/// na aba Tickers, as colunas exibidas (na ordem do grid, com largura), a ordenação, os filtros e a fonte.
/// O texto digitado na busca não faz parte da configuração.
/// </summary>
public class ConfiguracaoTickers
{
    /// <summary>
    /// Colunas de indicadores exibidas, na mesma ordem em que aparecem no grid (da esquerda para a direita).
    /// </summary>
    public List<ColunaConfigurada> Colunas { get; set; } = new();

    /// <summary>
    /// Nome da propriedade de <see cref="Ticker_Model"/> usada na ordenação do grid.
    /// </summary>
    public string OrdenarPor { get; set; } = nameof(Ticker_Model.Ticker);

    /// <summary>
    /// Verdadeiro para ordem crescente; falso para decrescente.
    /// </summary>
    public bool OrdemCrescente { get; set; } = true;

    /// <summary>
    /// Id do tipo de ativo filtrado (<see cref="Tipo_Ativo_Model.Id"/>); <c>null</c> significa "Tudo" (sem filtro).
    /// Um id que não existe mais ou está oculto é descartado pela aba, que volta a "Tudo".
    /// </summary>
    [JsonConverter(typeof(ConversorDeFiltroDeTipo))]
    public int? FiltroTipo { get; set; }

    /// <summary>
    /// Filtro de Tipo/Setor: <c>null</c> significa "Tudo"; texto vazio significa "Sem informação"
    /// (ativos sem tipo ou setor); qualquer outro valor é o tipo de fundo ou setor escolhido.
    /// </summary>
    public string? FiltroTipoSetor { get; set; }

    /// <summary>
    /// Código da fonte de importação escolhida (<see cref="Origem.IFonteDeTickers.Codigo"/>).
    /// </summary>
    public string Fonte { get; set; } = FonteTicker.Investidor10;

    /// <summary>
    /// Cria a configuração padrão: as colunas iniciais do catálogo (com largura automática),
    /// ordenação crescente por ticker, sem filtro de tipo e com a primeira fonte do catálogo.
    /// </summary>
    /// <returns>Uma nova instância com os valores padrão.</returns>
    public static ConfiguracaoTickers Padrao()
    {
        return new ConfiguracaoTickers
        {
            Fonte = Origem.CatalogoDeFontes.Padrao.Codigo,
            Colunas = CatalogoColunasTicker.Iniciais
                .Select(p => new ColunaConfigurada { Propriedade = p })
                .ToList()
        };
    }
}
