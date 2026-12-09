using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.Configuracao;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Rebalanceamento;

namespace GerenciadorDeInvestimentos.Tests;

/// <summary>
/// Tipos de ativo: tabela, regras do cadastro, migração dos dados antigos e configuração salva.
/// </summary>
public sealed class TipoAtivoTests : IDisposable
{
    // O banco em memória existe enquanto a conexão estiver aberta.
    private readonly SqliteConnection _conexao;

    private readonly string _pasta = Directory.CreateTempSubdirectory("tipos").FullName;

    /// <summary>
    /// Abre o banco em memória, ainda sem as migrations.
    /// </summary>
    public TipoAtivoTests()
    {
        SQLitePCL.Batteries.Init();
        _conexao = new SqliteConnection("Data Source=:memory:");
        _conexao.Open();
    }

    /// <summary>
    /// Descarta o banco e a pasta temporária.
    /// </summary>
    public void Dispose()
    {
        _conexao.Dispose();
        Directory.Delete(_pasta, recursive: true);
    }

    /// <summary>
    /// Cria um contexto sobre o banco em memória.
    /// </summary>
    /// <returns>Um contexto novo.</returns>
    private GerenciadorDeInvestimentos_DBContext NovoContexto() =>
        new(new DbContextOptionsBuilder<GerenciadorDeInvestimentos_DBContext>().UseSqlite(_conexao).Options);

    /// <summary>
    /// Aplica todas as migrations ao banco em memória.
    /// </summary>
    private void Migrar()
    {
        using var contexto = NovoContexto();
        contexto.Database.Migrate();
    }

    /// <summary>
    /// Lê os nomes dos tipos, na ordem em que são listados.
    /// </summary>
    /// <param name="incluirOcultos">Verdadeiro para trazer também os ocultos.</param>
    /// <returns>Os nomes.</returns>
    private string[] Nomes(bool incluirOcultos = false)
    {
        using var contexto = NovoContexto();
        return CadastroDeTipoAtivo.Listar(contexto, incluirOcultos).Select(t => t.Nome).ToArray();
    }

    /// <summary>
    /// Lê o id do tipo com o nome informado.
    /// </summary>
    /// <param name="nome">Nome de um tipo cadastrado.</param>
    /// <returns>O id.</returns>
    private int Id(string nome)
    {
        using var contexto = NovoContexto();
        return CadastroDeTipoAtivo.BuscarPorNome(contexto, nome)!.Id;
    }

    /// <summary>
    /// Cria um tipo do usuário e devolve o id dele.
    /// </summary>
    /// <param name="nome">Nome do tipo.</param>
    /// <returns>O id gerado.</returns>
    private int CriarTipo(string nome)
    {
        using var contexto = NovoContexto();
        Assert.Equal(ResultadoCadastro.Gravado, CadastroDeTipoAtivo.Adicionar(contexto, nome));
        return CadastroDeTipoAtivo.BuscarPorNome(contexto, nome)!.Id;
    }

    /// <summary>
    /// Grava um ticker do tipo informado.
    /// </summary>
    /// <param name="codigo">Código do ticker.</param>
    /// <param name="tipoId">Id do tipo.</param>
    private void GravarTicker(string codigo, int tipoId)
    {
        using var contexto = NovoContexto();
        contexto.Ticker_Model.Add(new Ticker_Model { Ticker = codigo, Empresa = codigo, Tipo_Setor = "", Fonte = FonteTicker.Manual, TipoAtivoId = tipoId });
        contexto.SaveChanges();
    }

    /// <summary>
    /// Um banco novo tem Ações e FIIs, com os ids fixos, e os tickers mostram o nome.
    /// </summary>
    [Fact]
    public void BancoNovoTemAcoesEFiisComOsIdsFixos()
    {
        Migrar();

        Assert.Equal(["Ações", "FIIs"], Nomes());
        Assert.Equal(Tipo_Ativo_Model.IdAcao, Id("Ações"));
        Assert.Equal(Tipo_Ativo_Model.IdFii, Id("FIIs"));

        GravarTicker("PETR4", Tipo_Ativo_Model.IdAcao);
        using var contexto = NovoContexto();
        Assert.Equal("Ações", contexto.Ticker_Model.Include(t => t.TipoAtivo).Single().TipoAtivoNome);
    }

    /// <summary>
    /// Nome em branco ou repetido, mesmo de um oculto e com outra caixa ou acento, é recusado.
    /// </summary>
    [Fact]
    public void RecusaNomeVazioERepetido()
    {
        Migrar();
        CriarTipo("Índices");
        using var contexto = NovoContexto();
        CadastroDeTipoAtivo.DefinirOculto(contexto, Tipo_Ativo_Model.IdFii, oculto: true);

        Assert.Equal(ResultadoCadastro.NomeVazio, CadastroDeTipoAtivo.Adicionar(contexto, "   "));
        Assert.Equal(ResultadoCadastro.NomeRepetido, CadastroDeTipoAtivo.Adicionar(contexto, " fiis"));
        Assert.Equal(ResultadoCadastro.NomeRepetido, CadastroDeTipoAtivo.Adicionar(contexto, "índices"));
        Assert.Equal(ResultadoCadastro.NomeRepetido, CadastroDeTipoAtivo.Renomear(contexto, Tipo_Ativo_Model.IdAcao, "FIIs"));
        Assert.Equal(ResultadoCadastro.Gravado, CadastroDeTipoAtivo.Renomear(contexto, Tipo_Ativo_Model.IdAcao, "AÇÕES"));
        Assert.Equal(ResultadoCadastro.NaoEncontrado, CadastroDeTipoAtivo.Renomear(contexto, 999, "Outro"));
    }

    /// <summary>
    /// A lista segue a ordem de criação, e o oculto some das listas de escolha mas continua cadastrado.
    /// </summary>
    [Fact]
    public void OcultarTiraDasListasDeEscolhaEReexibirDevolve()
    {
        Migrar();
        CriarTipo("BDR");

        using (var contexto = NovoContexto())
            CadastroDeTipoAtivo.DefinirOculto(contexto, Tipo_Ativo_Model.IdAcao, oculto: true);

        Assert.Equal(["FIIs", "BDR"], Nomes());
        Assert.Equal(["Ações", "FIIs", "BDR"], Nomes(incluirOcultos: true));

        using (var contexto = NovoContexto())
            CadastroDeTipoAtivo.DefinirOculto(contexto, Tipo_Ativo_Model.IdAcao, oculto: false);

        Assert.Equal(["Ações", "FIIs", "BDR"], Nomes());
    }

    /// <summary>
    /// Ações e FIIs não podem ser excluídos, nem sem uso.
    /// </summary>
    [Fact]
    public void AcoesEFiisNaoPodemSerExcluidos()
    {
        Migrar();
        using var contexto = NovoContexto();

        Assert.Equal(ResultadoExclusaoTipoAtivo.Fixo, CadastroDeTipoAtivo.Excluir(contexto, Tipo_Ativo_Model.IdAcao));
        Assert.Equal(ResultadoExclusaoTipoAtivo.Fixo, CadastroDeTipoAtivo.Excluir(contexto, Tipo_Ativo_Model.IdFii));
        Assert.Equal(["Ações", "FIIs"], Nomes());
    }

    /// <summary>
    /// Um tipo criado só é excluído se nenhum ticker o usa (as posições são os tickers dele); o banco também recusa.
    /// </summary>
    [Fact]
    public void TipoEmUsoNaoEhExcluido()
    {
        Migrar();
        var comTicker = CriarTipo("BDR");
        var comPosicao = CriarTipo("ETF");
        var livre = CriarTipo("Cripto");
        GravarTicker("AAPL34", comTicker);
        using (var contexto = NovoContexto())
        {
            var ticker = new Ticker_Model { Ticker = "IVVB11", Empresa = "", Tipo_Setor = "", Fonte = FonteTicker.Manual, TipoAtivoId = comPosicao };
            contexto.PosicaoAtual_Model.Add(new PosicaoAtual_Model { Ticker = ticker, PrecoMedio = 1, Qtd = 1 });
            contexto.SaveChanges();
        }

        using (var contexto = NovoContexto())
        {
            Assert.Equal(ResultadoExclusaoTipoAtivo.EmUso, CadastroDeTipoAtivo.Excluir(contexto, comTicker));
            Assert.Equal(ResultadoExclusaoTipoAtivo.EmUso, CadastroDeTipoAtivo.Excluir(contexto, comPosicao));
            Assert.Equal((1, 0), CadastroDeTipoAtivo.ContarUso(contexto, comTicker));
            Assert.Equal((1, 1), CadastroDeTipoAtivo.ContarUso(contexto, comPosicao));
            Assert.Equal(ResultadoExclusaoTipoAtivo.Excluido, CadastroDeTipoAtivo.Excluir(contexto, livre));
            Assert.Equal(ResultadoExclusaoTipoAtivo.NaoEncontrado, CadastroDeTipoAtivo.Excluir(contexto, livre));
        }

        using var direto = NovoContexto();
        Assert.Throws<SqliteException>(() =>
        {
            direto.Database.ExecuteSqlRaw($"DELETE FROM Tipo_Ativo_Model WHERE Id = {comTicker}");
        });
    }

    /// <summary>
    /// O rebalanceamento de um tipo criado pelo usuário considera só os tickers e as posições dele.
    /// </summary>
    [Fact]
    public void RebalanceamentoLeSoOTipoEscolhido()
    {
        Migrar();
        var bdr = CriarTipo("BDR");
        GravarTicker("AAPL34", bdr);
        GravarTicker("PETR4", Tipo_Ativo_Model.IdAcao);
        using (var contexto = NovoContexto())
        {
            var ids = contexto.Ticker_Model.ToDictionary(t => t.Ticker, t => t.Id);
            contexto.PosicaoAtual_Model.Add(new PosicaoAtual_Model { TickerId = ids["AAPL34"], PrecoMedio = 10, Qtd = 3 });
            contexto.PosicaoAtual_Model.Add(new PosicaoAtual_Model { TickerId = ids["PETR4"], PrecoMedio = 30, Qtd = 2 });
            contexto.SaveChanges();
        }

        using var leitura = NovoContexto();
        var ativos = LeitorDeAtivosRebalanceamento.Ler(leitura, bdr);

        Assert.Equal("AAPL34", Assert.Single(ativos).Ticker);
    }

    /// <summary>
    /// A seção de cada tipo mantém os nomes antigos de ações e FIIs, e os tipos novos usam o id.
    /// </summary>
    [Fact]
    public void SecaoDeCadaTipoMantemOsNomesAntigos()
    {
        Assert.Equal("RebalanceamentoACOES", ConfiguracaoRebalanceamento.Secao(Tipo_Ativo_Model.IdAcao));
        Assert.Equal("RebalanceamentoFII", ConfiguracaoRebalanceamento.Secao(Tipo_Ativo_Model.IdFii));
        Assert.Equal("Rebalanceamento7", ConfiguracaoRebalanceamento.Secao(7));
    }

    /// <summary>
    /// As opções de cada tipo e o tipo escolhido sobrevivem à gravação da configuração da aba Tickers.
    /// </summary>
    [Fact]
    public void OpcoesETipoEscolhidoSobrevivemAGravacaoDosTickers()
    {
        var caminho = Path.Combine(_pasta, "configuracoes.json");
        new ConfiguracaoRebalanceamento { Meta = 4 }.Salvar(caminho, 7);
        ConfiguracaoRebalanceamento.SalvarTiposEscolhidos([7, 0], caminho);

        new ConfiguracaoTickersService(caminho).Salvar(new ConfiguracaoTickers { FiltroTipo = 7 });

        Assert.Equal(4, ConfiguracaoRebalanceamento.Carregar(caminho, 7).Meta);
        Assert.Equal([7, 0], ConfiguracaoRebalanceamento.CarregarTiposEscolhidos(caminho));
        Assert.Equal(7, new ConfiguracaoTickersService(caminho).Carregar().FiltroTipo);
        Assert.Empty(ConfiguracaoRebalanceamento.CarregarTiposEscolhidos(Path.Combine(_pasta, "outro.json")));
    }

    /// <summary>
    /// Um arquivo gravado quando a aba guardava um só tipo ("RebalanceamentoTipo") continua valendo.
    /// </summary>
    [Fact]
    public void TipoEscolhidoAntigoViraUmaLista()
    {
        var caminho = Path.Combine(_pasta, "configuracoes.json");
        File.WriteAllText(caminho, "{ \"RebalanceamentoTipo\": 1 }");

        Assert.Equal([1], ConfiguracaoRebalanceamento.CarregarTiposEscolhidos(caminho));
    }

    /// <summary>
    /// Recomendar aceita qualquer um dos tipos marcados e recusa o de fora; limpar remove só os tipos informados.
    /// </summary>
    [Fact]
    public void RecomendacaoValeParaOsTiposMarcados()
    {
        Migrar();
        GravarTicker("PETR4", Tipo_Ativo_Model.IdAcao);
        GravarTicker("HGLG11", Tipo_Ativo_Model.IdFii);
        var bdr = CriarTipo("BDR");
        GravarTicker("AAPL34", bdr);

        using var contexto = NovoContexto();
        var marcados = new[] { Tipo_Ativo_Model.IdAcao, Tipo_Ativo_Model.IdFii };

        Assert.Equal(ResultadoRecomendacao.Criado, CadastroDeRecomendado.Recomendar(contexto, "PETR4", marcados));
        Assert.Equal(ResultadoRecomendacao.Criado, CadastroDeRecomendado.Recomendar(contexto, "HGLG11", marcados));
        Assert.Equal(ResultadoRecomendacao.TipoNaoAceito, CadastroDeRecomendado.Recomendar(contexto, "AAPL34", marcados));

        CadastroDeRecomendado.Limpar(contexto, [Tipo_Ativo_Model.IdAcao, Tipo_Ativo_Model.IdFii]);
        Assert.Empty(contexto.Recomendado_Model.ToList());
    }

    /// <summary>
    /// Um arquivo gravado antes dos tipos configuráveis (filtro "FII" e ordenação "TipoAtivo") continua sendo lido.
    /// </summary>
    [Fact]
    public void ArquivoAntigoDeTickersContinuaSendoLido()
    {
        var caminho = Path.Combine(_pasta, "configuracoes.json");
        File.WriteAllText(caminho, """{ "FiltroTipo": "FII", "OrdenarPor": "TipoAtivo", "OrdemCrescente": false }""");

        var lida = new ConfiguracaoTickersService(caminho).Carregar();

        Assert.Equal(Tipo_Ativo_Model.IdFii, lida.FiltroTipo);
        Assert.Equal(nameof(Ticker_Model.TipoAtivoNome), lida.OrdenarPor);
        Assert.False(lida.OrdemCrescente);
    }
}
