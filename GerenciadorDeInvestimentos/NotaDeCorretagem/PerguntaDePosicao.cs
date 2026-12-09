namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// O que o usuário decidiu sobre atualizar "Minha posição".
/// </summary>
public enum DecisaoDePosicao
{
    /// <summary>Gravar a nota e atualizar a posição.</summary>
    Aplicar,

    /// <summary>Gravar a nota sem mexer na posição.</summary>
    NaoAplicar,

    /// <summary>Não fazer nada.</summary>
    Cancelar
}

/// <summary>
/// Mostra ao usuário o efeito de uma nota em "Minha posição" e pergunta se deve ser lançado.
/// </summary>
public static class PerguntaDePosicao
{
    /// <summary>
    /// Mostra o que o plano muda e pergunta. Se o plano não muda nada, não pergunta. Se tem erros, explica e só
    /// oferece seguir sem atualizar a posição.
    /// </summary>
    /// <param name="dono">Janela dona da pergunta.</param>
    /// <param name="plano">O plano calculado.</param>
    /// <param name="pergunta">A pergunta, como "Atualizar Minha posição?".</param>
    /// <param name="aoNaoAplicar">O que acontece se o usuário disser "Não", como "A nota será gravada sem atualizar a posição."</param>
    /// <returns>A decisão do usuário.</returns>
    public static DecisaoDePosicao Perguntar(IWin32Window dono, PlanoDePosicao plano, string pergunta, string aoNaoAplicar)
    {
        if (!plano.TemEfeito)
            return DecisaoDePosicao.NaoAplicar;

        if (plano.Erros.Count > 0)
        {
            var seguir = MessageBox.Show(dono,
                "Não dá para atualizar Minha posição:\n" + string.Join("\n", plano.Erros) + $"\n\n{aoNaoAplicar} Continuar?",
                "Minha posição", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            return seguir == DialogResult.Yes ? DecisaoDePosicao.NaoAplicar : DecisaoDePosicao.Cancelar;
        }

        var resposta = MessageBox.Show(dono,
            pergunta + "\n\n" + string.Join("\n", plano.Efeitos) + $"\n\n(Não: {aoNaoAplicar})",
            "Minha posição", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        return resposta switch
        {
            DialogResult.Yes => DecisaoDePosicao.Aplicar,
            DialogResult.No => DecisaoDePosicao.NaoAplicar,
            _ => DecisaoDePosicao.Cancelar
        };
    }
}
