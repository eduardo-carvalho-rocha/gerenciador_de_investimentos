using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Rebalanceamento;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Tests;

public class CadastroDeRecomendadoTests : IDisposable
{
    private static readonly DateTime Marco = new(2026, 3, 10, 9, 30, 0);
    private static readonly DateTime Junho = new(2026, 6, 20, 15, 45, 0);

    // O banco em memória existe enquanto a conexão estiver aberta.
    private readonly SqliteConnection _conexao;

    public CadastroDeRecomendadoTests()
    {
        SQLitePCL.Batteries.Init();
        _conexao = new SqliteConnection("Data Source=:memory:");
        _conexao.Open();

        using var contexto = NovoContexto();
        contexto.Database.Migrate();
        contexto.Ticker_Model.Add(new Ticker_Model { Ticker = "PETR4", Empresa = "Petrobras", Tipo_Setor = "", Fonte = FonteTicker.Manual });
        contexto.SaveChanges();
    }

    public void Dispose() => _conexao.Dispose();

    private GerenciadorDeInvestimentos_DBContext NovoContexto() =>
        new(new DbContextOptionsBuilder<GerenciadorDeInvestimentos_DBContext>().UseSqlite(_conexao).Options);

    private ResultadoRecomendacao Recomendar(string codigo, DateTime agora)
    {
        using var contexto = NovoContexto();
        return CadastroDeRecomendado.Recomendar(contexto, codigo, agora);
    }

    private List<Recomendado_Model> Gravados()
    {
        using var contexto = NovoContexto();
        return contexto.Recomendado_Model.Include(r => r.Ticker).ToList();
    }

    [Theory]
    [InlineData("PETR4")]
    [InlineData(" petr4 ")]
    public void CriaORecomendadoComAsDuasDatasIguais(string codigo)
    {
        Assert.Equal(ResultadoRecomendacao.Criado, Recomendar(codigo, Marco));

        var gravado = Assert.Single(Gravados());
        Assert.Equal("PETR4", gravado.Ticker.Ticker);
        Assert.Equal(Marco, gravado.CriadoEm);
        Assert.Equal(Marco, gravado.AtualizadoEm);
    }

    [Fact]
    public void RecomendarDeNovoAvisaERenovaSoADataDeAtualizacao()
    {
        Recomendar("PETR4", Marco);
        var id = Assert.Single(Gravados()).Id;

        Assert.Equal(ResultadoRecomendacao.JaRecomendado, Recomendar("petr4", Junho));

        var gravado = Assert.Single(Gravados());
        Assert.Equal(id, gravado.Id);
        Assert.Equal(Marco, gravado.CriadoEm);
        Assert.Equal(Junho, gravado.AtualizadoEm);
    }

    [Theory]
    [InlineData("XXXX3")]
    [InlineData("")]
    public void RecusaTickerInexistenteSemGravar(string codigo)
    {
        Assert.Equal(ResultadoRecomendacao.TickerInexistente, Recomendar(codigo, Marco));
        Assert.Empty(Gravados());
    }

    [Fact]
    public void OBancoRecusaDoisRegistrosDoMesmoTicker()
    {
        Recomendar("PETR4", Marco);

        using var contexto = NovoContexto();
        var tickerId = contexto.Ticker_Model.Single().Id;
        contexto.Recomendado_Model.Add(new Recomendado_Model { TickerId = tickerId, CriadoEm = Junho, AtualizadoEm = Junho });

        Assert.Throws<DbUpdateException>(() => contexto.SaveChanges());
    }

    [Fact]
    public void OBancoRecusaRecomendadoSemTicker()
    {
        using var contexto = NovoContexto();
        contexto.Recomendado_Model.Add(new Recomendado_Model { TickerId = 999, CriadoEm = Marco, AtualizadoEm = Marco });

        Assert.Throws<DbUpdateException>(() => contexto.SaveChanges());
    }

    [Fact]
    public void OBancoBloqueiaAExclusaoDeTickerRecomendado()
    {
        Recomendar("PETR4", Marco);

        using (var contexto = NovoContexto())
        {
            contexto.Ticker_Model.Remove(contexto.Ticker_Model.Single());
            Assert.Throws<DbUpdateException>(() => contexto.SaveChanges());
        }

        Assert.Single(Gravados());
    }

    private void CadastrarFiiEPosicoes()
    {
        using var contexto = NovoContexto();
        var hglg = new Ticker_Model { Ticker = "HGLG11", Empresa = "CSHG", Tipo_Setor = "", Fonte = FonteTicker.Manual, TipoAtivoId = Tipo_Ativo_Model.IdFii };
        var itub = new Ticker_Model { Ticker = "ITUB4", Empresa = "", Tipo_Setor = "", Fonte = FonteTicker.Manual };
        contexto.PosicaoAtual_Model.Add(new PosicaoAtual_Model { Ticker = itub, PrecoMedio = 25m, Qtd = 100m });
        contexto.PosicaoAtual_Model.Add(new PosicaoAtual_Model { Ticker = hglg, PrecoMedio = 150m, Qtd = 5m });
        contexto.SaveChanges();
    }

    [Fact]
    public void RecusaTipoDiferenteDoExigido()
    {
        CadastrarFiiEPosicoes();

        using var contexto = NovoContexto();
        var resultado = CadastroDeRecomendado.Recomendar(contexto, "HGLG11", tipoExigido: Tipo_Ativo_Model.IdAcao);

        Assert.Equal(ResultadoRecomendacao.TipoNaoAceito, resultado);
        Assert.Empty(Gravados());
    }

    [Fact]
    public void LimparRemoveSoAsRecomendacoesDoTipo()
    {
        CadastrarFiiEPosicoes();
        Recomendar("PETR4", Marco);
        Recomendar("HGLG11", Marco);

        using (var contexto = NovoContexto())
            CadastroDeRecomendado.Limpar(contexto, Tipo_Ativo_Model.IdAcao);

        Assert.Equal("HGLG11", Assert.Single(Gravados()).Ticker.Ticker);
    }

    [Fact]
    public void RemoverApagaARecomendacaoDoTicker()
    {
        Recomendar("PETR4", Marco);
        var tickerId = Assert.Single(Gravados()).TickerId;

        using (var contexto = NovoContexto())
            CadastroDeRecomendado.Remover(contexto, tickerId);

        Assert.Empty(Gravados());
    }

    [Fact]
    public void LeituraCruzaSoAcoesEmCarteiraERecomendadas()
    {
        CadastrarFiiEPosicoes();
        Recomendar("PETR4", Marco);
        Recomendar("HGLG11", Marco);

        using var contexto = NovoContexto();
        var ativos = LeitorDeAtivosRebalanceamento.Ler(contexto).OrderBy(a => a.Ticker).ToList();

        Assert.Equal(["ITUB4", "PETR4"], ativos.Select(a => a.Ticker));
        Assert.True(ativos[0].TemPosicao);
        Assert.Null(ativos[0].RecomendadoTickerId);
        Assert.Equal(string.Empty, ativos[0].Empresa);
        Assert.False(ativos[1].TemPosicao);
        Assert.NotNull(ativos[1].RecomendadoTickerId);
        Assert.Equal("Petrobras", ativos[1].Empresa);

        // A aba de FIIs enxerga só os FIIs.
        var fiis = LeitorDeAtivosRebalanceamento.Ler(contexto, Tipo_Ativo_Model.IdFii);

        Assert.Contains(fiis, a => a.Ticker == "HGLG11" && a.RecomendadoTickerId is not null);
        Assert.DoesNotContain(fiis, a => a.Ticker is "PETR4" or "ITUB4");
    }
}
