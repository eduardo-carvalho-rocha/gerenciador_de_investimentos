using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.Consolidados;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Tests;

/// <summary>
/// Consolidados: o cálculo por tipo de ativo, o percentual alvo e a cor dos tipos.
/// </summary>
public sealed class ConsolidadosTests : IDisposable
{
    // O banco em memória existe enquanto a conexão estiver aberta.
    private readonly SqliteConnection _conexao;

    /// <summary>
    /// Abre o banco em memória, ainda sem as migrations.
    /// </summary>
    public ConsolidadosTests()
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

    /// <summary>
    /// Cria um contexto sobre o banco já migrado.
    /// </summary>
    /// <returns>Um contexto novo.</returns>
    private GerenciadorDeInvestimentos_DBContext ContextoMigrado()
    {
        var contexto = NovoContexto();
        contexto.Database.Migrate();
        return contexto;
    }

    /// <summary>
    /// Monta um tipo de ativo para o cálculo.
    /// </summary>
    /// <param name="id">Id do tipo.</param>
    /// <param name="alvo">Percentual alvo.</param>
    /// <param name="oculto">Verdadeiro para um tipo oculto.</param>
    /// <returns>O tipo.</returns>
    private static Tipo_Ativo_Model Tipo(int id, decimal alvo, bool oculto = false) =>
        new() { Id = id, Nome = $"Tipo {id}", PercentualAlvo = alvo, Oculto = oculto };

    [Fact]
    public void CalculaQuantoComprarEVenderParaChegarAoAlvo()
    {
        var resultado = CalculoDeConsolidados.Calcular(
            [Tipo(0, 60), Tipo(1, 40)],
            [new("PETR4", 0, 5000, 10), new("HGLG11", 1, 500, 100)]);

        Assert.Equal(100_000, resultado.Total);
        Assert.Equal(
            [(50m, SituacaoDoTipo.Comprar, 10_000m), (50m, SituacaoDoTipo.Vender, 10_000m)],
            resultado.Linhas.Select(l => (l.PercentualAtual, l.Situacao, l.ValorNecessario)));
    }

    [Theory]
    [InlineData(52, SituacaoDoTipo.Ok)]
    [InlineData(48, SituacaoDoTipo.Ok)]
    [InlineData(52.01, SituacaoDoTipo.Comprar)]
    [InlineData(47.99, SituacaoDoTipo.Vender)]
    public void ConsideraOkUmaDiferencaDeAteDoisPontos(double alvo, SituacaoDoTipo esperada)
    {
        var resultado = CalculoDeConsolidados.Calcular(
            [Tipo(0, (decimal)alvo), Tipo(1, 0)],
            [new("PETR4", 0, 1, 50), new("HGLG11", 1, 1, 50)]);

        Assert.Equal(esperada, resultado.Linhas[0].Situacao);
    }

    [Fact]
    public void DeixaForaDoTotalOsTiposOcultosEAsPosicoesSemPreco()
    {
        var resultado = CalculoDeConsolidados.Calcular(
            [Tipo(0, 50), Tipo(1, 0, oculto: true)],
            [
                new("PETR4", 0, 10, 10), new("VALE3", 0, 10, null), new("ITUB4", 0, 10, 0),
                new("SEMQTD", 0, 0, null), new("HGLG11", 1, 2, 100)
            ]);

        Assert.Single(resultado.Linhas);
        Assert.Equal(100, resultado.Total);
        Assert.Equal(200, resultado.ValorEmOcultos);
        Assert.Equal(["ITUB4", "VALE3"], resultado.SemPreco);
        Assert.Equal(4, ObservacoesDeConsolidados.Montar(resultado).Count);
    }

    [Fact]
    public void SemNenhumAlvoNaoMandaComprarNemVender()
    {
        var resultado = CalculoDeConsolidados.Calcular([Tipo(0, 0)], [new("PETR4", 0, 1, 10)]);

        Assert.Equal(SituacaoDoTipo.SemAlvo, resultado.Linhas[0].Situacao);
    }

    [Fact]
    public void LeOPrecoEOTipoDoTickerDaPosicao()
    {
        using var contexto = ContextoMigrado();
        var ticker = new Ticker_Model { Ticker = "HGLG11", Empresa = "CSHG", Tipo_Setor = "", Fonte = FonteTicker.Manual, PrecoAtual = 30, TipoAtivoId = Tipo_Ativo_Model.IdFii };
        contexto.PosicaoAtual_Model.Add(new PosicaoAtual_Model { Ticker = ticker, Qtd = 10, PrecoMedio = 20 });
        contexto.SaveChanges();

        var resultado = LeitorDeConsolidados.Ler(contexto);

        Assert.Equal([0m, 300m], resultado.Linhas.Select(l => l.ValorAtual));
    }

    [Fact]
    public void NaoDeixaASomaDosAlvosPassarDeCem()
    {
        using var contexto = ContextoMigrado();

        Assert.Equal(ResultadoPercentualAlvo.Gravado,
            CadastroDeTipoAtivo.DefinirPercentualAlvo(contexto, Tipo_Ativo_Model.IdAcao, 60.555m).Resultado);
        Assert.Equal((ResultadoPercentualAlvo.AcimaDoLivre, 39.44m),
            CadastroDeTipoAtivo.DefinirPercentualAlvo(contexto, Tipo_Ativo_Model.IdFii, 39.45m));
        Assert.Equal(ResultadoPercentualAlvo.Negativo,
            CadastroDeTipoAtivo.DefinirPercentualAlvo(contexto, Tipo_Ativo_Model.IdFii, -1).Resultado);
        Assert.Equal(ResultadoPercentualAlvo.Gravado,
            CadastroDeTipoAtivo.DefinirPercentualAlvo(contexto, Tipo_Ativo_Model.IdFii, 39.44m).Resultado);
        Assert.Equal(60.56m, CadastroDeTipoAtivo.Obter(contexto, Tipo_Ativo_Model.IdAcao)!.PercentualAlvo);
    }

    [Fact]
    public void OcultarZeraOAlvoEOTipoOcultoNaoRecebeOutro()
    {
        using var contexto = ContextoMigrado();
        CadastroDeTipoAtivo.DefinirPercentualAlvo(contexto, Tipo_Ativo_Model.IdFii, 40);

        CadastroDeTipoAtivo.DefinirOculto(contexto, Tipo_Ativo_Model.IdFii, oculto: true);

        Assert.Equal(ResultadoPercentualAlvo.Oculto,
            CadastroDeTipoAtivo.DefinirPercentualAlvo(contexto, Tipo_Ativo_Model.IdFii, 10).Resultado);
        CadastroDeTipoAtivo.DefinirOculto(contexto, Tipo_Ativo_Model.IdFii, oculto: false);
        Assert.Equal(0, CadastroDeTipoAtivo.Obter(contexto, Tipo_Ativo_Model.IdFii)!.PercentualAlvo);
    }

    [Theory]
    [InlineData("12,5", 12.5)]
    [InlineData(" 30 % ", 30.0)]
    [InlineData("", 0.0)]
    [InlineData("2.5", null)]
    [InlineData("abc", null)]
    public void LeOPercentualNoFormatoBrasileiro(string texto, double? esperado)
    {
        Assert.Equal((decimal?)esperado, CadastroDeTipoAtivo.LerPercentual(texto));
    }

    [Fact]
    public void TiposIniciaisTemCoresDiferentesESemPercentualAlvo()
    {
        using var contexto = ContextoMigrado();

        var tipos = CadastroDeTipoAtivo.Listar(contexto, incluirOcultos: true);

        Assert.Equal(["#1F77B4", "#FF7F0E"], tipos.Select(t => t.Cor));
        Assert.All(tipos, t => Assert.Equal(0, t.PercentualAlvo));
    }

    [Fact]
    public void TipoNovoRecebeCorQueNenhumOutroUsa()
    {
        using var contexto = ContextoMigrado();

        // Mais tipos do que a paleta tem de cores.
        for (var i = 0; i < 20; i++)
            CadastroDeTipoAtivo.Adicionar(contexto, $"Tipo {i}");

        var cores = CadastroDeTipoAtivo.Listar(contexto, incluirOcultos: true).Select(t => t.Cor).ToList();
        Assert.Equal(22, cores.Distinct().Count());
        Assert.All(cores, cor => Assert.Matches("^#[0-9A-F]{6}$", cor));
    }
}
