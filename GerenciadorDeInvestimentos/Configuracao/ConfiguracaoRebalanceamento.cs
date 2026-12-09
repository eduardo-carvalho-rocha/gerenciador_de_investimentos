using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Rebalanceamento;

namespace GerenciadorDeInvestimentos.Configuracao;

/// <summary>
/// O que cada aba de rebalanceamento lembra entre execuções: uma seção por tipo de ativo
/// (veja <see cref="Secao"/>) de basedados\configuracoes.json.
/// </summary>
public class ConfiguracaoRebalanceamento
{
    /// <summary>Início do nome de toda chave do arquivo que pertence ao rebalanceamento.</summary>
    private const string PrefixoDasChaves = "Rebalanceamento";

    /// <summary>Chave que guarda o tipo de ativo escolhido na aba.</summary>
    private const string ChaveDoTipoEscolhido = "RebalanceamentoTipo";

    /// <summary>Chave que guarda a lista de tipos marcados na aba (substitui <see cref="ChaveDoTipoEscolhido"/>).</summary>
    private const string ChaveDosTiposEscolhidos = "RebalanceamentoTipos";

    /// <summary>
    /// Nome da seção de cada tipo (pelo id): "RebalanceamentoACOES", "RebalanceamentoFII" e "Rebalanceamento" seguido
    /// do id para os tipos criados pelo usuário.
    /// </summary>
    /// <param name="tipo">Id do tipo de ativo.</param>
    /// <returns>A chave da seção no arquivo de configurações.</returns>
    public static string Secao(int tipo) => tipo switch
    {
        Tipo_Ativo_Model.IdAcao => $"{PrefixoDasChaves}ACOES",
        Tipo_Ativo_Model.IdFii => $"{PrefixoDasChaves}FII",
        _ => $"{PrefixoDasChaves}{tipo}"
    };

    /// <summary>Nome que a seção de ações tinha antes de passar a se chamar como a dos FIIs; ainda é lido.</summary>
    private const string SecaoAntigaDeAcoes = PrefixoDasChaves;

    /// <summary>
    /// Informa se uma chave do arquivo pertence ao rebalanceamento (uma seção de tipo ou o tipo escolhido).
    /// Quem grava a parte das outras abas usa isto para preservar o que não é seu.
    /// </summary>
    /// <param name="chave">Chave da raiz do arquivo.</param>
    /// <returns>Verdadeiro se a chave é do rebalanceamento.</returns>
    public static bool EhChaveDoRebalanceamento(string chave) =>
        chave.StartsWith(PrefixoDasChaves, StringComparison.Ordinal);

    /// <summary>
    /// Lê os ids dos tipos de ativo marcados na última vez. Um arquivo antigo, que guardava um só tipo, vale como
    /// uma lista com ele.
    /// </summary>
    /// <param name="caminho">Arquivo de configurações; <c>null</c> usa basedados\configuracoes.json.</param>
    /// <returns>Os ids salvos; lista vazia se nunca foram escolhidos ou o arquivo não pôde ser lido.</returns>
    public static IReadOnlyList<int> CarregarTiposEscolhidos(string? caminho = null)
    {
        caminho ??= CaminhosAplicacao.CaminhoConfiguracoes;
        try
        {
            var raiz = ArquivoConfiguracao.Ler(caminho);

            if (raiz[ChaveDosTiposEscolhidos] is JsonArray lista)
            {
                return lista
                    .Select(n => n is JsonValue v && v.TryGetValue<int>(out var id) ? (int?)id : null)
                    .Where(id => id is not null)
                    .Select(id => id!.Value)
                    .Distinct()
                    .ToList();
            }

            return raiz[ChaveDoTipoEscolhido] is JsonValue valor && valor.TryGetValue<int>(out var antigo)
                ? [antigo]
                : [];
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    /// <summary>
    /// Grava os ids dos tipos de ativo marcados, mantendo o restante do arquivo. Exceções de E/S são propagadas.
    /// </summary>
    /// <param name="tipos">Ids dos tipos marcados.</param>
    /// <param name="caminho">Arquivo de configurações; <c>null</c> usa basedados\configuracoes.json.</param>
    public static void SalvarTiposEscolhidos(IEnumerable<int> tipos, string? caminho = null)
    {
        caminho ??= CaminhosAplicacao.CaminhoConfiguracoes;

        var raiz = ArquivoConfiguracao.Ler(caminho);
        raiz[ChaveDosTiposEscolhidos] = new JsonArray(tipos.Select(t => (JsonNode?)JsonValue.Create(t)).ToArray());
        raiz.Remove(ChaveDoTipoEscolhido);
        ArquivoConfiguracao.Gravar(caminho, raiz);
    }

    public const int MetaPadrao = 10;
    public const int MetaMaxima = 100;

    /// <summary>Arquivo usado antes de a aba passar a gravar em configuracoes.json (migrado uma única vez).</summary>
    private const string NomeArquivoAntigo = "rebalanceamento.json";

    private const int LarguraMinima = 20;
    private const int LarguraMaxima = 2000;

    private static readonly JsonSerializerOptions OpcoesJson = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>Quantidade de ativos que a carteira deve conter.</summary>
    public int Meta { get; set; } = MetaPadrao;

    /// <summary>Valor em R$ como o usuário digitou.</summary>
    public string Valor { get; set; } = string.Empty;

    /// <summary>Se o que passa do alvo é vendido ou mantido.</summary>
    public Excedente Excedente { get; set; } = Excedente.Manter;

    public Arredondamento Arredondamento { get; set; } = Arredondamento.ParaBaixo;

    /// <summary>Larguras das colunas da tabela, em pixels, ajustadas pelo usuário (chave: nome da coluna).</summary>
    public Dictionary<string, int> Larguras { get; set; } = new();

    /// <summary>
    /// Carrega o que foi salvo. Seção ausente ou ilegível resulta no padrão; valores fora do esperado voltam
    /// ao padrão. Se ainda não há a seção de ações e existe o arquivo antigo ao lado, ele é incorporado e apagado.
    /// </summary>
    public static ConfiguracaoRebalanceamento Carregar(
        string? caminho = null, int tipo = Tipo_Ativo_Model.IdAcao)
    {
        caminho ??= CaminhosAplicacao.CaminhoConfiguracoes;
        try
        {
            var raiz = ArquivoConfiguracao.Ler(caminho);

            // A seção de ações já se chamou "Rebalanceamento": enquanto não for regravada, ainda vale.
            var lida = raiz[Secao(tipo)] ?? (tipo == Tipo_Ativo_Model.IdAcao ? raiz[SecaoAntigaDeAcoes] : null);
            return lida is { } secao
                ? Interpretar(secao)
                // O arquivo antigo era só de ações.
                : tipo == Tipo_Ativo_Model.IdAcao ? Migrar(caminho) : new ConfiguracaoRebalanceamento();
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return new ConfiguracaoRebalanceamento();
        }
    }

    /// <summary>Grava a seção, mantendo o restante do arquivo. Exceções de E/S são propagadas ao chamador.</summary>
    public void Salvar(string? caminho = null, int tipo = Tipo_Ativo_Model.IdAcao)
    {
        caminho ??= CaminhosAplicacao.CaminhoConfiguracoes;

        var raiz = ArquivoConfiguracao.Ler(caminho);
        raiz[Secao(tipo)] = JsonSerializer.SerializeToNode(this, OpcoesJson);

        // O nome antigo da seção de ações fica obsoleto assim que o novo é gravado.
        if (tipo == Tipo_Ativo_Model.IdAcao)
            raiz.Remove(SecaoAntigaDeAcoes);

        ArquivoConfiguracao.Gravar(caminho, raiz);
    }

    private static ConfiguracaoRebalanceamento Migrar(string caminho)
    {
        var antigo = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(caminho))!, NomeArquivoAntigo);
        if (!File.Exists(antigo))
            return new ConfiguracaoRebalanceamento();

        var lida = Interpretar(JsonNode.Parse(File.ReadAllText(antigo)));
        try
        {
            // O antigo só é apagado depois de o conteúdo estar no arquivo novo.
            lida.Salvar(caminho);
            File.Delete(antigo);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Fica para a próxima execução; as opções lidas já valem nesta.
        }

        return lida;
    }

    /// <summary>
    /// Uso: transforma uma seção lida do arquivo em opções válidas. Uma seção antiga, sem "Excedente", vira
    /// "Vender" se a distribuição era "VenderExcesso". Parâmetros: secao. Retorno: as opções.
    /// </summary>
    /// <param name="secao">Seção do JSON; <c>null</c> resulta no padrão.</param>
    /// <returns>As opções, já saneadas.</returns>
    /// <exception cref="JsonException">A seção não tem o formato esperado.</exception>
    private static ConfiguracaoRebalanceamento Interpretar(JsonNode? secao)
    {
        var lida = secao.Deserialize<ConfiguracaoRebalanceamento>(OpcoesJson);
        if (lida is not null && secao is JsonObject objeto && !objeto.ContainsKey(nameof(Excedente))
            && objeto["Distribuicao"] is JsonValue antiga && antiga.TryGetValue<string>(out var nome) && nome == "VenderExcesso")
        {
            lida.Excedente = Excedente.Vender;
        }

        return Sanear(lida);
    }

    private static ConfiguracaoRebalanceamento Sanear(ConfiguracaoRebalanceamento? lida)
    {
        if (lida is null)
            return new ConfiguracaoRebalanceamento();

        if (lida.Meta is < 1 or > MetaMaxima)
            lida.Meta = MetaPadrao;
        if (!System.Enum.IsDefined(lida.Excedente))
            lida.Excedente = Excedente.Manter;
        if (!System.Enum.IsDefined(lida.Arredondamento))
            lida.Arredondamento = Arredondamento.ParaBaixo;

        lida.Valor ??= string.Empty;
        lida.Larguras = (lida.Larguras ?? new())
            .Where(l => l.Value is >= LarguraMinima and <= LarguraMaxima)
            .ToDictionary(l => l.Key, l => l.Value);

        return lida;
    }
}
