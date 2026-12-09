using System.Reflection;

namespace GerenciadorDeInvestimentos.Helper;

/// <summary>
/// Fornece o ícone do programa (o símbolo $), o mesmo do executável, para as janelas.
/// </summary>
public static class IconeDoPrograma
{
    /// <summary>Nome do recurso embutido no assembly.</summary>
    private const string NomeDoRecurso = "app.ico";

    /// <summary>Ícone carregado uma única vez e compartilhado entre as janelas.</summary>
    private static readonly Lazy<Icon?> _icone = new(Carregar);

    /// <summary>
    /// Uso: define o <see cref="Form.Icon"/> de uma janela.
    /// Parâmetros: nenhum.
    /// Retorno: o ícone do programa, ou null se o recurso não for encontrado (a janela usa o ícone padrão).
    /// </summary>
    /// <returns>O ícone compartilhado do programa, ou null se o recurso não existir.</returns>
    public static Icon? Obter() => _icone.Value;

    /// <summary>
    /// Uso: lê o ícone embutido no assembly.
    /// Parâmetros: nenhum.
    /// Retorno: o ícone, ou null se o recurso não existir.
    /// </summary>
    /// <returns>O ícone lido do recurso embutido, ou null se ele não existir.</returns>
    private static Icon? Carregar()
    {
        using var fluxo = Assembly.GetExecutingAssembly().GetManifestResourceStream(NomeDoRecurso);
        return fluxo is null ? null : new Icon(fluxo);
    }
}
