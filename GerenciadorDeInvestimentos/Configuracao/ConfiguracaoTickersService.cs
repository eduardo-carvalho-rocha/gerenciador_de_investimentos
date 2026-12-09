using System.Text.Json;
using System.Text.Json.Serialization;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;

namespace GerenciadorDeInvestimentos.Configuracao;

/// <summary>
/// Lê e grava a configuração da aba Tickers (<see cref="ConfiguracaoTickers"/>) em um arquivo JSON.
/// A leitura nunca lança exceção: arquivo ausente, ilegível ou com dados desatualizados resulta
/// na configuração padrão (ou na parte aproveitável do arquivo).
/// </summary>
public class ConfiguracaoTickersService
{
    /// <summary>Menor largura de coluna aceita (em pixels).</summary>
    private const int LarguraMinima = 20;

    /// <summary>Maior largura de coluna aceita (em pixels).</summary>
    private const int LarguraMaxima = 2000;

    /// <summary>
    /// Opções do JSON: indentado para facilitar a leitura/edição manual, nomes sem distinção de maiúsculas
    /// e enumerações gravadas pelo nome (ex.: "FII").
    /// </summary>
    private static readonly JsonSerializerOptions OpcoesJson = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>Caminho completo do arquivo de configuração.</summary>
    private readonly string _caminho;

    /// <summary>
    /// Cria o serviço.
    /// </summary>
    /// <param name="caminho">Caminho do arquivo JSON; quando omitido, usa basedados\configuracoes.json.</param>
    public ConfiguracaoTickersService(string? caminho = null)
    {
        _caminho = caminho ?? CaminhosAplicacao.CaminhoConfiguracoes;
    }

    /// <summary>
    /// Carrega a configuração salva.
    /// Arquivo inexistente ou ilegível devolve <see cref="ConfiguracaoTickers.Padrao"/>;
    /// colunas desconhecidas ou repetidas e valores inválidos são ignorados, aproveitando o restante.
    /// </summary>
    /// <returns>Configuração pronta para uso (nunca <c>null</c>).</returns>
    public ConfiguracaoTickers Carregar()
    {
        try
        {
            if (!File.Exists(_caminho))
                return ConfiguracaoTickers.Padrao();

            var json = File.ReadAllText(_caminho);
            var configuracao = JsonSerializer.Deserialize<ConfiguracaoTickers>(json, OpcoesJson);
            if (configuracao is null)
                return ConfiguracaoTickers.Padrao();

            // Se o arquivo nem cita as colunas, usa as iniciais; uma lista vazia explícita é respeitada.
            using var documento = JsonDocument.Parse(json);

            var citaColunas = documento.RootElement.ValueKind == JsonValueKind.Object
                && documento.RootElement.EnumerateObject()
                    .Any(p => p.Name.Equals(nameof(ConfiguracaoTickers.Colunas), StringComparison.OrdinalIgnoreCase)
                              && p.Value.ValueKind == JsonValueKind.Array);

            return Sanear(configuracao, citaColunas);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return ConfiguracaoTickers.Padrao();
        }
    }

    /// <summary>
    /// Grava a configuração no arquivo JSON, criando a pasta se necessário.
    /// A gravação é feita em um arquivo temporário e depois substitui o definitivo,
    /// para nunca deixar o arquivo pela metade. Exceções de E/S são propagadas ao chamador,
    /// que decide como avisar o usuário.
    /// </summary>
    /// <param name="configuracao">Configuração a salvar.</param>
    public void Salvar(ConfiguracaoTickers configuracao)
    {
        var raiz = JsonSerializer.SerializeToNode(configuracao, OpcoesJson)!.AsObject();

        // O arquivo também guarda as seções do rebalanceamento (uma por tipo de ativo e o tipo escolhido) e as das
        // telas da nota de corretagem, que precisam sobreviver.
        var atual = ArquivoConfiguracao.Ler(_caminho);
        foreach (var (chave, valor) in atual.Where(p => ConfiguracaoRebalanceamento.EhChaveDoRebalanceamento(p.Key)
                                                        || ConfiguracaoDeJanela.EhChaveDeJanela(p.Key)))
        {
            if (valor is not null)
                raiz[chave] = valor.DeepClone();
        }

        ArquivoConfiguracao.Gravar(_caminho, raiz);
    }

    /// <summary>
    /// Remove do que foi lido tudo o que o aplicativo não reconhece ou que não faz sentido.
    /// </summary>
    /// <param name="lida">Configuração desserializada do arquivo.</param>
    /// <param name="citaColunas">Verdadeiro se o arquivo trazia a lista de colunas.</param>
    /// <returns>Configuração válida.</returns>
    private static ConfiguracaoTickers Sanear(ConfiguracaoTickers lida, bool citaColunas)
    {
        var padrao = ConfiguracaoTickers.Padrao();
        var resultado = new ConfiguracaoTickers();

        if (!citaColunas)
        {
            resultado.Colunas = padrao.Colunas;
        }
        else
        {
            var vistas = new HashSet<string>(StringComparer.Ordinal);
            foreach (var coluna in lida.Colunas ?? new List<ColunaConfigurada>())
            {
                // Ignora itens nulos, colunas que não existem mais no catálogo e repetições.
                if (coluna is null || CatalogoColunasTicker.Obter(coluna.Propriedade) is null)
                    continue;
                if (!vistas.Add(coluna.Propriedade))
                    continue;

                var largura = coluna.Largura is >= LarguraMinima and <= LarguraMaxima ? coluna.Largura : null;
                resultado.Colunas.Add(new ColunaConfigurada { Propriedade = coluna.Propriedade, Largura = largura });
            }
        }

        // A ordenação precisa apontar para uma propriedade existente; indicadores só valem se a coluna estiver visível.
        // Antes dos tipos configuráveis, a coluna Tipo se chamava TipoAtivo e guardava o enum.
        var ordenarPor = lida.OrdenarPor == "TipoAtivo" ? nameof(Ticker_Model.TipoAtivoNome) : lida.OrdenarPor;
        var existe = !string.IsNullOrWhiteSpace(ordenarPor) && typeof(Ticker_Model).GetProperty(ordenarPor) is not null;
        var indicadorOculto = existe
            && CatalogoColunasTicker.Obter(ordenarPor) is not null
            && !resultado.Colunas.Any(c => c.Propriedade == ordenarPor);
        if (existe && !indicadorOculto)
        {
            resultado.OrdenarPor = ordenarPor;
            resultado.OrdemCrescente = lida.OrdemCrescente;
        }

        // O filtro de tipo é validado pela aba contra os tipos que existem no banco.
        resultado.FiltroTipo = lida.FiltroTipo;

        // O filtro de Tipo/Setor é validado pelo formulário contra os valores que existem no banco.
        resultado.FiltroTipoSetor = lida.FiltroTipoSetor?.Trim();

        // Uma fonte salva que não existe mais dá lugar à padrão.
        resultado.Fonte = CatalogoDeFontes.Obter(lida.Fonte)?.Codigo ?? padrao.Fonte;

        return resultado;
    }
}
