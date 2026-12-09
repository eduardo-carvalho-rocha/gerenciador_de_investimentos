using System.ComponentModel;

namespace GerenciadorDeInvestimentos.Helper;

public static class ListExtensionsHelper
{
    /// <summary>
    /// Move um item para a posição anterior (cima).
    /// </summary>
    public static void MoverParaCima<T>(this BindingList<T> lista, int indice)
    {
        // Se for o primeiro item (0), não tem como subir mais
        if (indice <= 0 || indice >= lista.Count) return;

        T item = lista[indice];
        lista.RemoveAt(indice);
        lista.Insert(indice - 1, item);
    }

    /// <summary>
    /// Move um item para a próxima posição (baixo).
    /// </summary>
    public static void MoverParaBaixo<T>(this BindingList<T> lista, int indice)
    {
        // Se for o último item, não tem como descer mais
        if (indice < 0 || indice >= lista.Count - 1) return;

        T item = lista[indice];
        lista.RemoveAt(indice);
        lista.Insert(indice + 1, item);
    }

    /// <summary>
    /// Atualiza um item da lista em um índice específico com um novo objeto.
    /// </summary>
    public static void AtualizarItem<T>(this BindingList<T> lista, int indice, T novoItem)
    {
        if (indice < 0 || indice >= lista.Count) return;

        // Substituir o item no índice dispara automaticamente a atualização no DataGrid
        lista[indice] = novoItem;
    }

    /// <summary>
    /// Notifica a lista que as propriedades de um item foram alteradas manualmente.
    /// </summary>
    public static void NotificarAlteracao<T>(this BindingList<T> lista, int indice)
    {
        if (indice < 0 || indice >= lista.Count) return;

        // Força o DataGrid a reler os valores deste item específico
        lista.ResetItem(indice);
    }

    public static int ObterIndicePorId<T>(this BindingList<T> lista, Func<T, bool> predicado)
    {
        var item = lista.FirstOrDefault(predicado);
        return item != null ? lista.IndexOf(item) : -1;
    }
}