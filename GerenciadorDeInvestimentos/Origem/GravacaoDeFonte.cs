using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Origem;

/// <summary>
/// Regra de gravação do que se lê de qualquer fonte (ver docs/adr/0001).
/// </summary>
public static class GravacaoDeFonte
{
    /// <summary>
    /// Propriedades que a gravação decide sozinha, mesmo que a fonte as declare.
    /// </summary>
    private static readonly string[] Controladas =
    [
        nameof(Ticker_Model.Id), nameof(Ticker_Model.Ticker), nameof(Ticker_Model.TipoAtivoId),
        nameof(Ticker_Model.Fonte), nameof(Ticker_Model.AtualizadoEm)
    ];

    /// <summary>
    /// Uso: aplica ao banco um ticker lido de uma fonte, sem salvar (quem chama usa SaveChanges). Só os campos
    /// fornecidos pela fonte são substituídos, inclusive por vazio; os demais são mantidos.
    /// <see cref="Ticker_Model.AtualizadoEm"/> só muda quando a fonte traz o preço.
    /// Parâmetros: contexto, existente, lido, fonte, agora, manterNome.
    /// Retorno: o registro criado ou atualizado.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="existente">Registro já gravado com o mesmo código, rastreado pelo contexto; <c>null</c> cria um.</param>
    /// <param name="lido">Dados lidos da fonte.</param>
    /// <param name="fonte">Fonte que leu os dados.</param>
    /// <param name="agora">Data e hora a gravar.</param>
    /// <param name="manterNome">Mantém o nome já gravado, quando houver.</param>
    /// <returns>O registro criado (já adicionado ao contexto) ou o <paramref name="existente"/> alterado.</returns>
    /// <exception cref="ArgumentException">A fonte declara um campo que não existe em <see cref="Ticker_Model"/>.</exception>
    public static Ticker_Model Aplicar(
        GerenciadorDeInvestimentos_DBContext contexto, Ticker_Model? existente, Ticker_Model lido,
        IFonteDeTickers fonte, DateTime agora, bool manterNome = false)
    {
        var campos = fonte.CamposFornecidos(lido.TipoAtivoId).Except(Controladas).ToList();

        var destino = existente;
        if (destino is null)
        {
            // Textos começam vazios: as colunas não aceitam nulo e a fonte pode não fornecê-los.
            destino = new Ticker_Model
            {
                Ticker = lido.Ticker.Trim().ToUpperInvariant(),
                Empresa = string.Empty,
                Tipo_Setor = string.Empty
            };
            contexto.Ticker_Model.Add(destino);
        }
        else if (manterNome && destino.Empresa.Length > 0)
        {
            campos.Remove(nameof(Ticker_Model.Empresa));
        }

        foreach (var campo in campos)
        {
            var propriedade = typeof(Ticker_Model).GetProperty(campo)
                ?? throw new ArgumentException($"A fonte {fonte.Nome} declara um campo inexistente: {campo}.", nameof(fonte));
            propriedade.SetValue(destino, propriedade.GetValue(lido));
        }

        destino.TipoAtivoId = lido.TipoAtivoId;
        destino.Fonte = fonte.Codigo;

        // A data diz de quando é o preço: sem preço novo, o ticker não passa a contar como atual.
        if (campos.Contains(nameof(Ticker_Model.PrecoAtual)) && lido.PrecoAtual is not null)
            destino.AtualizadoEm = agora;

        return destino;
    }
}
