using System.ComponentModel;

namespace GerenciadorDeInvestimentos.Helper;

/// <summary>
/// Métodos de extensão para facilitar o uso de enums na interface (ComboBox, grids etc.),
/// principalmente para obter o texto amigável definido em <see cref="DescriptionAttribute"/>.
/// </summary>
public static class EnumExtensionsHelper
{
    /// <summary>
    /// Obtém o texto do atributo <see cref="DescriptionAttribute"/> do valor informado.
    /// Caso o valor não possua o atributo, retorna o próprio nome do valor do enum.
    /// </summary>
    /// <param name="valor">Valor do enum que se deseja descrever.</param>
    /// <returns>Descrição amigável do valor, ou o nome do valor se não houver descrição.</returns>
    public static string ObterDescricao(this System.Enum valor)
    {
        // Localiza o campo (membro) do enum correspondente ao valor informado
        var campo = valor.GetType().GetField(valor.ToString());

        // Lê o atributo [Description], caso exista
        var atributo = campo?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                             .OfType<DescriptionAttribute>()
                             .FirstOrDefault();

        return atributo?.Description ?? valor.ToString();
    }

    /// <summary>
    /// Lista todos os valores de um enum junto com suas descrições,
    /// no formato adequado para preencher um ComboBox (DisplayMember = Descricao, ValueMember = Valor).
    /// </summary>
    /// <typeparam name="TEnum">Tipo do enum que será listado.</typeparam>
    /// <returns>Lista de itens com o valor do enum e sua descrição, na ordem de declaração.</returns>
    public static List<ItemEnum<TEnum>> ListarComDescricao<TEnum>() where TEnum : struct, System.Enum
    {
        return System.Enum.GetValues<TEnum>()
                          .Select(v => new ItemEnum<TEnum>(v, v.ObterDescricao()))
                          .ToList();
    }
}

/// <summary>
/// Representa um item de enum para exibição em controles de seleção,
/// associando o valor do enum ao texto que será mostrado ao usuário.
/// </summary>
/// <typeparam name="TEnum">Tipo do enum representado.</typeparam>
/// <param name="Valor">Valor do enum (usado como ValueMember).</param>
/// <param name="Descricao">Texto amigável do valor (usado como DisplayMember).</param>
public record ItemEnum<TEnum>(TEnum Valor, string Descricao) where TEnum : struct, System.Enum;
