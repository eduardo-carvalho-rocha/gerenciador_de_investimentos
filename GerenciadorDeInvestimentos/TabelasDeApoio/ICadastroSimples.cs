using System.Globalization;
using GerenciadorDeInvestimentos.Cadastro;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.TabelasDeApoio;

/// <summary>
/// Uma linha de uma tabela de apoio mantida em <see cref="PainelDeCadastroSimples"/>.
/// </summary>
/// <param name="Id">Id do registro.</param>
/// <param name="Nome">Nome do registro.</param>
/// <param name="Oculto">Verdadeiro se o registro está oculto.</param>
/// <param name="Opcao">Posição, em <see cref="ICadastroSimples.Opcoes"/>, da escolha extra do registro; 0 se a tabela não tem.</param>
/// <param name="TextoOpcao">Texto da escolha extra, mostrado numa coluna; vazio se a tabela não tem.</param>
/// <param name="PercentualAlvo">Percentual alvo; 0 se a tabela não for <see cref="ICadastroComPercentualECor"/>.</param>
/// <param name="Cor">Cor "#RRGGBB"; vazia se a tabela não for <see cref="ICadastroComPercentualECor"/>.</param>
public sealed record ItemDeCadastro(
    int Id, string Nome, bool Oculto, int Opcao = 0, string TextoOpcao = "",
    decimal PercentualAlvo = 0, string Cor = "");

/// <summary>
/// Tabela de apoio cujos registros têm também um percentual alvo, editado na própria célula, e uma cor.
/// </summary>
public interface ICadastroComPercentualECor : ICadastroSimples
{
    /// <summary>
    /// Grava o percentual alvo de um registro.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do registro.</param>
    /// <param name="texto">O que o usuário digitou.</param>
    /// <returns><c>null</c> se foi gravado; senão, o motivo da recusa, já pronto para mostrar ao usuário.</returns>
    string? DefinirPercentualAlvo(GerenciadorDeInvestimentos_DBContext contexto, int id, string texto);

    /// <summary>
    /// Grava a cor de um registro.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do registro.</param>
    /// <param name="cor">Cor no formato "#RRGGBB".</param>
    void DefinirCor(GerenciadorDeInvestimentos_DBContext contexto, int id, string cor);
}

/// <summary>
/// O que uma tabela de apoio com nome, ocultar e excluir oferece ao <see cref="PainelDeCadastroSimples"/>.
/// Uma tabela nova só precisa de uma classe como esta e de um painel no menu de <see cref="AbaConfiguracoes"/>.
/// </summary>
public interface ICadastroSimples
{
    /// <summary>
    /// Como o registro é chamado nos textos, no singular e em minúsculas (ex.: "corretora").
    /// </summary>
    string Entidade { get; }

    /// <summary>
    /// Verdadeiro se <see cref="Entidade"/> é feminina, para concordar "a", "oculta" e "reexibi-la".
    /// </summary>
    bool Feminino { get; }

    /// <summary>
    /// As escolhas extras que cada registro tem além do nome (a natureza de um Custo, por exemplo), na ordem em
    /// que aparecem. Vazia se a tabela não tem nenhuma.
    /// </summary>
    IReadOnlyList<string> Opcoes => Array.Empty<string>();

    /// <summary>
    /// Título da coluna e do campo da escolha extra (ex.: "Natureza"); vazio se a tabela não tem.
    /// </summary>
    string TituloDaOpcao => string.Empty;

    /// <summary>
    /// Lista os registros em ordem alfabética (ou na de criação, conforme a tabela).
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="incluirOcultos">Verdadeiro para trazer também os ocultos.</param>
    /// <returns>Os registros; lista vazia se não houver nenhum.</returns>
    List<ItemDeCadastro> Listar(GerenciadorDeInvestimentos_DBContext contexto, bool incluirOcultos);

    /// <summary>
    /// Procura o registro com um nome, ignorando maiúsculas e espaços nas pontas, inclusive entre os ocultos.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nome">Nome procurado.</param>
    /// <param name="ignorarId">Id a desconsiderar (o registro que está sendo renomeado); -1 para nenhum.</param>
    /// <returns>O registro, ou <c>null</c> se nenhum tiver o nome.</returns>
    ItemDeCadastro? BuscarPorNome(GerenciadorDeInvestimentos_DBContext contexto, string nome, int ignorarId);

    /// <summary>
    /// Cadastra um registro visível.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nome">Nome a gravar.</param>
    /// <param name="opcao">Posição em <see cref="Opcoes"/> da escolha extra; ignorada se a tabela não tem.</param>
    /// <returns>Se foi gravado ou por que foi recusado.</returns>
    ResultadoCadastro Adicionar(GerenciadorDeInvestimentos_DBContext contexto, string nome, int opcao);

    /// <summary>
    /// Troca o nome de um registro.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do registro.</param>
    /// <param name="nome">Novo nome.</param>
    /// <param name="opcao">Posição em <see cref="Opcoes"/> da escolha extra; ignorada se a tabela não tem.</param>
    /// <returns>Se foi gravado ou por que foi recusado.</returns>
    ResultadoCadastro Renomear(GerenciadorDeInvestimentos_DBContext contexto, int id, string nome, int opcao);

    /// <summary>
    /// Oculta ou reexibe um registro.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do registro.</param>
    /// <param name="oculto">Verdadeiro para ocultar, falso para reexibir.</param>
    void DefinirOculto(GerenciadorDeInvestimentos_DBContext contexto, int id, bool oculto);

    /// <summary>
    /// Apaga um registro, se for permitido.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do registro.</param>
    /// <returns><c>null</c> se foi apagado; senão, o motivo da recusa, já pronto para mostrar ao usuário.</returns>
    string? Excluir(GerenciadorDeInvestimentos_DBContext contexto, int id);
}

/// <summary>
/// Corretoras como tabela de apoio.
/// </summary>
public sealed class CadastroSimplesDeCorretora : ICadastroSimples
{
    /// <inheritdoc />
    public string Entidade => "corretora";

    /// <inheritdoc />
    public bool Feminino => true;

    /// <inheritdoc />
    public List<ItemDeCadastro> Listar(GerenciadorDeInvestimentos_DBContext contexto, bool incluirOcultos) =>
        CadastroDeCorretora.Listar(contexto, incluirOcultos).Select(Converter).ToList();

    /// <inheritdoc />
    public ItemDeCadastro? BuscarPorNome(GerenciadorDeInvestimentos_DBContext contexto, string nome, int ignorarId) =>
        CadastroDeCorretora.BuscarPorNome(contexto, nome, ignorarId) is { } corretora ? Converter(corretora) : null;

    /// <inheritdoc />
    public ResultadoCadastro Adicionar(GerenciadorDeInvestimentos_DBContext contexto, string nome, int opcao) =>
        CadastroDeCorretora.Adicionar(contexto, nome);

    /// <inheritdoc />
    public ResultadoCadastro Renomear(GerenciadorDeInvestimentos_DBContext contexto, int id, string nome, int opcao) =>
        CadastroDeCorretora.Renomear(contexto, id, nome);

    /// <inheritdoc />
    public void DefinirOculto(GerenciadorDeInvestimentos_DBContext contexto, int id, bool oculto) =>
        CadastroDeCorretora.DefinirOculta(contexto, id, oculto);

    /// <inheritdoc />
    public string? Excluir(GerenciadorDeInvestimentos_DBContext contexto, int id)
    {
        return CadastroDeCorretora.Excluir(contexto, id)
            ? null
            : "A corretora não pode ser excluída: há notas de corretagem dela. Use Ocultar para tirá-la das listas.";
    }

    /// <summary>
    /// Converte uma corretora na linha exibida.
    /// </summary>
    /// <param name="corretora">Corretora lida do banco.</param>
    /// <returns>A linha correspondente.</returns>
    private static ItemDeCadastro Converter(Corretora_Model corretora) =>
        new(corretora.Id, corretora.Nome, corretora.Oculta);
}

/// <summary>
/// Tipos de ativo como tabela de apoio. Ações e FIIs não podem ser excluídos, e um tipo em uso também não.
/// </summary>
public sealed class CadastroSimplesDeTipoAtivo : ICadastroComPercentualECor
{
    /// <inheritdoc />
    public string? DefinirPercentualAlvo(GerenciadorDeInvestimentos_DBContext contexto, int id, string texto)
    {
        if (CadastroDeTipoAtivo.LerPercentual(texto) is not { } percentual)
            return $"\"{texto}\" não é um percentual. Use vírgula nas casas decimais, como 12,50.";

        var (resultado, livre) = CadastroDeTipoAtivo.DefinirPercentualAlvo(contexto, id, percentual);

        return resultado switch
        {
            ResultadoPercentualAlvo.Negativo => "O percentual alvo não pode ser negativo.",
            ResultadoPercentualAlvo.AcimaDoLivre =>
                "A soma dos percentuais alvo não pode passar de 100%. "
                + $"Este tipo pode ter no máximo {livre.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"))}%.",
            ResultadoPercentualAlvo.Oculto => "Um tipo oculto não tem percentual alvo. Reexiba o tipo antes.",
            _ => null
        };
    }

    /// <inheritdoc />
    public void DefinirCor(GerenciadorDeInvestimentos_DBContext contexto, int id, string cor) =>
        CadastroDeTipoAtivo.DefinirCor(contexto, id, cor);

    /// <inheritdoc />
    public string Entidade => "tipo de ativo";

    /// <inheritdoc />
    public bool Feminino => false;

    /// <inheritdoc />
    public List<ItemDeCadastro> Listar(GerenciadorDeInvestimentos_DBContext contexto, bool incluirOcultos) =>
        CadastroDeTipoAtivo.Listar(contexto, incluirOcultos).Select(Converter).ToList();

    /// <inheritdoc />
    public ItemDeCadastro? BuscarPorNome(GerenciadorDeInvestimentos_DBContext contexto, string nome, int ignorarId) =>
        CadastroDeTipoAtivo.BuscarPorNome(contexto, nome, ignorarId) is { } tipo ? Converter(tipo) : null;

    /// <inheritdoc />
    public ResultadoCadastro Adicionar(GerenciadorDeInvestimentos_DBContext contexto, string nome, int opcao) =>
        CadastroDeTipoAtivo.Adicionar(contexto, nome);

    /// <inheritdoc />
    public ResultadoCadastro Renomear(GerenciadorDeInvestimentos_DBContext contexto, int id, string nome, int opcao) =>
        CadastroDeTipoAtivo.Renomear(contexto, id, nome);

    /// <inheritdoc />
    public void DefinirOculto(GerenciadorDeInvestimentos_DBContext contexto, int id, bool oculto) =>
        CadastroDeTipoAtivo.DefinirOculto(contexto, id, oculto);

    /// <inheritdoc />
    public string? Excluir(GerenciadorDeInvestimentos_DBContext contexto, int id)
    {
        var nome = CadastroDeTipoAtivo.Obter(contexto, id)?.Nome ?? string.Empty;
        var (tickers, posicoes) = CadastroDeTipoAtivo.ContarUso(contexto, id);

        return CadastroDeTipoAtivo.Excluir(contexto, id) switch
        {
            ResultadoExclusaoTipoAtivo.Fixo =>
                $"\"{nome}\" não pode ser excluído: a importação depende dele. Se não quiser vê-lo, use Ocultar.",
            ResultadoExclusaoTipoAtivo.EmUso =>
                $"\"{nome}\" não pode ser excluído: há {tickers} ticker(s) e {posicoes} posição(ões) deste tipo. "
                + "Use Ocultar para tirá-lo das listas sem perder nada.",
            _ => null
        };
    }

    /// <summary>
    /// Converte um tipo na linha exibida.
    /// </summary>
    /// <param name="tipo">Tipo lido do banco.</param>
    /// <returns>A linha correspondente.</returns>
    private static ItemDeCadastro Converter(Tipo_Ativo_Model tipo) =>
        new(tipo.Id, tipo.Nome, tipo.Oculto, PercentualAlvo: tipo.PercentualAlvo, Cor: tipo.Cor);
}

/// <summary>
/// Custos da nota de corretagem como tabela de apoio. A escolha extra é a natureza: Débito ou Crédito.
/// </summary>
public sealed class CadastroSimplesDeCusto : ICadastroSimples
{
    /// <inheritdoc />
    public string Entidade => "custo da nota";

    /// <inheritdoc />
    public bool Feminino => false;

    /// <inheritdoc />
    public IReadOnlyList<string> Opcoes => ["Débito", "Crédito"];

    /// <inheritdoc />
    public string TituloDaOpcao => "Natureza";

    /// <inheritdoc />
    public List<ItemDeCadastro> Listar(GerenciadorDeInvestimentos_DBContext contexto, bool incluirOcultos) =>
        CadastroDeCusto.Listar(contexto, incluirOcultos).Select(Converter).ToList();

    /// <inheritdoc />
    public ItemDeCadastro? BuscarPorNome(GerenciadorDeInvestimentos_DBContext contexto, string nome, int ignorarId) =>
        CadastroDeCusto.BuscarPorNome(contexto, nome, ignorarId) is { } custo ? Converter(custo) : null;

    /// <inheritdoc />
    public ResultadoCadastro Adicionar(GerenciadorDeInvestimentos_DBContext contexto, string nome, int opcao) =>
        CadastroDeCusto.Adicionar(contexto, nome, ParaNatureza(opcao));

    /// <inheritdoc />
    public ResultadoCadastro Renomear(GerenciadorDeInvestimentos_DBContext contexto, int id, string nome, int opcao) =>
        CadastroDeCusto.Atualizar(contexto, id, nome, ParaNatureza(opcao));

    /// <inheritdoc />
    public void DefinirOculto(GerenciadorDeInvestimentos_DBContext contexto, int id, bool oculto) =>
        CadastroDeCusto.DefinirOculto(contexto, id, oculto);

    /// <inheritdoc />
    public string? Excluir(GerenciadorDeInvestimentos_DBContext contexto, int id)
    {
        var uso = CadastroDeCusto.ContarUso(contexto, id);

        return CadastroDeCusto.Excluir(contexto, id) == ResultadoExclusaoCusto.EmUso
            ? $"O custo não pode ser excluído: há {uso} nota(s) de corretagem que o usam. Use Ocultar para não oferecê-lo às notas novas."
            : null;
    }

    /// <summary>
    /// Converte a posição escolhida na lista de opções na natureza do Custo.
    /// </summary>
    /// <param name="opcao">0 para Débito, 1 para Crédito.</param>
    /// <returns>A natureza correspondente.</returns>
    private static TipoOperacaoCusto ParaNatureza(int opcao) =>
        opcao == 1 ? TipoOperacaoCusto.Credito : TipoOperacaoCusto.Debito;

    /// <summary>
    /// Converte um Custo na linha exibida.
    /// </summary>
    /// <param name="custo">Custo lido do banco.</param>
    /// <returns>A linha correspondente.</returns>
    private static ItemDeCadastro Converter(NotaCorretagem_CustoComum_Model custo)
    {
        var opcao = custo.TipoOperacao == TipoOperacaoCusto.Credito ? 1 : 0;
        return new ItemDeCadastro(custo.Id, custo.Nome, custo.Oculto, opcao, opcao == 1 ? "Crédito" : "Débito");
    }
}
