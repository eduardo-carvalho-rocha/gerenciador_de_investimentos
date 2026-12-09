using System.Diagnostics;

namespace GerenciadorDeInvestimentos.Exportacao;

/// <summary>
/// A conversa com o usuário em toda exportação para o Excel: escolher o arquivo, gravar e avisar o resultado.
/// </summary>
public static class DialogoDeExportacao
{
    /// <summary>
    /// Pede o arquivo de destino (janela "Salvar como"), grava com <paramref name="gravar"/> e avisa o resultado.
    /// Dando certo, pergunta se o arquivo deve ser aberto.
    /// </summary>
    /// <param name="origem">Controle de onde a exportação foi pedida.</param>
    /// <param name="nomeBase">Início do nome sugerido para o arquivo (a data de hoje é acrescentada).</param>
    /// <param name="gravar">Cria o arquivo no caminho escolhido.</param>
    public static void Exportar(Control origem, string nomeBase, Action<string> gravar)
    {
        using var dialogo = new SaveFileDialog
        {
            Title = "Exportar Excel",
            Filter = "Pasta de trabalho do Excel (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = $"{nomeBase}_{DateTime.Now:yyyy-MM-dd}.xlsx"
        };

        var janela = origem.FindForm()!;
        if (dialogo.ShowDialog(janela) != DialogResult.OK)
            return;

        var erro = Gravar(janela, dialogo.FileName, gravar);
        if (erro is not null)
        {
            MessageBox.Show(janela, erro, "Exportar Excel", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var resposta = MessageBox.Show(janela,
            $"Arquivo exportado com sucesso:\n{dialogo.FileName}\n\nDeseja abrir o arquivo?",
            "Exportar Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (resposta == DialogResult.Yes)
            Abrir(janela, dialogo.FileName);
    }

    /// <summary>
    /// Abre o arquivo no programa que o Windows usa para .xlsx (o Excel, quando é o padrão), avisando o usuário se
    /// não for possível.
    /// </summary>
    /// <param name="janela">Janela dona da mensagem de erro.</param>
    /// <param name="caminho">Arquivo já gravado.</param>
    private static void Abrir(Form janela, string caminho)
    {
        try
        {
            using var processo = Process.Start(new ProcessStartInfo(caminho) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(janela, $"O arquivo foi exportado, mas não pôde ser aberto: {ex.Message}",
                "Exportar Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>
    /// Grava o arquivo, mostrando o cursor de espera enquanto isso.
    /// Qualquer falha (arquivo aberto no Excel, pasta sem permissão, disco cheio...) é devolvida como mensagem.
    /// </summary>
    /// <param name="janela">Janela que mostra o cursor de espera.</param>
    /// <param name="caminho">Arquivo a criar.</param>
    /// <param name="gravar">Cria o arquivo no caminho.</param>
    /// <returns><c>null</c> se gravou; do contrário, a mensagem de erro para o usuário.</returns>
    private static string? Gravar(Form janela, string caminho, Action<string> gravar)
    {
        var cursorAnterior = janela.Cursor;
        try
        {
            janela.Cursor = Cursors.WaitCursor;
            gravar(caminho);
            return null;
        }
        catch (Exception ex)
        {
            return $"Não foi possível exportar para o Excel (o arquivo pode estar aberto em outro programa): {ex.Message}";
        }
        finally
        {
            janela.Cursor = cursorAnterior;
        }
    }
}
