
namespace GerenciadorDeInvestimentos.Tickers;

/// <summary>
/// Opção do filtro de tipo do grid de tickers (Tudo, FIIs ou Ações).
/// </summary>
/// <param name="Texto">Texto exibido na lista.</param>
/// <param name="Tipo">Tipo de ativo filtrado; <c>null</c> significa todos.</param>
internal sealed record OpcaoFiltroTipo(string Texto, int? Tipo);

/// <summary>
/// Opção do filtro de Tipo/Setor do grid de tickers.
/// </summary>
/// <param name="Texto">Texto exibido na lista.</param>
/// <param name="Valor">Valor filtrado: <c>null</c> = Tudo; texto vazio = Sem informação; demais = o tipo ou setor.</param>
internal sealed record OpcaoFiltroTipoSetor(string Texto, string? Valor);
