namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// Um tipo de ativo (como Ações ou FIIs) que o usuário mantém na aba Configurações.
/// </summary>
public class Tipo_Ativo_Model
{
    /// <summary>
    /// Id do tipo Ações, criado pela migration. É o valor que os tickers e as posições já gravados guardam (0).
    /// </summary>
    public const int IdAcao = 0;

    /// <summary>
    /// Id do tipo FIIs, criado pela migration. É o valor que os tickers e as posições já gravados guardam (1).
    /// </summary>
    public const int IdFii = 1;

    /// <summary>
    /// Identificador único do registro no banco de dados. Os ids <see cref="IdAcao"/> e <see cref="IdFii"/>
    /// são conhecidos pelo código (as fontes sabem ler os dois) e por isso não podem ser excluídos.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome exibido, sem espaços nas pontas. Não há dois tipos com o mesmo nome.
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Verdadeiro quando o tipo continua cadastrado, mas deixa de ser oferecido nas listas de escolha.
    /// </summary>
    public bool Oculto { get; set; }

    /// <summary>
    /// Quanto da carteira o usuário quer ter neste tipo, de 0 a 100, com até duas casas decimais.
    /// A soma de todos os tipos não passa de 100. Um tipo oculto tem sempre zero.
    /// </summary>
    public decimal PercentualAlvo { get; set; }

    /// <summary>
    /// Cor do tipo nos gráficos, no formato "#RRGGBB".
    /// </summary>
    public string Cor { get; set; } = string.Empty;

    /// <summary>
    /// Informa se o tipo é um dos dois criados com o programa, que não podem ser excluídos.
    /// </summary>
    /// <param name="id">Id do tipo.</param>
    /// <returns>Verdadeiro para <see cref="IdAcao"/> e <see cref="IdFii"/>.</returns>
    public static bool EhFixo(int id) => id is IdAcao or IdFii;
}
