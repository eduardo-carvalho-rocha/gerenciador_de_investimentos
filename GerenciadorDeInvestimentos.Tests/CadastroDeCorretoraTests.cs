using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.DBContext;

namespace GerenciadorDeInvestimentos.Tests;

/// <summary>
/// Cadastro de corretoras sobre um SQLite em memória.
/// </summary>
public sealed class CadastroDeCorretoraTests : IDisposable
{
    // O banco em memória existe enquanto a conexão estiver aberta.
    private readonly SqliteConnection _conexao;

    /// <summary>
    /// Cria o banco com as migrations aplicadas, portanto já com as corretoras iniciais.
    /// </summary>
    public CadastroDeCorretoraTests()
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
    /// Lê os nomes cadastrados, na ordem em que são listados.
    /// </summary>
    /// <param name="incluirOcultas">Verdadeiro para trazer também as ocultas.</param>
    /// <returns>Os nomes.</returns>
    private string[] Nomes(bool incluirOcultas = false)
    {
        using var contexto = NovoContexto();
        return CadastroDeCorretora.Listar(contexto, incluirOcultas).Select(c => c.Nome).ToArray();
    }

    /// <summary>
    /// Lê o id da corretora com o nome informado.
    /// </summary>
    /// <param name="nome">Nome de uma corretora cadastrada.</param>
    /// <returns>O id.</returns>
    private int Id(string nome)
    {
        using var contexto = NovoContexto();
        return CadastroDeCorretora.BuscarPorNome(contexto, nome)!.Id;
    }

    /// <summary>
    /// A migration insere as cinco iniciais, listadas em ordem alfabética.
    /// </summary>
    [Fact]
    public void BancoNovoTemAsCorretorasIniciaisEmOrdem()
    {
        Assert.Equal(["C6", "Clear", "Genial", "Rico", "XP"], Nomes());
    }

    /// <summary>
    /// O nome é gravado sem espaços nas pontas.
    /// </summary>
    [Fact]
    public void AdicionarGravaONomeSemEspacosNasPontas()
    {
        using (var contexto = NovoContexto())
            Assert.Equal(ResultadoCadastro.Gravado, CadastroDeCorretora.Adicionar(contexto, "  Inter "));

        Assert.Contains("Inter", Nomes());
    }

    /// <summary>
    /// Nome em branco ou repetido, mesmo de uma oculta e com outra caixa ou acento, é recusado.
    /// </summary>
    [Fact]
    public void RecusaNomeVazioERepetido()
    {
        using var contexto = NovoContexto();
        CadastroDeCorretora.Adicionar(contexto, "Ágora");
        CadastroDeCorretora.DefinirOculta(contexto, Id("XP"), oculta: true);

        Assert.Equal(ResultadoCadastro.NomeVazio, CadastroDeCorretora.Adicionar(contexto, "   "));
        Assert.Equal(ResultadoCadastro.NomeRepetido, CadastroDeCorretora.Adicionar(contexto, "xp "));
        Assert.Equal(ResultadoCadastro.NomeRepetido, CadastroDeCorretora.Adicionar(contexto, "ágora"));
        Assert.Equal(ResultadoCadastro.NomeRepetido, CadastroDeCorretora.Renomear(contexto, Id("Rico"), "CLEAR"));
        Assert.Equal(6, Nomes(incluirOcultas: true).Length);
    }

    /// <summary>
    /// Renomear aceita mudar só a caixa do próprio nome e mantém a corretora oculta.
    /// </summary>
    [Fact]
    public void RenomearAceitaOProprioNomeEMantemOculta()
    {
        var id = Id("Rico");
        using (var contexto = NovoContexto())
        {
            CadastroDeCorretora.DefinirOculta(contexto, id, oculta: true);
            Assert.Equal(ResultadoCadastro.Gravado, CadastroDeCorretora.Renomear(contexto, id, "RICO"));
            Assert.Equal(ResultadoCadastro.NaoEncontrado, CadastroDeCorretora.Renomear(contexto, 999, "Outra"));
        }

        Assert.DoesNotContain("RICO", Nomes());
        Assert.Contains("RICO", Nomes(incluirOcultas: true));
    }

    /// <summary>
    /// A oculta some da lista e volta ao ser reexibida.
    /// </summary>
    [Fact]
    public void OcultarTiraDaListaEReexibirDevolve()
    {
        var id = Id("C6");

        using (var contexto = NovoContexto())
            CadastroDeCorretora.DefinirOculta(contexto, id, oculta: true);
        Assert.DoesNotContain("C6", Nomes());

        using (var contexto = NovoContexto())
            CadastroDeCorretora.DefinirOculta(contexto, id, oculta: false);
        Assert.Contains("C6", Nomes());
    }

    /// <summary>
    /// Uma inicial excluída não volta quando as migrations rodam de novo, como na abertura do programa.
    /// </summary>
    [Fact]
    public void ExcluidaNaoVoltaNaProximaAbertura()
    {
        var id = Id("Clear");

        using (var contexto = NovoContexto())
            CadastroDeCorretora.Excluir(contexto, id);
        using (var contexto = NovoContexto())
            contexto.Database.Migrate();

        Assert.Equal(["C6", "Genial", "Rico", "XP"], Nomes(incluirOcultas: true));
    }
}
