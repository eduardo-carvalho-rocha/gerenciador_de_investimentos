using HtmlAgilityPack;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;

namespace GerenciadorDeInvestimentos.Tests;

public class LeitorDetalheAcaoTests
{
    /// <summary>
    /// Os cartões da página preenchem propriedades que estão entre os campos declarados.
    /// </summary>
    [Fact]
    public void LeOsIndicadoresDosCartoesEDeclaraOsCamposPreenchidos()
    {
        var documento = new HtmlDocument();
        documento.LoadHtml(@"<html><body><div class='indicator-groups'>
            <article class='indicator-card'><div class='indicator-card-title'>P/L</div>
              <div class='indicator-card-value'><span>5,50</span></div></article>
            <article class='indicator-card'><div class='indicator-card-title'>Dívida Líquida / EBITDA</div>
              <div class='indicator-card-value'><span>1,25</span></div></article>
          </div></body></html>");

        var ticker = LeitorDetalheAcaoInvestidor10.ExtrairDados(
            documento, new ItemListaTicker("PETR4", "Petrobras", Tipo_Ativo_Model.IdAcao));

        Assert.Equal(5.50m, ticker.VALUATION_P_L);
        Assert.Equal(1.25m, ticker.ENDIVIDAMENTO_Divida_Liquida_EBITDA);
        Assert.Contains(nameof(Ticker_Model.VALUATION_P_L), LeitorDetalheAcaoInvestidor10.CamposLidos);
        Assert.Contains(nameof(Ticker_Model.ENDIVIDAMENTO_Divida_Liquida_EBITDA), LeitorDetalheAcaoInvestidor10.CamposLidos);
    }
}
