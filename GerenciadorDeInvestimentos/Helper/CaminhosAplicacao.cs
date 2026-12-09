namespace GerenciadorDeInvestimentos.Helper;

/// <summary>
/// Centraliza os caminhos dos arquivos de dados do aplicativo (banco SQLite e, futuramente, configurações).
/// Tudo fica na pasta "basedados", dentro da pasta onde o programa está sendo executado.
/// </summary>
public static class CaminhosAplicacao
{
    /// <summary>Nome da pasta que guarda os dados do aplicativo.</summary>
    public const string NomePastaDados = "basedados";

    /// <summary>Nome do arquivo do banco de dados dentro da pasta de dados.</summary>
    public const string NomeArquivoBanco = "base.db";

    /// <summary>Nome do arquivo do banco usado antes da criação da pasta de dados (migrado uma única vez).</summary>
    public const string NomeArquivoBancoAntigo = "SeletorDeAcoes.db";

    /// <summary>Nome do arquivo JSON das configurações do usuário, dentro da pasta de dados.</summary>
    public const string NomeArquivoConfiguracoes = "configuracoes.json";

    /// <summary>
    /// Pasta de referência dos caminhos relativos. Por padrão é a pasta do programa;
    /// pode ser trocada (por exemplo em testes) antes do primeiro acesso ao banco.
    /// </summary>
    public static string PastaBase { get; set; } = AppContext.BaseDirectory;

    /// <summary>Caminho completo da pasta de dados (basedados).</summary>
    public static string PastaDados => Path.Combine(PastaBase, NomePastaDados);

    /// <summary>Caminho completo do banco de dados (basedados\base.db).</summary>
    public static string CaminhoBanco => Path.Combine(PastaDados, NomeArquivoBanco);

    /// <summary>Caminho completo do arquivo de configurações (basedados\configuracoes.json).</summary>
    public static string CaminhoConfiguracoes => Path.Combine(PastaDados, NomeArquivoConfiguracoes);

    /// <summary>Caminho completo do banco antigo, que ficava direto na pasta do programa.</summary>
    public static string CaminhoBancoAntigo => Path.Combine(PastaBase, NomeArquivoBancoAntigo);

    /// <summary>
    /// Garante que a pasta de dados exista e, na primeira execução após a mudança de local,
    /// move o banco antigo (SeletorDeAcoes.db) para o novo caminho, preservando os dados.
    /// O banco antigo só é movido se o novo ainda não existir, para nunca sobrescrever dados.
    /// É seguro chamar várias vezes.
    /// </summary>
    public static void PrepararBancoDeDados()
    {
        Directory.CreateDirectory(PastaDados);

        if (!File.Exists(CaminhoBanco) && File.Exists(CaminhoBancoAntigo))
            File.Move(CaminhoBancoAntigo, CaminhoBanco);
    }

    /// <summary>
    /// Monta a connection string do SQLite apontando para o banco em basedados\base.db,
    /// preparando antes a pasta e a migração do banco antigo.
    /// </summary>
    /// <returns>Connection string pronta para o provedor SQLite.</returns>
    public static string ObterConnectionString()
    {
        PrepararBancoDeDados();
        return $"Data Source={CaminhoBanco}";
    }
}
