using System.Text.Json;
using System.Text.Json.Nodes;
using GerenciadorDeInvestimentos.Helper;

namespace GerenciadorDeInvestimentos.Configuracao;

/// <summary>
/// O que uma tela lembra entre execuções: o tamanho da janela e a largura das colunas das tabelas. Cada tela tem
/// uma seção própria em basedados\configuracoes.json, cuja chave começa com <see cref="Prefixo"/>.
/// </summary>
public sealed class ConfiguracaoDeJanela
{
    /// <summary>Início do nome de toda chave do arquivo que guarda uma tela.</summary>
    public const string Prefixo = "Janela";

    private const int TamanhoMinimo = 300;
    private const int TamanhoMaximo = 10000;
    private const int LarguraMinima = 20;
    private const int LarguraMaxima = 2000;

    private static readonly JsonSerializerOptions OpcoesJson = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Largura da janela em pixels; <c>null</c> enquanto o usuário não a alterou.</summary>
    public int? Largura { get; set; }

    /// <summary>Altura da janela em pixels; <c>null</c> enquanto o usuário não a alterou.</summary>
    public int? Altura { get; set; }

    /// <summary>Largura das colunas de cada tabela, em pixels (chave: nome da tabela e da coluna).</summary>
    public Dictionary<string, int> Colunas { get; set; } = new();

    /// <summary>Posição dos divisores arrastáveis da tela, em pixels (chave: nome do divisor).</summary>
    public Dictionary<string, int> Divisores { get; set; } = new();

    /// <summary>
    /// Informa se uma chave do arquivo guarda uma tela. Quem grava a parte das outras abas usa isto para
    /// preservar o que não é seu.
    /// </summary>
    /// <param name="chave">Chave da raiz do arquivo.</param>
    /// <returns>Verdadeiro se a chave é de uma tela.</returns>
    public static bool EhChaveDeJanela(string chave) => chave.StartsWith(Prefixo, StringComparison.Ordinal);

    /// <summary>
    /// Lê o que foi salvo para uma tela. Seção ausente, ilegível ou com valores fora do esperado resulta no padrão
    /// (ou no que sobrou de válido).
    /// </summary>
    /// <param name="chave">Chave da seção; deve começar com <see cref="Prefixo"/>.</param>
    /// <param name="caminho">Arquivo de configurações; <c>null</c> usa basedados\configuracoes.json.</param>
    /// <returns>As opções da tela.</returns>
    public static ConfiguracaoDeJanela Carregar(string chave, string? caminho = null)
    {
        caminho ??= CaminhosAplicacao.CaminhoConfiguracoes;
        try
        {
            var lida = ArquivoConfiguracao.Ler(caminho)[chave]?.Deserialize<ConfiguracaoDeJanela>(OpcoesJson);
            return Sanear(lida);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return new ConfiguracaoDeJanela();
        }
    }

    /// <summary>
    /// Grava a seção da tela, mantendo o restante do arquivo. Exceções de E/S são propagadas ao chamador.
    /// </summary>
    /// <param name="chave">Chave da seção; deve começar com <see cref="Prefixo"/>.</param>
    /// <param name="caminho">Arquivo de configurações; <c>null</c> usa basedados\configuracoes.json.</param>
    public void Salvar(string chave, string? caminho = null)
    {
        caminho ??= CaminhosAplicacao.CaminhoConfiguracoes;

        var raiz = ArquivoConfiguracao.Ler(caminho);
        raiz[chave] = JsonSerializer.SerializeToNode(this, OpcoesJson);
        ArquivoConfiguracao.Gravar(caminho, raiz);
    }

    /// <summary>
    /// Descarta o que não faz sentido: tamanhos e larguras fora dos limites.
    /// </summary>
    /// <param name="lida">O que foi lido; pode ser <c>null</c>.</param>
    /// <returns>Uma configuração válida.</returns>
    private static ConfiguracaoDeJanela Sanear(ConfiguracaoDeJanela? lida)
    {
        if (lida is null)
            return new ConfiguracaoDeJanela();

        if (lida.Largura is < TamanhoMinimo or > TamanhoMaximo || lida.Altura is < TamanhoMinimo or > TamanhoMaximo)
            lida.Largura = lida.Altura = null;

        lida.Colunas = (lida.Colunas ?? new())
            .Where(c => c.Value is >= LarguraMinima and <= LarguraMaxima)
            .ToDictionary(c => c.Key, c => c.Value);
        lida.Divisores = (lida.Divisores ?? new())
            .Where(d => d.Value is >= LarguraMinima and <= TamanhoMaximo)
            .ToDictionary(d => d.Key, d => d.Value);
        return lida;
    }
}
