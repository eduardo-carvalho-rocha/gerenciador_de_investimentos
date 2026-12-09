using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Cadastro;

/// <summary>
/// O que aconteceu ao tentar excluir um Custo da nota de corretagem.
/// </summary>
public enum ResultadoExclusaoCusto
{
    /// <summary>O Custo foi apagado.</summary>
    Excluido,

    /// <summary>O Custo não existe mais: nada foi feito.</summary>
    NaoEncontrado,

    /// <summary>Alguma nota usa o Custo: nada foi feito.</summary>
    EmUso
}

/// <summary>
/// Consulta e grava os Custos que aparecem nas notas de corretagem.
/// </summary>
public static class CadastroDeCusto
{
    /// <summary>
    /// Tamanho máximo do nome de um Custo.
    /// </summary>
    public const int TamanhoMaximoDoNome = 50;

    /// <summary>
    /// Lista os Custos em ordem alfabética.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="incluirOcultos">Verdadeiro para trazer também os ocultos.</param>
    /// <returns>Os Custos; lista vazia se não houver nenhum.</returns>
    public static List<NotaCorretagem_CustoComum_Model> Listar(
        GerenciadorDeInvestimentos_DBContext contexto, bool incluirOcultos) =>
        contexto.NotaCorretagem_CustoComum_Model
            .AsNoTracking()
            .Where(c => incluirOcultos || !c.Oculto)
            .AsEnumerable()
            .OrderBy(c => c.Nome, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

    /// <summary>
    /// Procura o Custo com um nome, ignorando maiúsculas e espaços nas pontas. Inclui os ocultos.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nome">Nome procurado.</param>
    /// <param name="ignorarId">Id de um Custo a desconsiderar (o que está sendo renomeado); -1 para nenhum.</param>
    /// <returns>O Custo, ou <c>null</c> se nenhum tiver o nome.</returns>
    public static NotaCorretagem_CustoComum_Model? BuscarPorNome(
        GerenciadorDeInvestimentos_DBContext contexto, string nome, int ignorarId = -1)
    {
        var procurado = (nome ?? string.Empty).Trim();

        // Comparação em memória: o upper() do SQLite não trata letras acentuadas.
        return contexto.NotaCorretagem_CustoComum_Model
            .AsNoTracking()
            .AsEnumerable()
            .FirstOrDefault(c => c.Id != ignorarId
                && string.Equals(c.Nome, procurado, StringComparison.CurrentCultureIgnoreCase));
    }

    /// <summary>
    /// Cadastra um Custo visível.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nome">Nome; os espaços nas pontas são descartados e o que passa de 50 caracteres é recusado.</param>
    /// <param name="tipoOperacao">Se a corretora cobra (Débito) ou devolve (Crédito) o valor.</param>
    /// <returns>Se foi gravado ou por que foi recusado.</returns>
    public static ResultadoCadastro Adicionar(
        GerenciadorDeInvestimentos_DBContext contexto, string nome, TipoOperacaoCusto tipoOperacao)
    {
        var limpo = (nome ?? string.Empty).Trim();

        if (limpo.Length == 0 || limpo.Length > TamanhoMaximoDoNome)
            return ResultadoCadastro.NomeVazio;

        if (BuscarPorNome(contexto, limpo) is not null)
            return ResultadoCadastro.NomeRepetido;

        contexto.NotaCorretagem_CustoComum_Model.Add(new NotaCorretagem_CustoComum_Model
        {
            Nome = limpo,
            TipoOperacao = tipoOperacao
        });
        contexto.SaveChanges();
        return ResultadoCadastro.Gravado;
    }

    /// <summary>
    /// Troca o nome e a natureza de um Custo, mantendo se ele está oculto. A natureza só muda se nenhuma nota usa o Custo.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do Custo.</param>
    /// <param name="nome">Novo nome; os espaços nas pontas são descartados.</param>
    /// <param name="tipoOperacao">Nova natureza.</param>
    /// <returns>Se foi gravado ou por que foi recusado.</returns>
    public static ResultadoCadastro Atualizar(
        GerenciadorDeInvestimentos_DBContext contexto, int id, string nome, TipoOperacaoCusto tipoOperacao)
    {
        var limpo = (nome ?? string.Empty).Trim();

        if (limpo.Length == 0 || limpo.Length > TamanhoMaximoDoNome)
            return ResultadoCadastro.NomeVazio;

        var custo = contexto.NotaCorretagem_CustoComum_Model.Find(id);
        if (custo is null)
            return ResultadoCadastro.NaoEncontrado;

        if (BuscarPorNome(contexto, limpo, ignorarId: id) is not null)
            return ResultadoCadastro.NomeRepetido;

        if (custo.TipoOperacao != tipoOperacao && ContarUso(contexto, id) > 0)
            return ResultadoCadastro.NaturezaEmUso;

        custo.Nome = limpo;
        custo.TipoOperacao = tipoOperacao;
        contexto.SaveChanges();
        return ResultadoCadastro.Gravado;
    }

    /// <summary>
    /// Oculta ou reexibe um Custo. Não faz nada se ele não existir.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do Custo.</param>
    /// <param name="oculto">Verdadeiro para ocultar, falso para reexibir.</param>
    public static void DefinirOculto(GerenciadorDeInvestimentos_DBContext contexto, int id, bool oculto)
    {
        var custo = contexto.NotaCorretagem_CustoComum_Model.Find(id);
        if (custo is null)
            return;

        custo.Oculto = oculto;
        contexto.SaveChanges();
    }

    /// <summary>
    /// Quantas notas têm uma linha do Custo.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do Custo.</param>
    /// <returns>A quantidade de notas que usam o Custo.</returns>
    public static int ContarUso(GerenciadorDeInvestimentos_DBContext contexto, int id) =>
        contexto.NotaCorretagem_CustoComum_Detalhe_Model.Count(d => d.CustoComumId == id);

    /// <summary>
    /// Apaga um Custo que nenhuma nota usa.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do Custo.</param>
    /// <returns>Se foi apagado ou por que foi recusado.</returns>
    public static ResultadoExclusaoCusto Excluir(GerenciadorDeInvestimentos_DBContext contexto, int id)
    {
        var custo = contexto.NotaCorretagem_CustoComum_Model.Find(id);
        if (custo is null)
            return ResultadoExclusaoCusto.NaoEncontrado;

        if (ContarUso(contexto, id) > 0)
            return ResultadoExclusaoCusto.EmUso;

        contexto.NotaCorretagem_CustoComum_Model.Remove(custo);
        contexto.SaveChanges();
        return ResultadoExclusaoCusto.Excluido;
    }
}
