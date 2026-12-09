using ClosedXML.Excel;
using GerenciadorDeInvestimentos.Configuracao;
using GerenciadorDeInvestimentos.Exportacao;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Rebalanceamento;

namespace GerenciadorDeInvestimentos.Tests;

public sealed class ConfiguracaoEExportacaoRebalanceamentoTests : IDisposable
{
    private readonly string _pasta = Directory.CreateTempSubdirectory("rebalanceamento").FullName;

    private string Caminho(string nome) => Path.Combine(_pasta, nome);

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    [Fact]
    public void CadaAbaPreservaAParteDaOutraNoMesmoArquivo()
    {
        var caminho = Caminho("configuracoes.json");
        var tickers = new ConfiguracaoTickersService(caminho);

        tickers.Salvar(new ConfiguracaoTickers { OrdenarPor = "Empresa", OrdemCrescente = false });
        new ConfiguracaoRebalanceamento
        {
            Meta = 15,
            Valor = "1.000",
            Excedente = Excedente.Vender,
            Arredondamento = Arredondamento.ParaCima,
            Larguras = { ["Empresa"] = 150 }
        }.Salvar(caminho);

        Assert.Equal("Empresa", tickers.Carregar().OrdenarPor);

        tickers.Salvar(new ConfiguracaoTickers { OrdenarPor = "Ticker" });

        var lida = ConfiguracaoRebalanceamento.Carregar(caminho);
        Assert.Equal(15, lida.Meta);
        Assert.Equal("1.000", lida.Valor);
        Assert.Equal(Excedente.Vender, lida.Excedente);
        Assert.Equal(Arredondamento.ParaCima, lida.Arredondamento);
        Assert.Equal(150, lida.Larguras["Empresa"]);
        Assert.Equal("Ticker", tickers.Carregar().OrdenarPor);
    }

    [Fact]
    public void SecaoDeAcoesSeChamaRebalanceamentoACOESELeONomeAntigo()
    {
        Assert.Equal("RebalanceamentoACOES", ConfiguracaoRebalanceamento.Secao(Tipo_Ativo_Model.IdAcao));

        var caminho = Caminho("configuracoes.json");
        File.WriteAllText(caminho, "{ \"Rebalanceamento\": { \"Meta\": 7 }, \"OrdenarPor\": \"Empresa\" }");

        // O nome antigo ainda é lido...
        var lida = ConfiguracaoRebalanceamento.Carregar(caminho);
        Assert.Equal(7, lida.Meta);

        // ...e, ao gravar, vira o novo e o antigo desaparece, sem perder o resto do arquivo.
        lida.Salvar(caminho);
        var json = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        Assert.True(json.ContainsKey("RebalanceamentoACOES"));
        Assert.False(json.ContainsKey("Rebalanceamento"));
        Assert.Equal("Empresa", json["OrdenarPor"]!.GetValue<string>());
        Assert.Equal(7, ConfiguracaoRebalanceamento.Carregar(caminho).Meta);
    }

    [Fact]
    public void TamanhoELarguraDasTelasSobrevivemAGravacaoDosTickers()
    {
        var caminho = Caminho("configuracoes.json");
        var janela = new ConfiguracaoDeJanela { Largura = 1300, Altura = 800, Colunas = { ["Itens.Ticker"] = 140, ["Rateio.X"] = 5 }, Divisores = { ["ItensCustos"] = 260, ["Ruim"] = 3 } };
        janela.Salvar("JanelaNotaDeCorretagem", caminho);

        new ConfiguracaoTickersService(caminho).Salvar(new ConfiguracaoTickers());

        var lida = ConfiguracaoDeJanela.Carregar("JanelaNotaDeCorretagem", caminho);
        Assert.Equal(1300, lida.Largura);
        Assert.Equal(800, lida.Altura);
        Assert.Equal(140, lida.Colunas["Itens.Ticker"]);
        // Largura fora dos limites é descartada.
        Assert.False(lida.Colunas.ContainsKey("Rateio.X"));
        Assert.Equal(260, lida.Divisores["ItensCustos"]);
        Assert.False(lida.Divisores.ContainsKey("Ruim"));
        Assert.Null(ConfiguracaoDeJanela.Carregar("JanelaOutra", caminho).Largura);
    }

    [Fact]
    public void AcoesEFiisTemSecoesSeparadasQueSobrevivemAGravacaoDosTickers()
    {
        var caminho = Caminho("configuracoes.json");
        new ConfiguracaoRebalanceamento { Meta = 15 }.Salvar(caminho);
        new ConfiguracaoRebalanceamento { Meta = 8 }.Salvar(caminho, Tipo_Ativo_Model.IdFii);

        new ConfiguracaoTickersService(caminho).Salvar(new ConfiguracaoTickers());

        Assert.Equal(15, ConfiguracaoRebalanceamento.Carregar(caminho).Meta);
        Assert.Equal(8, ConfiguracaoRebalanceamento.Carregar(caminho, Tipo_Ativo_Model.IdFii).Meta);
    }

    [Fact]
    public void IncorporaOArquivoAntigoEOApaga()
    {
        File.WriteAllText(Caminho("rebalanceamento.json"), """{ "Meta": 12, "Distribuicao": "VenderExcesso" }""");

        var lida = ConfiguracaoRebalanceamento.Carregar(Caminho("configuracoes.json"));

        Assert.Equal(12, lida.Meta);
        Assert.Equal(Excedente.Vender, lida.Excedente);
        Assert.False(File.Exists(Caminho("rebalanceamento.json")));
        Assert.Equal(12, ConfiguracaoRebalanceamento.Carregar(Caminho("configuracoes.json")).Meta);
    }

    [Fact]
    public void ExportaTabelaComCabecalhosAgrupadosNumerosECoresMaisOResumo()
    {
        var resultado = CalculoDeRebalanceamento.Calcular(
            [new("PETR4", "Petrobras", 10m, 1, true, 8m, 300m), new("ITUB4", "Itaú", 20m, null, true, 25m, 100m)],
            1000m, 1, Excedente.Manter, Arredondamento.ParaBaixo);
        var caminho = Caminho("saida.xlsx");

        ExportadorRebalanceamento.Salvar(caminho, resultado.Linhas, [("Meta de ações", 10), ("Valor R$", 1000m)]);

        using var pasta = new XLWorkbook(caminho);
        var tabela = pasta.Worksheet(ExportadorRebalanceamento.PlanilhaTabela);
        Assert.Equal("Atual", tabela.Cell("C1").GetString());
        Assert.Equal("Sua carteira", tabela.Cell("D1").GetString());
        Assert.True(tabela.Cell("F1").IsMerged());
        Assert.Equal("Comprar", tabela.Cell("M1").GetString());
        Assert.Equal("Vender", tabela.Cell("O1").GetString());
        Assert.Equal("Quantidade", tabela.Cell("O2").GetString());
        Assert.Equal("Após operação", tabela.Cell("R1").GetString());
        Assert.Equal("%", tabela.Cell("T2").GetString());

        // Linha 3: PETR4 (compra); linha 4: ITUB4 (venda).
        Assert.Equal("PETR4", tabela.Cell("A3").GetString());
        Assert.Equal(300, tabela.Cell("M3").GetDouble());
        Assert.True(tabela.Cell("O3").IsEmpty());
        Assert.True(tabela.Cell("M4").IsEmpty());
        Assert.Equal(100, tabela.Cell("O4").GetDouble());
        Assert.Equal(2000, tabela.Cell("P4").GetDouble());
        Assert.Equal(-20, tabela.Cell("H4").GetDouble());
        Assert.Equal(600, tabela.Cell("R3").GetDouble());
        Assert.Equal(6000, tabela.Cell("S3").GetDouble());
        Assert.True(tabela.Cell("R4").IsEmpty());
        Assert.True(tabela.Cell("S4").IsEmpty());
        Assert.True(tabela.Cell("T4").IsEmpty());
        Assert.Equal(XLColor.FromColor(System.Drawing.Color.Red).Color.ToArgb(), tabela.Cell("H4").Style.Font.FontColor.Color.ToArgb());

        var resumo = pasta.Worksheet(ExportadorRebalanceamento.PlanilhaResumo);
        Assert.Equal("Valor R$", resumo.Cell("A2").GetString());
        Assert.Equal(1000, resumo.Cell("B2").GetDouble());
    }
}
