using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.MinhaPosicao;

/// <summary>
/// Uma linha da tabela de "Minha posição": a posição mais os dados do ticker dela.
/// </summary>
internal sealed class LinhaDePosicao
{
    /// <summary>
    /// Monta a linha de uma posição.
    /// </summary>
    /// <param name="posicao">Posição com o ticker e o tipo de ativo dele carregados.</param>
    public LinhaDePosicao(PosicaoAtual_Model posicao)
    {
        Posicao = posicao;
        Ativo = posicao.Ticker!;
    }

    public PosicaoAtual_Model Posicao { get; }

    /// <summary>Os campos usados na busca e nos filtros, no formato que <c>FiltroDeTickers</c> entende.</summary>
    public Ticker_Model Ativo { get; }

    /// <summary>Número da linha na tela, a partir de 1.</summary>
    public int Numero { get; set; }

    public string AcaoTicker => Posicao.TickerCodigo;

    /// <summary>Nome da empresa ou do fundo; vazio se o ticker não tem nome.</summary>
    public string Nome => Ativo.Empresa;

    /// <summary>Setor (ações) ou tipo de fundo (FIIs); vazio quando não se sabe.</summary>
    public string TipoSetor => Ativo.Tipo_Setor;

    /// <summary>Nome do tipo de ativo, como aparece na tabela.</summary>
    public string TipoAtivo => Ativo.TipoAtivoNome;

    /// <summary>Id do tipo de ativo.</summary>
    public int TipoAtivoId => Ativo.TipoAtivoId;

    public decimal PrecoMedio => Posicao.PrecoMedio;

    public decimal Qtd => Posicao.Qtd;

    public decimal? TotalInvestido => Posicao.TotalInvestido;

    public DateTime? DtCadastro => Posicao.DtCadastro;
}
