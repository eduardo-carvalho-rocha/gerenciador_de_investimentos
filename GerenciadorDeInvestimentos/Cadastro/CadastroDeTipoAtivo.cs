using System.Globalization;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Cadastro;

/// <summary>
/// O que aconteceu ao tentar excluir um tipo de ativo.
/// </summary>
public enum ResultadoExclusaoTipoAtivo
{
    /// <summary>O tipo foi apagado.</summary>
    Excluido,

    /// <summary>O tipo não existe mais: nada foi feito.</summary>
    NaoEncontrado,

    /// <summary>É Ações ou FIIs, que o programa precisa para importar: nada foi feito.</summary>
    Fixo,

    /// <summary>Há tickers ou posições do tipo: nada foi feito.</summary>
    EmUso
}

/// <summary>
/// O que aconteceu ao tentar definir o percentual alvo de um tipo de ativo.
/// </summary>
public enum ResultadoPercentualAlvo
{
    /// <summary>O percentual foi gravado.</summary>
    Gravado,

    /// <summary>O tipo não existe mais: nada foi feito.</summary>
    NaoEncontrado,

    /// <summary>O tipo está oculto e fica sempre com zero: nada foi feito.</summary>
    Oculto,

    /// <summary>O valor é negativo: nada foi feito.</summary>
    Negativo,

    /// <summary>A soma dos tipos passaria de 100: nada foi feito.</summary>
    AcimaDoLivre
}

/// <summary>
/// Consulta e grava os tipos de ativo.
/// </summary>
public static class CadastroDeTipoAtivo
{
    /// <summary>
    /// Lista os tipos na ordem de criação (Ações, FIIs e depois os do usuário).
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="incluirOcultos">Verdadeiro para trazer também os ocultos.</param>
    /// <returns>Os tipos; lista vazia se não houver nenhum.</returns>
    public static List<Tipo_Ativo_Model> Listar(GerenciadorDeInvestimentos_DBContext contexto, bool incluirOcultos) =>
        contexto.Tipo_Ativo_Model
            .AsNoTracking()
            .Where(t => incluirOcultos || !t.Oculto)
            .OrderBy(t => t.Id)
            .ToList();

    /// <summary>
    /// Lista os tipos visíveis, para as listas de escolha das abas. Abre e fecha o próprio contexto.
    /// </summary>
    /// <returns>Os tipos não ocultos, na ordem de criação.</returns>
    public static List<Tipo_Ativo_Model> ListarVisiveis()
    {
        using var contexto = new GerenciadorDeInvestimentos_DBContext();
        return Listar(contexto, incluirOcultos: false);
    }

    /// <summary>
    /// Procura um tipo pelo id, oculto ou não.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do tipo.</param>
    /// <returns>O tipo, ou <c>null</c> se não existir.</returns>
    public static Tipo_Ativo_Model? Obter(GerenciadorDeInvestimentos_DBContext contexto, int id) =>
        contexto.Tipo_Ativo_Model.AsNoTracking().FirstOrDefault(t => t.Id == id);

    /// <summary>
    /// Procura o tipo com um nome, ignorando maiúsculas e espaços nas pontas. Inclui os ocultos.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nome">Nome procurado.</param>
    /// <param name="ignorarId">Id de um tipo a desconsiderar (o que está sendo renomeado); -1 para nenhum.</param>
    /// <returns>O tipo, ou <c>null</c> se nenhum tiver o nome.</returns>
    public static Tipo_Ativo_Model? BuscarPorNome(
        GerenciadorDeInvestimentos_DBContext contexto, string nome, int ignorarId = -1)
    {
        var procurado = (nome ?? string.Empty).Trim();

        // Comparação em memória: o upper() do SQLite não trata letras acentuadas.
        return contexto.Tipo_Ativo_Model
            .AsNoTracking()
            .AsEnumerable()
            .FirstOrDefault(t => t.Id != ignorarId
                && string.Equals(t.Nome, procurado, StringComparison.CurrentCultureIgnoreCase));
    }

    /// <summary>
    /// Cadastra um tipo visível, com percentual alvo zero e uma cor bem diferente das já usadas.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="nome">Nome; os espaços nas pontas são descartados.</param>
    /// <returns>Se foi gravado ou por que foi recusado.</returns>
    public static ResultadoCadastro Adicionar(GerenciadorDeInvestimentos_DBContext contexto, string nome)
    {
        var limpo = (nome ?? string.Empty).Trim();

        if (limpo.Length == 0)
            return ResultadoCadastro.NomeVazio;

        if (BuscarPorNome(contexto, limpo) is not null)
            return ResultadoCadastro.NomeRepetido;

        // A cor considera também os ocultos, que podem voltar a aparecer.
        var cores = contexto.Tipo_Ativo_Model.AsNoTracking().Select(t => t.Cor).ToList();

        contexto.Tipo_Ativo_Model.Add(new Tipo_Ativo_Model { Nome = limpo, Cor = PaletaDeCores.Escolher(cores) });
        contexto.SaveChanges();
        return ResultadoCadastro.Gravado;
    }

    /// <summary>
    /// Troca o nome de um tipo, mantendo se ele está oculto.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do tipo.</param>
    /// <param name="nome">Novo nome; os espaços nas pontas são descartados.</param>
    /// <returns>Se foi gravado ou por que foi recusado.</returns>
    public static ResultadoCadastro Renomear(GerenciadorDeInvestimentos_DBContext contexto, int id, string nome)
    {
        var limpo = (nome ?? string.Empty).Trim();

        if (limpo.Length == 0)
            return ResultadoCadastro.NomeVazio;

        var tipo = contexto.Tipo_Ativo_Model.Find(id);
        if (tipo is null)
            return ResultadoCadastro.NaoEncontrado;

        if (BuscarPorNome(contexto, limpo, ignorarId: id) is not null)
            return ResultadoCadastro.NomeRepetido;

        tipo.Nome = limpo;
        contexto.SaveChanges();
        return ResultadoCadastro.Gravado;
    }

    /// <summary>
    /// Oculta ou reexibe um tipo. Ocultar zera o percentual alvo, que não volta ao reexibir.
    /// Não faz nada se o tipo não existir.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do tipo.</param>
    /// <param name="oculto">Verdadeiro para ocultar, falso para reexibir.</param>
    public static void DefinirOculto(GerenciadorDeInvestimentos_DBContext contexto, int id, bool oculto)
    {
        var tipo = contexto.Tipo_Ativo_Model.Find(id);
        if (tipo is null)
            return;

        tipo.Oculto = oculto;

        if (oculto)
            tipo.PercentualAlvo = 0;

        contexto.SaveChanges();
    }

    /// <summary>
    /// Lê o percentual digitado pelo usuário, no formato brasileiro e com "%" opcional.
    /// </summary>
    /// <param name="texto">Texto digitado; vazio conta como zero. O ponto não é aceito.</param>
    /// <returns>O número, ou <c>null</c> se o texto não for um número.</returns>
    public static decimal? LerPercentual(string? texto)
    {
        var limpo = (texto ?? string.Empty).Replace("%", string.Empty).Trim();

        if (limpo.Length == 0)
            return 0;

        // Sem separador de milhar: em pt-BR, "2.5" viraria 25 sem o usuário perceber.
        const NumberStyles estilo = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;

        return decimal.TryParse(limpo, estilo, CultureInfo.GetCultureInfo("pt-BR"), out var valor) ? valor : null;
    }

    /// <summary>
    /// Grava o percentual alvo de um tipo visível, arredondado para duas casas, sem deixar a soma passar de 100.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do tipo.</param>
    /// <param name="percentual">Percentual desejado, de 0 a 100.</param>
    /// <returns>
    /// Se foi gravado ou por que foi recusado, e quanto este tipo pode receber (100 menos a soma dos outros).
    /// </returns>
    public static (ResultadoPercentualAlvo Resultado, decimal Livre) DefinirPercentualAlvo(
        GerenciadorDeInvestimentos_DBContext contexto, int id, decimal percentual)
    {
        var tipo = contexto.Tipo_Ativo_Model.Find(id);
        if (tipo is null)
            return (ResultadoPercentualAlvo.NaoEncontrado, 0);

        if (tipo.Oculto)
            return (ResultadoPercentualAlvo.Oculto, 0);

        // Soma em memória: o SQLite guarda decimal como texto.
        var livre = 100 - contexto.Tipo_Ativo_Model.AsNoTracking()
            .Where(t => t.Id != id)
            .Select(t => t.PercentualAlvo)
            .AsEnumerable()
            .Sum();

        var arredondado = Math.Round(percentual, 2, MidpointRounding.AwayFromZero);

        if (arredondado < 0)
            return (ResultadoPercentualAlvo.Negativo, livre);

        if (arredondado > livre)
            return (ResultadoPercentualAlvo.AcimaDoLivre, livre);

        tipo.PercentualAlvo = arredondado;
        contexto.SaveChanges();
        return (ResultadoPercentualAlvo.Gravado, livre);
    }

    /// <summary>
    /// Troca a cor de um tipo. Não faz nada se ele não existir.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do tipo.</param>
    /// <param name="cor">Cor no formato "#RRGGBB".</param>
    public static void DefinirCor(GerenciadorDeInvestimentos_DBContext contexto, int id, string cor)
    {
        var tipo = contexto.Tipo_Ativo_Model.Find(id);
        if (tipo is null)
            return;

        tipo.Cor = cor;
        contexto.SaveChanges();
    }

    /// <summary>
    /// Quantos tickers e quantas posições usam o tipo.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do tipo.</param>
    /// <returns>As duas quantidades; os recomendados contam como parte dos tickers.</returns>
    public static (int Tickers, int Posicoes) ContarUso(GerenciadorDeInvestimentos_DBContext contexto, int id) =>
        (contexto.Ticker_Model.Count(t => t.TipoAtivoId == id),
         contexto.PosicaoAtual_Model.Count(p => p.Ticker!.TipoAtivoId == id));

    /// <summary>
    /// Apaga um tipo que o usuário criou e que nenhum ticker nem posição usa.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="id">Id do tipo.</param>
    /// <returns>Se foi apagado ou por que foi recusado.</returns>
    public static ResultadoExclusaoTipoAtivo Excluir(GerenciadorDeInvestimentos_DBContext contexto, int id)
    {
        if (Tipo_Ativo_Model.EhFixo(id))
            return ResultadoExclusaoTipoAtivo.Fixo;

        var tipo = contexto.Tipo_Ativo_Model.Find(id);
        if (tipo is null)
            return ResultadoExclusaoTipoAtivo.NaoEncontrado;

        var (tickers, posicoes) = ContarUso(contexto, id);
        if (tickers + posicoes > 0)
            return ResultadoExclusaoTipoAtivo.EmUso;

        contexto.Tipo_Ativo_Model.Remove(tipo);
        contexto.SaveChanges();
        return ResultadoExclusaoTipoAtivo.Excluido;
    }
}
