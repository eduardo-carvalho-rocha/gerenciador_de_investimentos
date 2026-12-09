using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Tests;

/// <summary>
/// A posição ligada ao ticker pela chave: restrições do banco.
/// </summary>
public sealed class PosicaoLigadaAoTickerTests : IDisposable
{
    // O banco em memória existe enquanto a conexão estiver aberta.
    private readonly SqliteConnection _conexao;

    /// <summary>
    /// Abre o banco em memória, ainda sem a migration.
    /// </summary>
    public PosicaoLigadaAoTickerTests()
    {
        SQLitePCL.Batteries.Init();
        _conexao = new SqliteConnection("Data Source=:memory:");
        _conexao.Open();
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

    [Fact]
    public void OBancoRecusaDuasPosicoesDoTickerEExcluirTickerComPosicao()
    {
        using var contexto = NovoContexto();
        contexto.Database.Migrate();
        var ticker = new Ticker_Model { Ticker = "PETR4", Empresa = "Petrobras", Tipo_Setor = "", Fonte = FonteTicker.Manual };
        contexto.PosicaoAtual_Model.Add(new PosicaoAtual_Model { Ticker = ticker, Qtd = 1, PrecoMedio = 1 });
        contexto.SaveChanges();

        using (var outro = NovoContexto())
        {
            outro.PosicaoAtual_Model.Add(new PosicaoAtual_Model { TickerId = ticker.Id, Qtd = 2, PrecoMedio = 2 });
            Assert.Throws<DbUpdateException>(() => outro.SaveChanges());
        }

        Assert.Throws<SqliteException>(() => { contexto.Database.ExecuteSqlRaw("DELETE FROM Ticker_Model"); });
    }
}
