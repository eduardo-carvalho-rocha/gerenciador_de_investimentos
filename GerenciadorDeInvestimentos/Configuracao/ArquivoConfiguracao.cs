using System.Text.Json;
using System.Text.Json.Nodes;

namespace GerenciadorDeInvestimentos.Configuracao;

/// <summary>
/// Acesso ao JSON de configurações como um todo. O arquivo é dividido entre as abas, então quem grava
/// precisa preservar a parte das outras.
/// </summary>
internal static class ArquivoConfiguracao
{
    /// <summary>
    /// Lê o objeto raiz. Arquivo ausente ou com JSON inválido resulta em um objeto vazio; falhas de E/S são
    /// propagadas, para que uma gravação não apague o que não conseguiu ler.
    /// </summary>
    public static JsonObject Ler(string caminho)
    {
        if (!File.Exists(caminho))
            return new JsonObject();

        try
        {
            return JsonNode.Parse(File.ReadAllText(caminho)) as JsonObject ?? new JsonObject();
        }
        catch (JsonException)
        {
            return new JsonObject();
        }
    }

    /// <summary>
    /// Grava em um arquivo temporário e depois substitui o definitivo, para nunca deixar o arquivo pela metade.
    /// </summary>
    public static void Gravar(string caminho, JsonObject raiz)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(caminho))!);

        var temporario = caminho + ".tmp";
        File.WriteAllText(temporario, raiz.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporario, caminho, overwrite: true);
    }
}
