using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Cadastro;

/// <summary>
/// O que aconteceu ao tentar recomendar um ticker.
/// </summary>
public enum ResultadoRecomendacao
{
    /// <summary>O ticker passou a ser recomendado.</summary>
    Criado,

    /// <summary>O ticker já era recomendado: só a data de atualização foi renovada. O usuário deve ser avisado.</summary>
    JaRecomendado,

    /// <summary>O código não existe em <see cref="Ticker_Model"/>: nada foi gravado.</summary>
    TickerInexistente,

    /// <summary>O ticker existe, mas não é do tipo exigido (ex.: um FII na aba de ações): nada foi gravado.</summary>
    TipoNaoAceito
}

/// <summary>
/// Grava os tickers que o usuário marca como recomendados.
/// </summary>
public static class CadastroDeRecomendado
{
    /// <summary>
    /// Recomenda um ticker. Se ele ainda não é recomendado, cria o registro; se já é, apenas atualiza
    /// <see cref="Recomendado_Model.AtualizadoEm"/>, mantendo <see cref="Recomendado_Model.CriadoEm"/>.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="codigo">Código do ticker (ex.: PETR4), sem diferenciar maiúsculas de minúsculas.</param>
    /// <param name="agora">Data e hora a gravar; <c>null</c> usa o relógio do sistema (parâmetro para testes).</param>
    /// <param name="tipoExigido">Aceita só tickers deste tipo; <c>null</c> aceita qualquer um.</param>
    /// <returns>Se foi criado, se já era recomendado ou por que foi recusado.</returns>
    public static ResultadoRecomendacao Recomendar(
        GerenciadorDeInvestimentos_DBContext contexto, string codigo, DateTime? agora = null, int? tipoExigido = null) =>
        Recomendar(contexto, codigo, tipoExigido is null ? null : [tipoExigido.Value], agora);

    /// <summary>
    /// Recomenda um ticker aceitando mais de um tipo de ativo; as demais regras são as de
    /// <see cref="Recomendar(GerenciadorDeInvestimentos_DBContext, string, DateTime?, int?)"/>.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="codigo">Código do ticker (ex.: PETR4), sem diferenciar maiúsculas de minúsculas.</param>
    /// <param name="tiposAceitos">Aceita só tickers destes tipos; <c>null</c> aceita qualquer um.</param>
    /// <param name="agora">Data e hora a gravar; <c>null</c> usa o relógio do sistema (parâmetro para testes).</param>
    /// <returns>Se foi criado, se já era recomendado ou por que foi recusado.</returns>
    public static ResultadoRecomendacao Recomendar(
        GerenciadorDeInvestimentos_DBContext contexto, string codigo, IReadOnlyCollection<int>? tiposAceitos, DateTime? agora = null)
    {
        var procurado = (codigo ?? string.Empty).Trim().ToUpperInvariant();
        var ticker = contexto.Ticker_Model.FirstOrDefault(t => t.Ticker.ToUpper() == procurado);

        if (ticker is null)
            return ResultadoRecomendacao.TickerInexistente;

        if (tiposAceitos is not null && !tiposAceitos.Contains(ticker.TipoAtivoId))
            return ResultadoRecomendacao.TipoNaoAceito;

        var momento = agora ?? DateTime.Now;
        var existente = contexto.Recomendado_Model.FirstOrDefault(r => r.TickerId == ticker.Id);

        if (existente is null)
        {
            contexto.Recomendado_Model.Add(new Recomendado_Model
            {
                TickerId = ticker.Id,
                CriadoEm = momento,
                AtualizadoEm = momento
            });
            contexto.SaveChanges();
            return ResultadoRecomendacao.Criado;
        }

        existente.AtualizadoEm = momento;
        contexto.SaveChanges();
        return ResultadoRecomendacao.JaRecomendado;
    }

    /// <summary>Remove a recomendação de um ticker, se houver.</summary>
    public static void Remover(GerenciadorDeInvestimentos_DBContext contexto, int tickerId)
    {
        contexto.Recomendado_Model.RemoveRange(contexto.Recomendado_Model.Where(r => r.TickerId == tickerId));
        contexto.SaveChanges();
    }

    /// <summary>Remove todas as recomendações de um tipo de ativo, mantendo as dos demais.</summary>
    public static void Limpar(GerenciadorDeInvestimentos_DBContext contexto, int tipo) => Limpar(contexto, [tipo]);

    /// <summary>Remove todas as recomendações dos tipos informados, mantendo as dos demais.</summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="tipos">Ids dos tipos de ativo.</param>
    public static void Limpar(GerenciadorDeInvestimentos_DBContext contexto, IReadOnlyCollection<int> tipos)
    {
        var ids = tipos.ToArray();
        contexto.Recomendado_Model.RemoveRange(contexto.Recomendado_Model.Where(r => ids.Contains(r.Ticker.TipoAtivoId)));
        contexto.SaveChanges();
    }
}
