using HtmlAgilityPack;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;

namespace GerenciadorDeInvestimentos.Tests;

public class LeitorDetalheFiiTests
{
    private const string Cartoes = @"
        <section class='cards-ticker--fii'>
          <div class='_card'><div class='_card-header'>HGLG11 COTAÇÃO</div><div class='_card-body'><span>R$ 150,00</span></div></div>
          <div class='_card'><div class='_card-header'>P/VP</div><div class='_card-body'><span>0,95</span></div></div>
        </section>";

    private static HtmlDocument Pagina(string celulas)
    {
        var documento = new HtmlDocument();
        documento.LoadHtml($"<html><body>{Cartoes}{celulas}</body></html>");
        return documento;
    }

    private static readonly ItemListaTicker Item = new("HGLG11", "CSHG Logística", Tipo_Ativo_Model.IdFii);

    [Theory]
    [InlineData("VACÂNCIA", "2,70%", 2.70)]
    [InlineData("VACANCIA", "0,00%", 0.00)]
    [InlineData("Vacância", "10,5%", 10.5)]
    public void LeAVacanciaDaCelulaDeInformacoes(string nome, string valor, double esperado)
    {
        var html = $@"<div class='cell'><div class='desc'><span class='name'> {nome} </span>
                      <div class='value'><span> {valor} </span></div></div></div>";

        var ticker = LeitorDetalheFiiInvestidor10.ExtrairDados(Pagina(html), Item);

        Assert.Equal((decimal)esperado, ticker.FII_Vacancia);
    }

    [Fact]
    public void SemCelulaDeVacancia_FicaNulo()
    {
        var html = @"<div class='cell'><div class='desc'><span class='name'>TIPO DE FUNDO</span>
                      <div class='value'><span>Fundo de Papel</span></div></div></div>";

        var ticker = LeitorDetalheFiiInvestidor10.ExtrairDados(Pagina(html), Item);

        Assert.Null(ticker.FII_Vacancia);
        Assert.Equal("Fundo de Papel", ticker.Tipo_Setor);
    }
}
