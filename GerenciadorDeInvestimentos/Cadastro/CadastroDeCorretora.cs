using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Cadastro;

/// <summary>
/// O que aconteceu ao tentar adicionar ou renomear um item de cadastro (uma corretora ou um tipo de ativo).
/// </summary>
public enum ResultadoCadastro
{
    /// <summary>O item foi gravado.</summary>
    Gravado,

    /// <summary>O nome está em branco: nada foi gravado.</summary>
    NomeVazio,

    /// <summary>Outro item, oculto ou não, já tem o nome: nada foi gravado.</summary>
    NomeRepetido,

    /// <summary>O item a renomear não existe mais: nada foi gravado.</summary>
    NaoEncontrado,

    /// <summary>Alguma nota usa o Custo, então a natureza dele não pode mudar: nada foi gravado.</summary>
    NaturezaEmUso
}

/// <summary>
/// Consulta e grava as corretoras.
/// </summary>
public static class CadastroDeCorretora
{
    /// <summary>
    /// Lista as corretoras em ordem alfabética.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="incluirOcultas">Verdadeiro para trazer também as ocultas.</param>
    /// <returns>As corretoras; lista vazia se não houver nenhuma.</returns>
    public static List<Corretora_Model> Listar(GerenciadorDeInvestimentos_DBContext contexto, bool incluirOcultas) =>
        contexto.Corretora_Model
            .Where(c => incluirOcultas || !c.Oculta)
            .AsEnumerable()
            .OrderBy(c => c.Nome, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

    /// <summary>
    /// Procura a corretora com um nome, ignorando maiúsculas e espaços nas pontas. Inclui as ocultas.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nome">Nome procurado.</param>
    /// <param name="ignorarId">Id de uma corretora a desconsiderar (a que está sendo renomeada); 0 para nenhuma.</param>
    /// <returns>A corretora, ou <c>null</c> se nenhuma tiver o nome.</returns>
    public static Corretora_Model? BuscarPorNome(
        GerenciadorDeInvestimentos_DBContext contexto, string nome, int ignorarId = 0)
    {
        var procurado = (nome ?? string.Empty).Trim();

        // Comparação em memória: o upper() do SQLite não trata letras acentuadas.
        return contexto.Corretora_Model
            .AsEnumerable()
            .FirstOrDefault(c => c.Id != ignorarId
                && string.Equals(c.Nome, procurado, StringComparison.CurrentCultureIgnoreCase));
    }

    /// <summary>
    /// Cadastra uma corretora visível.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nome">Nome; os espaços nas pontas são descartados.</param>
    /// <returns>Se foi gravada ou por que foi recusada.</returns>
    public static ResultadoCadastro Adicionar(GerenciadorDeInvestimentos_DBContext contexto, string nome)
    {
        var limpo = (nome ?? string.Empty).Trim();

        if (limpo.Length == 0)
            return ResultadoCadastro.NomeVazio;

        if (BuscarPorNome(contexto, limpo) is not null)
            return ResultadoCadastro.NomeRepetido;

        contexto.Corretora_Model.Add(new Corretora_Model { Nome = limpo });
        contexto.SaveChanges();
        return ResultadoCadastro.Gravado;
    }

    /// <summary>
    /// Troca o nome de uma corretora, mantendo se ela está oculta.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id da corretora.</param>
    /// <param name="nome">Novo nome; os espaços nas pontas são descartados.</param>
    /// <returns>Se foi gravada ou por que foi recusada.</returns>
    public static ResultadoCadastro Renomear(GerenciadorDeInvestimentos_DBContext contexto, int id, string nome)
    {
        var limpo = (nome ?? string.Empty).Trim();

        if (limpo.Length == 0)
            return ResultadoCadastro.NomeVazio;

        var corretora = contexto.Corretora_Model.Find(id);
        if (corretora is null)
            return ResultadoCadastro.NaoEncontrado;

        if (BuscarPorNome(contexto, limpo, ignorarId: id) is not null)
            return ResultadoCadastro.NomeRepetido;

        corretora.Nome = limpo;
        contexto.SaveChanges();
        return ResultadoCadastro.Gravado;
    }

    /// <summary>
    /// Oculta ou reexibe uma corretora. Não faz nada se ela não existir.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id da corretora.</param>
    /// <param name="oculta">Verdadeiro para ocultar, falso para reexibir.</param>
    public static void DefinirOculta(GerenciadorDeInvestimentos_DBContext contexto, int id, bool oculta)
    {
        var corretora = contexto.Corretora_Model.Find(id);
        if (corretora is null)
            return;

        corretora.Oculta = oculta;
        contexto.SaveChanges();
    }

    /// <summary>
    /// Apaga uma corretora de vez. Não faz nada se ela não existir.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id da corretora.</param>
    /// <returns>Falso se alguma nota de corretagem usa a corretora e por isso nada foi apagado; senão, verdadeiro.</returns>
    public static bool Excluir(GerenciadorDeInvestimentos_DBContext contexto, int id)
    {
        var corretora = contexto.Corretora_Model.Find(id);
        if (corretora is null)
            return true;

        if (ContarNotas(contexto, id) > 0)
            return false;

        contexto.Corretora_Model.Remove(corretora);
        contexto.SaveChanges();
        return true;
    }

    /// <summary>
    /// Quantas notas de corretagem a corretora tem.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id da corretora.</param>
    /// <returns>A quantidade de notas.</returns>
    public static int ContarNotas(GerenciadorDeInvestimentos_DBContext contexto, int id) =>
        contexto.NotaCorretagem_Model.Count(n => n.CorretoraId == id);
}
