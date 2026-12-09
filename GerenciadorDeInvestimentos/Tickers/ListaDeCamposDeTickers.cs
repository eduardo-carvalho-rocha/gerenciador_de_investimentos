using GerenciadorDeInvestimentos.Helper;

namespace GerenciadorDeInvestimentos.Tickers;

/// <summary>
/// A lista de campos (árvore com caixas de seleção) ao lado do grid: um nó por seção (Valuation, Eficiência...)
/// e, dentro dele, um nó por indicador.
/// </summary>
internal static class ListaDeCamposDeTickers
{
    /// <summary>
    /// Monta a árvore com o título completo de cada indicador. O tooltip mostra a explicação.
    /// </summary>
    /// <param name="arvore">Árvore a preencher.</param>
    /// <param name="estaNoGrid">Diz se a coluna do indicador (nome da propriedade) já é exibida.</param>
    public static void Preencher(TreeView arvore, Func<string, bool> estaNoGrid)
    {
        arvore.Nodes.Clear();

        // Agrupa mantendo a ordem do catálogo (a ordem dos grupos segue a primeira aparição).
        foreach (var grupo in CatalogoColunasTicker.Todas.GroupBy(c => c.Grupo))
        {
            var noGrupo = new TreeNode(grupo.Key);

            foreach (var campo in grupo)
            {
                noGrupo.Nodes.Add(new TreeNode(campo.Titulo)
                {
                    Tag = campo,
                    ToolTipText = campo.Descricao,
                    Checked = estaNoGrid(campo.Propriedade)
                });
            }

            MarcarSecaoSeTodosMarcados(noGrupo);
            arvore.Nodes.Add(noGrupo);
        }

        arvore.ExpandAll();
        arvore.Nodes[0].EnsureVisible();
    }

    /// <summary>
    /// Trata o nó que o usuário acabou de marcar ou desmarcar: um indicador atualiza a marca da seção;
    /// uma seção aplica a mesma marca a todos os seus indicadores.
    /// </summary>
    /// <param name="no">Nó alterado.</param>
    /// <param name="aplicar">Exibe (verdadeiro) ou esconde a coluna de cada indicador afetado.</param>
    public static void AplicarMarcacao(TreeNode no, Action<ColunaTicker, bool> aplicar)
    {
        if (no.Tag is ColunaTicker campo)
        {
            aplicar(campo, no.Checked);

            if (no.Parent is not null)
                MarcarSecaoSeTodosMarcados(no.Parent);
            return;
        }

        foreach (TreeNode filho in no.Nodes)
        {
            filho.Checked = no.Checked;
            if (filho.Tag is ColunaTicker campoFilho)
                aplicar(campoFilho, no.Checked);
        }
    }

    /// <summary>O nó da seção fica marcado só se todos os seus indicadores estiverem marcados.</summary>
    private static void MarcarSecaoSeTodosMarcados(TreeNode secao) =>
        secao.Checked = secao.Nodes.Cast<TreeNode>().All(n => n.Checked);
}
