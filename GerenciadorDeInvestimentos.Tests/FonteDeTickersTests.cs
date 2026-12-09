using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.Configuracao;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;

namespace GerenciadorDeInvestimentos.Tests;

/// <summary>
/// Gravação do que vem de uma fonte de tickers, com uma fonte falsa e um SQLite em memória.
/// </summary>
public sealed class FonteDeTickersTests : IDisposable
{
    private static readonly DateTime Marco = new(2026, 3, 10, 9, 30, 0);

    // O banco em memória existe enquanto a conexão estiver aberta.
    private readonly SqliteConnection _conexao;

    /// <summary>
    /// Cria o banco vazio, com as migrations aplicadas.
    /// </summary>
    public FonteDeTickersTests()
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
    /// Grava um PETR4 com preço, P/L e nome, como se viesse do Investidor10 em março.
    /// </summary>
    private void GravarPetr4()
    {
        using var contexto = NovoContexto();
        contexto.Ticker_Model.Add(new Ticker_Model
        {
            Ticker = "PETR4", Empresa = "Petrobras", Tipo_Setor = "Petróleo", PrecoAtual = 30m,
            VALUATION_P_L = 5m, Fonte = FonteTicker.Investidor10, AtualizadoEm = Marco
        });
        contexto.SaveChanges();
    }

    /// <summary>
    /// Importa ações da fonte para o banco em memória.
    /// </summary>
    /// <param name="fonte">Fonte falsa.</param>
    /// <returns>O resumo da importação.</returns>
    private Task<ResumoImportacao> Importar(FonteFalsa fonte) =>
        new ImportadorDeTickers(fonte, NovoContexto).ImportarAsync(new Tipo_Ativo_Model { Id = Tipo_Ativo_Model.IdAcao, Nome = "Ações" });

    /// <summary>
    /// Lê o único ticker gravado.
    /// </summary>
    /// <returns>O ticker.</returns>
    private Ticker_Model Gravado()
    {
        using var contexto = NovoContexto();
        return Assert.Single(contexto.Ticker_Model.ToList());
    }

    /// <summary>
    /// Só os campos declarados mudam; a fonte e a data passam a ser as da importação.
    /// </summary>
    [Fact]
    public async Task SubstituiSoOsCamposFornecidosEMarcaAFonte()
    {
        GravarPetr4();
        var fonte = new FonteFalsa(
            [nameof(Ticker_Model.PrecoAtual)],
            new Ticker_Model { Ticker = "petr4", PrecoAtual = 40m });

        var resumo = await Importar(fonte);

        Assert.Equal(1, resumo.Atualizados);
        var gravado = Gravado();
        Assert.Equal(40m, gravado.PrecoAtual);
        Assert.Equal("Petrobras", gravado.Empresa);
        Assert.Equal("Petróleo", gravado.Tipo_Setor);
        Assert.Equal(5m, gravado.VALUATION_P_L);
        Assert.Equal("FALSA", gravado.Fonte);
        Assert.True(gravado.AtualizadoEm > Marco);
    }

    /// <summary>
    /// Um campo declarado que vem vazio apaga o valor gravado.
    /// </summary>
    [Fact]
    public async Task CampoFornecidoEmBrancoApagaOValor()
    {
        GravarPetr4();
        var fonte = new FonteFalsa(
            [nameof(Ticker_Model.VALUATION_P_L)],
            new Ticker_Model { Ticker = "PETR4" });

        await Importar(fonte);

        Assert.Null(Gravado().VALUATION_P_L);
    }

    /// <summary>
    /// Sem preço entre os campos declarados, preço e data não mudam.
    /// </summary>
    [Fact]
    public async Task SemPrecoNaFonte_ADataNaoMuda()
    {
        GravarPetr4();
        var fonte = new FonteFalsa(
            [nameof(Ticker_Model.VALUATION_P_L)],
            new Ticker_Model { Ticker = "PETR4", VALUATION_P_L = 7m, PrecoAtual = 99m });

        await Importar(fonte);

        var gravado = Gravado();
        Assert.Equal(30m, gravado.PrecoAtual);
        Assert.Equal(Marco, gravado.AtualizadoEm);
        Assert.Equal("FALSA", gravado.Fonte);
    }

    /// <summary>
    /// Uma fonte sem nome nem preço cria o ticker com textos vazios e sem data.
    /// </summary>
    [Fact]
    public async Task TickerNovoSemNomeNemPreco_EhCriadoSemData()
    {
        var fonte = new FonteFalsa(
            [nameof(Ticker_Model.VALUATION_P_L)],
            new Ticker_Model { Ticker = " vale3 ", VALUATION_P_L = 4m });

        var resumo = await Importar(fonte);

        Assert.Equal(1, resumo.Inseridos);
        var gravado = Gravado();
        Assert.Equal("VALE3", gravado.Ticker);
        Assert.Equal(string.Empty, gravado.Empresa);
        Assert.Equal(4m, gravado.VALUATION_P_L);
        Assert.Null(gravado.AtualizadoEm);
    }

    /// <summary>
    /// A falha de um item vai para o resumo sem interromper a importação.
    /// </summary>
    [Fact]
    public async Task ItemComFalhaEhRegistradoEOsDemaisSeguem()
    {
        var fonte = new FonteFalsa(
            [nameof(Ticker_Model.PrecoAtual)],
            new Ticker_Model { Ticker = "VALE3", PrecoAtual = 50m }) { TickerComFalha = "ERRO3" };

        var resumo = await Importar(fonte);

        Assert.Equal("ERRO3", Assert.Single(resumo.Erros).Ticker);
        Assert.Equal(1, resumo.Inseridos);
    }

    /// <summary>
    /// A consulta de um ticker exige autorização para substituir e mantém o nome.
    /// </summary>
    [Fact]
    public void ConsultaMantemONomeJaGravado()
    {
        GravarPetr4();
        var fonte = new FonteFalsa([nameof(Ticker_Model.Empresa), nameof(Ticker_Model.PrecoAtual)]);
        var lido = new Ticker_Model { Ticker = "PETR4", Empresa = "Petróleo Brasileiro S.A.", PrecoAtual = 41m };

        using (var contexto = NovoContexto())
        {
            Assert.Equal(ResultadoGravacaoTickerManual.JaExiste,
                CadastroManualDeTicker.GravarDaFonte(contexto, lido, fonte, substituirExistente: false));
            Assert.Equal(ResultadoGravacaoTickerManual.Atualizado,
                CadastroManualDeTicker.GravarDaFonte(contexto, lido, fonte, substituirExistente: true));
        }

        var gravado = Gravado();
        Assert.Equal("Petrobras", gravado.Empresa);
        Assert.Equal(41m, gravado.PrecoAtual);
        Assert.Equal("FALSA", gravado.Fonte);
    }

    /// <summary>
    /// O Investidor10 declara o preço e apenas propriedades existentes.
    /// </summary>
    [Theory]
    [InlineData(Tipo_Ativo_Model.IdAcao)]
    [InlineData(Tipo_Ativo_Model.IdFii)]
    public void Investidor10DeclaraPrecoESoCamposQueExistem(int tipo)
    {
        var campos = new FonteInvestidor10().CamposFornecidos(tipo);

        Assert.Contains(nameof(Ticker_Model.PrecoAtual), campos);
        Assert.All(campos, campo => Assert.NotNull(typeof(Ticker_Model).GetProperty(campo)));
    }

    /// <summary>
    /// A fonte escolhida é salva; um código desconhecido vira a fonte padrão.
    /// </summary>
    [Fact]
    public void ConfiguracaoLembraAFonteETrocaUmaDesconhecidaPelaPadrao()
    {
        var pasta = Directory.CreateTempSubdirectory("fonte").FullName;
        try
        {
            var servico = new ConfiguracaoTickersService(Path.Combine(pasta, "configuracoes.json"));

            servico.Salvar(new ConfiguracaoTickers { Fonte = CatalogoDeFontes.Padrao.Codigo });
            Assert.Equal(FonteTicker.Investidor10, servico.Carregar().Fonte);

            servico.Salvar(new ConfiguracaoTickers { Fonte = "NAO_EXISTE" });
            Assert.Equal(CatalogoDeFontes.Padrao.Codigo, servico.Carregar().Fonte);
        }
        finally
        {
            Directory.Delete(pasta, recursive: true);
        }
    }

    /// <summary>
    /// Fonte que devolve os tickers informados e declara os campos informados.
    /// </summary>
    private sealed class FonteFalsa : IFonteDeTickers, ILeituraDeTickers
    {
        private readonly string[] _campos;
        private readonly Ticker_Model[] _tickers;

        /// <summary>
        /// Cria a fonte.
        /// </summary>
        /// <param name="campos">Campos que ela declara fornecer.</param>
        /// <param name="tickers">Tickers que ela lê.</param>
        public FonteFalsa(string[] campos, params Ticker_Model[] tickers)
        {
            _campos = campos;
            _tickers = tickers;
        }

        /// <summary>Código de um item cuja leitura falha; <c>null</c> para nenhum.</summary>
        public string? TickerComFalha { get; init; }

        /// <summary>Código gravado pela fonte falsa.</summary>
        public string Codigo => "FALSA";

        /// <summary>Nome exibido.</summary>
        public string Nome => "Fonte falsa";

        /// <summary>Só ações.</summary>
        public IReadOnlyCollection<int> TiposAtendidos => [Tipo_Ativo_Model.IdAcao];

        /// <inheritdoc />
        public IReadOnlyCollection<string> CamposFornecidos(int tipo) => _campos;

        /// <inheritdoc />
        public ILeituraDeTickers AbrirLeitura() => this;

        /// <inheritdoc />
        public Task<IReadOnlyList<ItemDeFonte>> ListarAsync(
            int tipo, IProgress<int>? encontrados = null, CancellationToken cancelamento = default)
        {
            var itens = _tickers.Select(t => new ItemDeFonte(t.Ticker, _ => Task.FromResult(t))).ToList();
            if (TickerComFalha is not null)
                itens.Insert(0, new ItemDeFonte(TickerComFalha,
                    _ => Task.FromException<Ticker_Model>(new InvalidDataException("Linha inválida."))));

            return Task.FromResult<IReadOnlyList<ItemDeFonte>>(itens);
        }

        /// <summary>
        /// Não há recursos a liberar.
        /// </summary>
        public void Dispose()
        {
        }
    }
}
