using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.NotaDeCorretagem;

/// <summary>
/// Uma linha da lista de notas de corretagem.
/// </summary>
/// <param name="Id">Id da nota.</param>
/// <param name="AtualizadoEm">Data e hora da última alteração.</param>
/// <param name="Data">Data da operação.</param>
/// <param name="Corretora">Nome da corretora.</param>
/// <param name="TotalComprado">Soma das compras (valor unitário vezes quantidade), sem os Custos.</param>
/// <param name="TotalVendido">Soma das vendas (valor unitário vezes quantidade), sem os Custos.</param>
public sealed record LinhaDeNota(
    int Id, DateTime AtualizadoEm, DateTime Data, string Corretora, decimal TotalComprado, decimal TotalVendido);

/// <summary>
/// Consulta e grava as notas de corretagem.
/// </summary>
public static class CadastroDeNotaCorretagem
{
    /// <summary>
    /// Lista as notas, da mais recente para a mais antiga.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="corretoraId">Id da corretora a mostrar; <c>null</c> para todas.</param>
    /// <returns>As linhas da lista; vazia se não houver nota.</returns>
    public static List<LinhaDeNota> Listar(GerenciadorDeInvestimentos_DBContext contexto, int? corretoraId)
    {
        var notas = contexto.NotaCorretagem_Model
            .AsNoTracking()
            .Include(n => n.Corretora)
            .Include(n => n.Itens)
            .Where(n => corretoraId == null || n.CorretoraId == corretoraId)
            .ToList();

        return notas
            .OrderByDescending(n => n.Data).ThenByDescending(n => n.DataModificacao)
            .Select(n => new LinhaDeNota(
                n.Id, n.DataModificacao, n.Data, n.Corretora?.Nome ?? string.Empty,
                n.Itens.Where(i => i.TipoOperacao == TipoOperacaoItem.Compra).Sum(i => i.Total),
                n.Itens.Where(i => i.TipoOperacao == TipoOperacaoItem.Venda).Sum(i => i.Total)))
            .ToList();
    }

    /// <summary>
    /// Lê uma nota com tudo que é dela, para ser editada: o contexto passa a acompanhar as mudanças.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados; deve continuar aberto até a nota ser gravada ou descartada.</param>
    /// <param name="id">Id da nota.</param>
    /// <returns>A nota, ou <c>null</c> se não existir.</returns>
    public static NotaCorretagem_Model? Obter(GerenciadorDeInvestimentos_DBContext contexto, int id) =>
        contexto.NotaCorretagem_Model
            .Include(n => n.Corretora)
            .Include(n => n.Itens).ThenInclude(i => i.Ticker).ThenInclude(t => t!.TipoAtivo)
            .Include(n => n.Custos).ThenInclude(c => c.CustoComum)
            .Include(n => n.Custos).ThenInclude(c => c.Rateios)
            .AsSplitQuery()
            .FirstOrDefault(n => n.Id == id);

    /// <summary>
    /// Cria uma nota nova, ainda sem gravar, com uma linha para cada Custo visível, todas com valor zero e Rateio.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados; a nota é adicionada a ele.</param>
    /// <param name="data">Data da operação (o horário é descartado).</param>
    /// <param name="corretoraId">Id da corretora.</param>
    /// <param name="numero">Número da nota; em branco vira <c>null</c>.</param>
    /// <returns>A nota, que só vai para o banco em <see cref="Gravar"/>.</returns>
    public static NotaCorretagem_Model NovaNota(
        GerenciadorDeInvestimentos_DBContext contexto, DateTime data, int corretoraId, string? numero)
    {
        var agora = DateTime.Now;
        var nota = new NotaCorretagem_Model
        {
            DataCriacao = agora,
            DataModificacao = agora,
            Data = data.Date,
            CorretoraId = corretoraId,
            NumeroCorretagem = LimparNumero(numero)
        };

        // Os Custos entram acompanhados pelo contexto: assim a nota os referencia sem que o EF tente gravá-los de novo.
        var visiveis = contexto.NotaCorretagem_CustoComum_Model.Where(c => !c.Oculto).AsEnumerable()
            .OrderBy(c => c.Nome, StringComparer.CurrentCultureIgnoreCase);

        foreach (var custo in visiveis)
        {
            nota.Custos.Add(new NotaCorretagem_CustoComum_Detalhe_Model
            {
                DataCriacao = agora,
                CustoComum = custo,
                CustoComumId = custo.Id,
                RateioProporcional = true
            });
        }

        contexto.NotaCorretagem_Model.Add(nota);
        return nota;
    }

    /// <summary>
    /// Acrescenta um Item à nota, ainda sem gravar, e refaz o Rateio.
    /// </summary>
    /// <param name="nota">A nota, com os Custos carregados.</param>
    /// <param name="tickerId">Id do Ticker comprado ou vendido.</param>
    /// <param name="operacao">Compra ou venda.</param>
    /// <param name="valorUnitario">Valor de cada unidade, em reais.</param>
    /// <param name="quantidade">Quantidade.</param>
    /// <returns>O Item criado.</returns>
    public static NotaCorretagem_Item_Model AdicionarItem(
        NotaCorretagem_Model nota, int tickerId, TipoOperacaoItem operacao, decimal valorUnitario, decimal quantidade)
    {
        var item = new NotaCorretagem_Item_Model
        {
            TickerId = tickerId,
            TipoOperacao = operacao,
            ValorUnitario = valorUnitario,
            Quantidade = quantidade
        };

        nota.Itens.Add(item);
        RateioDaNota.Recalcular(nota);
        return item;
    }

    /// <summary>
    /// Diz se já existe outra nota da mesma corretora, na mesma data e com o mesmo número. Sem número, nunca repete.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nota">A nota que vai ser gravada.</param>
    /// <returns>Verdadeiro se há outra nota com o mesmo número.</returns>
    public static bool NumeroRepetido(GerenciadorDeInvestimentos_DBContext contexto, NotaCorretagem_Model nota)
    {
        var numero = LimparNumero(nota.NumeroCorretagem);
        if (numero is null)
            return false;

        var data = nota.Data.Date;
        return contexto.NotaCorretagem_Model.AsNoTracking().Any(n =>
            n.Id != nota.Id && n.CorretoraId == nota.CorretoraId && n.Data == data
            && n.NumeroCorretagem == numero);
    }

    /// <summary>
    /// Grava a nota: refaz o Rateio, atualiza a data de modificação e salva. Se houver plano, a posição é
    /// atualizada na mesma gravação.
    /// </summary>
    /// <param name="contexto">Contexto que acompanha a nota.</param>
    /// <param name="nota">A nota a gravar.</param>
    /// <param name="plano">O que lançar em "Minha posição"; <c>null</c> para não mexer nela.</param>
    public static void Gravar(
        GerenciadorDeInvestimentos_DBContext contexto, NotaCorretagem_Model nota, PlanoDePosicao? plano = null)
    {
        nota.Data = nota.Data.Date;
        nota.NumeroCorretagem = LimparNumero(nota.NumeroCorretagem);
        RateioDaNota.Recalcular(nota);
        nota.DataModificacao = DateTime.Now;
        plano?.Aplicar(contexto);
        contexto.SaveChanges();
    }

    /// <summary>
    /// Apaga a nota com os Itens, os Custos e o Rateio. Se houver plano, o efeito da nota é desfeito em
    /// "Minha posição" na mesma gravação.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id da nota.</param>
    /// <param name="plano">O que desfazer em "Minha posição"; <c>null</c> para não mexer nela.</param>
    public static void Excluir(GerenciadorDeInvestimentos_DBContext contexto, int id, PlanoDePosicao? plano = null)
    {
        var nota = contexto.NotaCorretagem_Model.Find(id);
        if (nota is null)
            return;

        plano?.Aplicar(contexto);

        contexto.NotaCorretagem_Model.Remove(nota);
        contexto.SaveChanges();
    }

    /// <summary>
    /// Tira os espaços do número e trata o em branco como ausente.
    /// </summary>
    /// <param name="numero">Número digitado.</param>
    /// <returns>O número sem espaços nas pontas, ou <c>null</c> se estiver vazio.</returns>
    private static string? LimparNumero(string? numero) =>
        string.IsNullOrWhiteSpace(numero) ? null : numero.Trim();
}
