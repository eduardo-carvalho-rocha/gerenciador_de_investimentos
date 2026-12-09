using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.MinhaPosicao;

/// <summary>
/// Leitura e gravação das posições da carteira no banco. Falhas são propagadas ao chamador.
/// </summary>
internal static class CadastroDePosicao
{
    /// <summary>
    /// Lê as posições da carteira.
    /// </summary>
    /// <returns>Uma linha por posição, com o ticker e o tipo de ativo; lista vazia se não houver nenhuma.</returns>
    public static List<LinhaDePosicao> Listar()
    {
        using var context = new GerenciadorDeInvestimentos_DBContext();

        return context.PosicaoAtual_Model.AsNoTracking()
            .Include(p => p.Ticker!.TipoAtivo)
            .ToList()
            .Select(p => new LinhaDePosicao(p))
            .ToList();
    }

    /// <summary>
    /// Procura o ticker cadastrado com um código, para ligar a posição a ele.
    /// </summary>
    /// <param name="codigo">Código sem espaços e em maiúsculas.</param>
    /// <returns>O ticker com o tipo de ativo, ou <c>null</c> se não estiver cadastrado.</returns>
    public static Ticker_Model? BuscarTicker(string codigo)
    {
        using var context = new GerenciadorDeInvestimentos_DBContext();

        return context.Ticker_Model.AsNoTracking()
            .Include(t => t.TipoAtivo)
            .FirstOrDefault(t => t.Ticker.ToUpper() == codigo);
    }

    public static void Excluir(PosicaoAtual_Model item)
    {
        using var context = new GerenciadorDeInvestimentos_DBContext();
        var itemSelecionado = context.PosicaoAtual_Model.Where(id => id.Id == item.Id).First();
        context.Remove(itemSelecionado);
        context.SaveChanges();
    }

    /// <summary>
    /// Troca o preço médio e a quantidade de uma posição e renova a data de atualização.
    /// </summary>
    /// <param name="id">Id da posição.</param>
    /// <param name="precoMedio">Novo preço médio.</param>
    /// <param name="qtd">Nova quantidade.</param>
    /// <returns>Verdadeiro se gravou; falso se a posição não existe mais.</returns>
    public static bool Atualizar(int id, decimal precoMedio, decimal qtd)
    {
        using var context = new GerenciadorDeInvestimentos_DBContext();

        var registro = context.PosicaoAtual_Model.FirstOrDefault(p => p.Id == id);
        if (registro is null)
            return false;

        registro.PrecoMedio = precoMedio;
        registro.Qtd = qtd;
        registro.DtCadastro = DateTime.Now;
        context.SaveChanges();
        return true;
    }

    /// <summary>
    /// Cadastra a posição do ticker ou, se ele já tiver uma, atualiza preço médio, quantidade e data.
    /// </summary>
    /// <param name="tickerId">Id de um ticker cadastrado.</param>
    /// <param name="precoMedio">Preço médio de compra.</param>
    /// <param name="qtd">Quantidade em carteira.</param>
    public static void Gravar(int tickerId, decimal precoMedio, int qtd)
    {
        using var context = new GerenciadorDeInvestimentos_DBContext();

        var registro = context.PosicaoAtual_Model.FirstOrDefault(p => p.TickerId == tickerId);
        if (registro is null)
        {
            registro = new PosicaoAtual_Model { TickerId = tickerId };
            context.PosicaoAtual_Model.Add(registro);
        }

        registro.PrecoMedio = precoMedio;
        registro.Qtd = qtd;
        registro.DtCadastro = DateTime.Now;
        context.SaveChanges();
    }
}
