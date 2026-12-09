namespace GerenciadorDeInvestimentos.Model;

/// <summary>
/// Uma corretora pela qual o usuário investe.
/// </summary>
public class Corretora_Model
{
    /// <summary>
    /// Identificador único do registro no banco de dados.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome da corretora, sem espaços nas pontas. Não há duas com o mesmo nome.
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Verdadeiro quando a corretora continua cadastrada, mas deixa de ser oferecida.
    /// </summary>
    public bool Oculta { get; set; }
}
