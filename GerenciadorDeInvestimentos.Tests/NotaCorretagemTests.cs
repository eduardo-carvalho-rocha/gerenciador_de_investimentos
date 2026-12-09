using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.NotaDeCorretagem;

namespace GerenciadorDeInvestimentos.Tests;

/// <summary>
/// Notas de corretagem: o Rateio dos Custos, o cadastro de Custos e a gravação das notas.
/// </summary>
public sealed class NotaCorretagemTests : IDisposable
{
    // O banco em memória existe enquanto a conexão estiver aberta.
    private readonly SqliteConnection _conexao;

    /// <summary>
    /// Abre o banco em memória e aplica as migrations.
    /// </summary>
    public NotaCorretagemTests()
    {
        SQLitePCL.Batteries.Init();
        _conexao = new SqliteConnection("Data Source=:memory:");
        _conexao.Open();
        using var contexto = NovoContexto();
        contexto.Database.Migrate();
    }

    /// <summary>
    /// Descarta o banco.
    /// </summary>
    public void Dispose() => _conexao.Dispose();

    /// <summary>
    /// Cria um contexto sobre o banco em memória.
    /// </summary>
    /// <returns>Um contexto novo.</returns>
    private GerenciadorDeInvestimentos_DBContext NovoContexto() =>
        new(new DbContextOptionsBuilder<GerenciadorDeInvestimentos_DBContext>().UseSqlite(_conexao).Options);

    /// <summary>
    /// Grava uma corretora e um ticker e devolve os ids.
    /// </summary>
    /// <param name="codigo">Código do ticker.</param>
    /// <returns>Os ids da corretora e do ticker.</returns>
    private (int Corretora, int Ticker) Preparar(string codigo = "PETR4")
    {
        using var contexto = NovoContexto();
        var corretora = contexto.Corretora_Model.First();
        var ticker = new Ticker_Model { Ticker = codigo, Empresa = codigo, Tipo_Setor = "", Fonte = FonteTicker.Manual };
        contexto.Ticker_Model.Add(ticker);
        contexto.SaveChanges();
        return (corretora.Id, ticker.Id);
    }

    /// <summary>
    /// Cria os itens de rateio de um teste.
    /// </summary>
    /// <param name="volumes">Volume de cada item.</param>
    /// <returns>Itens automáticos com esses volumes.</returns>
    private static List<ItemDoRateio> Automaticos(params decimal[] volumes) =>
        volumes.Select(v => new ItemDoRateio(v, false, 0)).ToList();

    /// <summary>
    /// A divisão automática é proporcional ao volume e a soma fecha com o total, com os centavos no maior item.
    /// </summary>
    [Fact]
    public void RateioAutomaticoEhProporcionalEFechaComOTotal()
    {
        var resultado = RateioDeCustos.Ratear(10m, Automaticos(100m, 100m, 100m));

        Assert.Equal(10m, resultado.Partes.Sum(p => p.Monetario));
        Assert.Equal([3.34m, 3.33m, 3.33m], resultado.Partes.Select(p => p.Monetario));
        Assert.False(resultado.Excedeu);
        Assert.Equal(0m, resultado.Falta);

        var proporcional = RateioDeCustos.Ratear(10m, Automaticos(300m, 100m));
        Assert.Equal([7.5m, 2.5m], proporcional.Partes.Select(p => p.Monetario));
        Assert.Equal([75m, 25m], proporcional.Partes.Select(p => p.Percentual));
    }

    /// <summary>
    /// O item fixado à mão mantém o valor, e o resto é dividido entre os automáticos.
    /// </summary>
    [Fact]
    public void ItemManualFicaComOValorEOutrosDividemOResto()
    {
        var resultado = RateioDeCustos.Ratear(10m, [
            new ItemDoRateio(100m, true, 4m),
            new ItemDoRateio(300m, false, 0),
            new ItemDoRateio(100m, false, 0)]);

        Assert.Equal([4m, 4.5m, 1.5m], resultado.Partes.Select(p => p.Monetario));
        Assert.Equal(40m, resultado.Partes[0].Percentual);
        Assert.False(resultado.Excedeu);
    }

    /// <summary>
    /// Valores fixados acima do total são sinalizados; abaixo do total, com todos manuais, sobra o que falta.
    /// </summary>
    [Fact]
    public void SinalizaExcessoEFalta()
    {
        var acima = RateioDeCustos.Ratear(10m, [new ItemDoRateio(1, true, 7m), new ItemDoRateio(1, true, 5m)]);
        Assert.True(acima.Excedeu);

        var abaixo = RateioDeCustos.Ratear(10m, [new ItemDoRateio(1, true, 3m), new ItemDoRateio(1, true, 5m)]);
        Assert.False(abaixo.Excedeu);
        Assert.Equal(2m, abaixo.Falta);

        var vazio = RateioDeCustos.Ratear(10m, []);
        Assert.Empty(vazio.Partes);
    }

    /// <summary>
    /// Itens sem volume dividem o custo por igual, e custo zero zera tudo.
    /// </summary>
    [Fact]
    public void SemVolumeDividePorIgualECustoZeroZera()
    {
        Assert.Equal([5m, 5m], RateioDeCustos.Ratear(10m, Automaticos(0m, 0m)).Partes.Select(p => p.Monetario));
        Assert.All(RateioDeCustos.Ratear(0m, Automaticos(10m, 20m)).Partes, p => Assert.Equal(0m, p.Percentual));
    }

    /// <summary>
    /// O banco novo traz os cinco Custos iniciais, todos Débito.
    /// </summary>
    [Fact]
    public void BancoNovoTemOsCincoCustosIniciais()
    {
        using var contexto = NovoContexto();
        var custos = CadastroDeCusto.Listar(contexto, incluirOcultos: false);

        Assert.Equal(["Corretagem", "Emolumentos", "IRRF", "ISS", "Taxa de liquidação"], custos.Select(c => c.Nome));
        Assert.All(custos, c => Assert.Equal(TipoOperacaoCusto.Debito, c.TipoOperacao));
    }

    /// <summary>
    /// Nome repetido ou grande demais é recusado; a natureza só muda enquanto nenhuma nota usa o Custo.
    /// </summary>
    [Fact]
    public void CadastroDeCustoRecusaNomeEProtegeNaturezaEmUso()
    {
        using var contexto = NovoContexto();

        Assert.Equal(ResultadoCadastro.NomeRepetido, CadastroDeCusto.Adicionar(contexto, " iss ", TipoOperacaoCusto.Debito));
        Assert.Equal(ResultadoCadastro.NomeVazio, CadastroDeCusto.Adicionar(contexto, new string('x', 51), TipoOperacaoCusto.Debito));
        Assert.Equal(ResultadoCadastro.Gravado, CadastroDeCusto.Adicionar(contexto, "Rebate", TipoOperacaoCusto.Credito));

        var rebate = CadastroDeCusto.BuscarPorNome(contexto, "Rebate")!;
        Assert.Equal(ResultadoCadastro.Gravado, CadastroDeCusto.Atualizar(contexto, rebate.Id, "Rebate", TipoOperacaoCusto.Debito));

        var (corretora, _) = Preparar();
        CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Today, corretora, null);
        contexto.SaveChanges();

        // Agora os custos visíveis (inclusive Rebate) estão numa nota.
        Assert.Equal(ResultadoCadastro.NaturezaEmUso, CadastroDeCusto.Atualizar(contexto, rebate.Id, "Rebate", TipoOperacaoCusto.Credito));
        Assert.Equal(ResultadoExclusaoCusto.EmUso, CadastroDeCusto.Excluir(contexto, rebate.Id));
    }

    /// <summary>
    /// Um Custo ocultado não entra nas notas novas, e um Custo sem uso pode ser excluído.
    /// </summary>
    [Fact]
    public void CustoOcultoNaoEntraEmNotaNovaECustoLivreEhExcluido()
    {
        using var contexto = NovoContexto();
        var iss = CadastroDeCusto.BuscarPorNome(contexto, "ISS")!;
        CadastroDeCusto.DefinirOculto(contexto, iss.Id, true);
        var (corretora, _) = Preparar();

        var nota = CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Today, corretora, null);

        Assert.Equal(4, nota.Custos.Count);
        Assert.All(nota.Custos, c => Assert.Equal(0m, c.Valor));
        Assert.DoesNotContain(nota.Custos, c => c.CustoComumId == iss.Id);
        Assert.Equal(ResultadoExclusaoCusto.Excluido, CadastroDeCusto.Excluir(contexto, iss.Id));
    }

    /// <summary>
    /// Gravar a nota refaz o rateio, e o rateio dos custos fecha com o valor informado.
    /// </summary>
    [Fact]
    public void GravaNotaComItensERateio()
    {
        var (corretora, ticker) = Preparar();
        int notaId;
        using (var contexto = NovoContexto())
        {
            var nota = CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Now, corretora, " 123 ");
            CadastroDeNotaCorretagem.AdicionarItem(nota, ticker, TipoOperacaoItem.Compra, 10m, 30m);
            CadastroDeNotaCorretagem.AdicionarItem(nota, ticker, TipoOperacaoItem.Venda, 10m, 10m);
            nota.Custos[0].Valor = 8m;
            CadastroDeNotaCorretagem.Gravar(contexto, nota);
            notaId = nota.Id;
        }

        using var leitura = NovoContexto();
        var gravada = CadastroDeNotaCorretagem.Obter(leitura, notaId)!;
        var rateios = gravada.Custos.First(c => c.Valor == 8m).Rateios.OrderBy(r => r.ItemId).ToList();

        Assert.Equal("123", gravada.NumeroCorretagem);
        Assert.Equal(DateTime.Today, gravada.Data);
        Assert.Equal([6m, 2m], rateios.Select(r => r.ValorMonetario));
        Assert.All(gravada.Custos, c => Assert.Equal(2, c.Rateios.Count));

        var linha = Assert.Single(CadastroDeNotaCorretagem.Listar(leitura, null));
        Assert.Equal(300m, linha.TotalComprado);
        Assert.Equal(100m, linha.TotalVendido);
        Assert.Empty(CadastroDeNotaCorretagem.Listar(leitura, corretora + 1));
    }

    /// <summary>
    /// O número repetido (mesma corretora, data e número) é detectado, mas nada impede de gravar.
    /// </summary>
    [Fact]
    public void DetectaNumeroRepetidoSemImpedirAGravacao()
    {
        var (corretora, _) = Preparar();
        using var contexto = NovoContexto();
        var primeira = CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Today, corretora, "77");
        CadastroDeNotaCorretagem.Gravar(contexto, primeira);

        var segunda = CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Today, corretora, "77");
        var semNumero = CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Today, corretora, " ");
        var outroDia = CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Today.AddDays(-1), corretora, "77");

        Assert.True(CadastroDeNotaCorretagem.NumeroRepetido(contexto, segunda));
        Assert.False(CadastroDeNotaCorretagem.NumeroRepetido(contexto, semNumero));
        Assert.False(CadastroDeNotaCorretagem.NumeroRepetido(contexto, outroDia));
        Assert.False(CadastroDeNotaCorretagem.NumeroRepetido(contexto, primeira));

        CadastroDeNotaCorretagem.Gravar(contexto, segunda);
        Assert.Equal(2, contexto.NotaCorretagem_Model.Count(n => n.NumeroCorretagem == "77" && n.Data == DateTime.Today));
    }

    /// <summary>
    /// Excluir a nota leva junto itens, custos e rateio; corretora e ticker em nota não podem ser excluídos.
    /// </summary>
    [Fact]
    public void ExcluirNotaApagaTudoEProtegeCorretoraETicker()
    {
        var (corretora, ticker) = Preparar();
        using var contexto = NovoContexto();
        var nota = CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Today, corretora, null);
        CadastroDeNotaCorretagem.AdicionarItem(nota, ticker, TipoOperacaoItem.Compra, 10m, 1m);
        CadastroDeNotaCorretagem.Gravar(contexto, nota);

        Assert.False(CadastroDeCorretora.Excluir(contexto, corretora));
        Assert.Throws<SqliteException>(() =>
            contexto.Database.ExecuteSqlRaw($"DELETE FROM Ticker_Model WHERE Id = {ticker}"));

        CadastroDeNotaCorretagem.Excluir(contexto, nota.Id);

        Assert.Equal(0, contexto.NotaCorretagem_Item_Model.Count());
        Assert.Equal(0, contexto.NotaCorretagem_CustoComum_Detalhe_Model.Count());
        Assert.Equal(0, contexto.NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model.Count());
        Assert.True(CadastroDeCorretora.Excluir(contexto, corretora));
    }
}
