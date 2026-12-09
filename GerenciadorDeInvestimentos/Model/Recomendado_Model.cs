namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// Um ticker que o próprio usuário marcou como recomendado. Cada ticker tem no máximo um registro.
/// </summary>
public class Recomendado_Model
{
    /// <summary>
    /// Identificador único do registro no banco de dados.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Chave estrangeira para <see cref="Ticker_Model.Id"/>.
    /// </summary>
    public int TickerId { get; set; }

    /// <summary>
    /// O ticker recomendado.
    /// </summary>
    public Ticker_Model Ticker { get; set; } = null!;

    /// <summary>
    /// Data e hora local em que o ticker foi recomendado pela primeira vez. Nunca muda.
    /// </summary>
    public DateTime CriadoEm { get; set; }

    /// <summary>
    /// Data e hora local da última vez em que o usuário recomendou o ticker.
    /// </summary>
    public DateTime AtualizadoEm { get; set; }
}
