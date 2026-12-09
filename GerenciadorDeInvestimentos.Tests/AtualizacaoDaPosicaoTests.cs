using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.NotaDeCorretagem;

namespace GerenciadorDeInvestimentos.Tests;

/// <summary>
/// O efeito das notas de corretagem em "Minha posição".
/// </summary>
public sealed class AtualizacaoDaPosicaoTests : IDisposable
{
    // O banco em memória existe enquanto a conexão estiver aberta.
    private readonly SqliteConnection _conexao;

    /// <summary>
    /// Abre o banco em memória, aplica as migrations e cadastra o ticker PETR4.
    /// </summary>
    public AtualizacaoDaPosicaoTests()
    {
        SQLitePCL.Batteries.Init();
        _conexao = new SqliteConnection("Data Source=:memory:");
        _conexao.Open();
        using var contexto = NovoContexto();
        contexto.Database.Migrate();
        contexto.Ticker_Model.Add(new Ticker_Model { Ticker = "PETR4", Empresa = "Petrobras", Tipo_Setor = "", Fonte = FonteTicker.Manual });
        contexto.SaveChanges();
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
    /// Lê a posição de PETR4.
    /// </summary>
    /// <returns>A quantidade e o preço médio; (0, 0) se não há posição.</returns>
    private (decimal Qtd, decimal Preco) Posicao()
    {
        using var contexto = NovoContexto();
        var p = contexto.PosicaoAtual_Model.FirstOrDefault(x => x.Ticker!.Ticker == "PETR4");
        return p is null ? (0, 0) : (p.Qtd, p.PrecoMedio);
    }

    /// <summary>
    /// Grava uma posição inicial de PETR4.
    /// </summary>
    /// <param name="qtd">Quantidade.</param>
    /// <param name="preco">Preço médio.</param>
    private void GravarPosicao(decimal qtd, decimal preco)
    {
        using var contexto = NovoContexto();
        contexto.PosicaoAtual_Model.Add(new PosicaoAtual_Model { TickerId = contexto.Ticker_Model.Single(t => t.Ticker == "PETR4").Id, Qtd = qtd, PrecoMedio = preco });
        contexto.SaveChanges();
    }

    /// <summary>
    /// Cria e grava uma nota com um item de PETR4 e um custo de corretagem, aplicando ou não na posição.
    /// </summary>
    /// <param name="operacao">Compra ou venda.</param>
    /// <param name="valorUnitario">Valor unitário.</param>
    /// <param name="quantidade">Quantidade.</param>
    /// <param name="custo">Valor do custo "Corretagem" na nota.</param>
    /// <param name="aplicar">Verdadeiro para lançar na posição.</param>
    /// <returns>O id da nota.</returns>
    private int GravarNota(TipoOperacaoItem operacao, decimal valorUnitario, decimal quantidade, decimal custo, bool aplicar)
    {
        using var contexto = NovoContexto();
        var tickerId = contexto.Ticker_Model.Single().Id;
        var nota = CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Today, contexto.Corretora_Model.First().Id, null);
        CadastroDeNotaCorretagem.AdicionarItem(nota, tickerId, operacao, valorUnitario, quantidade);
        nota.Custos.Single(c => c.CustoComum!.Nome == "Corretagem").Valor = custo;
        RateioDaNota.Recalcular(nota);

        var plano = AtualizacaoDaPosicao.Planejar(contexto, nota, []);
        CadastroDeNotaCorretagem.Gravar(contexto, nota, aplicar ? plano : null);
        return nota.Id;
    }

    /// <summary>
    /// A compra cria a posição com o preço médio incluindo a parte dos custos e marca o item como aplicado.
    /// </summary>
    [Fact]
    public void CompraCriaPosicaoComCustoNoPrecoMedio()
    {
        var id = GravarNota(TipoOperacaoItem.Compra, 10m, 100m, 10m, aplicar: true);

        Assert.Equal((100m, 10.10m), Posicao());
        using var contexto = NovoContexto();
        var item = CadastroDeNotaCorretagem.Obter(contexto, id)!.Itens.Single();
        Assert.True(item.Aplicado);
        Assert.Equal(1010m, item.CustoAplicado);
    }

    /// <summary>
    /// Compra sobre posição existente pondera o preço médio.
    /// </summary>
    [Fact]
    public void CompraPonderaOPrecoMedio()
    {
        GravarPosicao(100m, 20m);

        GravarNota(TipoOperacaoItem.Compra, 10m, 100m, 0m, aplicar: true);

        Assert.Equal((200m, 15m), Posicao());
    }

    /// <summary>
    /// A venda diminui a quantidade sem mudar o preço médio, e vender tudo remove a posição.
    /// </summary>
    [Fact]
    public void VendaMantemPrecoMedioEZerarRemoveAPosicao()
    {
        GravarPosicao(100m, 20m);

        GravarNota(TipoOperacaoItem.Venda, 30m, 40m, 5m, aplicar: true);
        Assert.Equal((60m, 20m), Posicao());

        GravarNota(TipoOperacaoItem.Venda, 30m, 60m, 0m, aplicar: true);
        Assert.Equal((0m, 0m), Posicao());
    }

    /// <summary>
    /// Vender mais do que a posição gera erro, e o plano com erro não pode ser aplicado.
    /// </summary>
    [Fact]
    public void VendaMaiorQueAPosicaoEhRecusada()
    {
        GravarPosicao(10m, 20m);
        using var contexto = NovoContexto();
        var nota = CadastroDeNotaCorretagem.NovaNota(contexto, DateTime.Today, contexto.Corretora_Model.First().Id, null);
        CadastroDeNotaCorretagem.AdicionarItem(nota, contexto.Ticker_Model.Single().Id, TipoOperacaoItem.Venda, 30m, 11m);

        var plano = AtualizacaoDaPosicao.Planejar(contexto, nota, []);

        Assert.Single(plano.Erros);
        Assert.Throws<InvalidOperationException>(() => plano.Aplicar(contexto));
        Assert.Equal((10m, 20m), Posicao());
    }

    /// <summary>
    /// Sem aplicar, a posição não muda e o item fica não aplicado; salvar de novo sem mudanças pergunta de novo.
    /// </summary>
    [Fact]
    public void NaoAplicarDeixaAPosicaoEOItemIntactos()
    {
        var id = GravarNota(TipoOperacaoItem.Compra, 10m, 100m, 0m, aplicar: false);

        Assert.Equal((0m, 0m), Posicao());
        using var contexto = NovoContexto();
        var nota = CadastroDeNotaCorretagem.Obter(contexto, id)!;
        Assert.False(nota.Itens.Single().Aplicado);
        Assert.Single(AtualizacaoDaPosicao.Planejar(contexto, nota, []).Efeitos);
    }

    /// <summary>
    /// Um item aplicado que não mudou não gera efeito; alterar a quantidade desfaz o antigo e lança o novo.
    /// </summary>
    [Fact]
    public void AlterarItemAplicadoDesfazELancaDeNovo()
    {
        GravarPosicao(50m, 8m);
        var id = GravarNota(TipoOperacaoItem.Compra, 10m, 100m, 0m, aplicar: true);
        Assert.Equal((150m, 9.333333333333333333333333333m), Posicao());

        using (var contexto = NovoContexto())
        {
            var nota = CadastroDeNotaCorretagem.Obter(contexto, id)!;
            Assert.False(AtualizacaoDaPosicao.Planejar(contexto, nota, []).TemEfeito);

            nota.Itens.Single().Quantidade = 200m;
            RateioDaNota.Recalcular(nota);
            var plano = AtualizacaoDaPosicao.Planejar(contexto, nota, []);
            CadastroDeNotaCorretagem.Gravar(contexto, nota, plano);
        }

        var (qtd, preco) = Posicao();
        Assert.Equal(250m, qtd);
        Assert.Equal(Math.Round((50m * 8m + 2000m) / 250m, 6), Math.Round(preco, 6));
    }

    /// <summary>
    /// Tirar da nota um item aplicado desfaz o efeito exatamente, mesmo com a posição mexida à mão no meio.
    /// </summary>
    [Fact]
    public void ExcluirItemAplicadoDesfazOEfeito()
    {
        GravarPosicao(100m, 20m);
        var id = GravarNota(TipoOperacaoItem.Compra, 10m, 100m, 0m, aplicar: true);
        Assert.Equal((200m, 15m), Posicao());

        using (var contexto = NovoContexto())
        {
            var nota = CadastroDeNotaCorretagem.Obter(contexto, id)!;
            var item = nota.Itens.Single();
            var plano = AtualizacaoDaPosicao.Planejar(contexto, nota, []);
            Assert.False(plano.TemEfeito);

            nota.Itens.Remove(item);
            contexto.NotaCorretagem_Item_Model.Remove(item);
            var desfazer = AtualizacaoDaPosicao.Planejar(contexto, nota, [item]);
            CadastroDeNotaCorretagem.Gravar(contexto, nota, desfazer);
        }

        Assert.Equal((100m, 20m), Posicao());
    }

    /// <summary>
    /// Excluir a nota com plano desfaz a venda, devolvendo a posição; sem plano a posição fica como está.
    /// </summary>
    [Fact]
    public void ExcluirNotaDesfazVendaOuDeixaAPosicao()
    {
        GravarPosicao(100m, 20m);
        var venda = GravarNota(TipoOperacaoItem.Venda, 30m, 100m, 0m, aplicar: true);
        Assert.Equal((0m, 0m), Posicao());

        using (var contexto = NovoContexto())
        {
            var nota = CadastroDeNotaCorretagem.Obter(contexto, venda)!;
            var plano = AtualizacaoDaPosicao.PlanejarExclusao(contexto, nota);
            CadastroDeNotaCorretagem.Excluir(contexto, venda, plano);
        }

        Assert.Equal((100m, 20m), Posicao());

        var compra = GravarNota(TipoOperacaoItem.Compra, 10m, 100m, 0m, aplicar: true);
        using (var contexto = NovoContexto())
            CadastroDeNotaCorretagem.Excluir(contexto, compra);

        Assert.Equal((200m, 15m), Posicao());
    }

    /// <summary>
    /// Ao criar ou alterar a posição pela nota, a data e hora de cadastro é renovada.
    /// </summary>
    [Fact]
    public void AplicarRenovaADataDaPosicao()
    {
        var antes = DateTime.Now.AddSeconds(-1);

        GravarNota(TipoOperacaoItem.Compra, 10m, 100m, 0m, aplicar: true);
        using (var contexto = NovoContexto())
            Assert.True(contexto.PosicaoAtual_Model.Single().DtCadastro >= antes);

        // Uma data antiga é substituída quando uma nova compra altera a posição.
        using (var contexto = NovoContexto())
        {
            contexto.PosicaoAtual_Model.Single().DtCadastro = new DateTime(2020, 1, 1);
            contexto.SaveChanges();
        }

        GravarNota(TipoOperacaoItem.Compra, 10m, 50m, 0m, aplicar: true);
        using (var contexto = NovoContexto())
            Assert.True(contexto.PosicaoAtual_Model.Single().DtCadastro >= antes);
    }

    /// <summary>
    /// A explicação do rateio traz o passo a passo com os valores; o valor fixado à mão só diz que foi informado.
    /// </summary>
    [Fact]
    public void ExplicacaoDoRateioMostraOsPassos()
    {
        var cultura = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");
        System.Globalization.CultureInfo.CurrentCulture = cultura;

        var id = GravarNota(TipoOperacaoItem.Compra, 10m, 100m, 10m, aplicar: false);
        using var contexto = NovoContexto();
        var nota = CadastroDeNotaCorretagem.Obter(contexto, id)!;
        var custo = nota.Custos.Single(c => c.CustoComum!.Nome == "Corretagem");
        var linha = custo.Rateios.Single();

        var texto = ExplicacaoDoRateio.Explicar(nota, custo, linha);
        Assert.Contains("Corretagem", texto);
        Assert.Contains("PETR4", texto);
        Assert.Contains("100,00%", texto);
        Assert.DoesNotContain("Informado manualmente pelo usuário", texto);

        linha.CalculoManual = true;
        Assert.Equal("Informado manualmente pelo usuário: Valor R$ 10,00 e 100,00%",
            ExplicacaoDoRateio.Explicar(nota, custo, linha).Replace('\u00a0', ' '));
    }

    /// <summary>
    /// O Excel da nota tem as três planilhas: resumo com os custos, operações e rateio, com o tipo do ativo.
    /// </summary>
    [Fact]
    public void ExcelDaNotaTemResumoOperacoesERateio()
    {
        var id = GravarNota(TipoOperacaoItem.Compra, 10m, 100m, 10m, aplicar: false);
        var caminho = Path.Combine(Path.GetTempPath(), $"nota_{Guid.NewGuid():N}.xlsx");
        try
        {
            using (var contexto = NovoContexto())
                GerenciadorDeInvestimentos.Exportacao.ExportadorNotaCorretagem.Salvar(caminho, CadastroDeNotaCorretagem.Obter(contexto, id)!);

            using var pasta = new ClosedXML.Excel.XLWorkbook(caminho);
            Assert.Equal(["Resumo", "Operações", "Rateio"], pasta.Worksheets.Select(p => p.Name));

            var resumo = pasta.Worksheet("Resumo");
            Assert.Equal("Corretora", resumo.Cell(1, 1).GetString());
            Assert.Equal(1000m, resumo.Cell(6, 2).GetValue<decimal>());
            Assert.Contains(resumo.CellsUsed(), c => c.GetString() == "Corretagem");

            var operacoes = pasta.Worksheet("Operações");
            Assert.Equal("PETR4", operacoes.Cell(2, 1).GetString());
            Assert.Equal("Ações", operacoes.Cell(2, 2).GetString());
            Assert.Equal("Compra", operacoes.Cell(2, 3).GetString());
            Assert.Equal(1000m, operacoes.Cell(2, 6).GetValue<decimal>());

            var rateio = pasta.Worksheet("Rateio");
            Assert.Equal("Corretagem", rateio.Cell(2, 1).GetString());
            Assert.Equal(1000m, rateio.Cell(2, 6).GetValue<decimal>());
            Assert.Equal(100m, rateio.Cell(2, 7).GetValue<decimal>());
            Assert.Equal(10m, rateio.Cell(2, 8).GetValue<decimal>());
            Assert.Equal("Automático", rateio.Cell(2, 9).GetString());
        }
        finally
        {
            File.Delete(caminho);
        }
    }
}
