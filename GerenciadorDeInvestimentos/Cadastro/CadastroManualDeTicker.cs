using System.Text.RegularExpressions;
using GerenciadorDeInvestimentos.DBContext;
using GerenciadorDeInvestimentos.Helper;
using GerenciadorDeInvestimentos.Model;
using GerenciadorDeInvestimentos.Origem;

namespace GerenciadorDeInvestimentos.Cadastro;

/// <summary>
/// Dados digitados pelo usuário ao adicionar um ticker manualmente. Os números chegam como texto,
/// no formato brasileiro (ex.: "1.500.000,00"), e são validados por <see cref="CadastroManualDeTicker.Validar"/>.
/// </summary>
/// <param name="Ticker">Código de negociação (ex.: PETR4).</param>
/// <param name="Empresa">Nome da empresa ou do fundo.</param>
/// <param name="TipoAtivoId">Id do tipo de ativo (<see cref="Tipo_Ativo_Model.Id"/>).</param>
/// <param name="TipoSetor">Setor (ações) ou tipo de fundo (FIIs); pode ficar em branco.</param>
/// <param name="PrecoAtual">Última cotação, em R$; pode ficar em branco.</param>
/// <param name="LiquidezDiaria">Liquidez diária, em R$; pode ficar em branco.</param>
/// <param name="MargemEbit">Margem EBIT, em %; pode ficar em branco.</param>
/// <param name="EvEbit">Indicador EV/EBIT; pode ficar em branco.</param>
public sealed record DadosTickerManual(
    string Ticker,
    string Empresa,
    int TipoAtivoId,
    string TipoSetor,
    string PrecoAtual,
    string LiquidezDiaria,
    string MargemEbit,
    string EvEbit);

/// <summary>
/// Resultado da validação dos dados digitados: o ticker pronto para gravar ou a lista de problemas encontrados.
/// </summary>
/// <param name="Ticker">O ticker montado; <c>null</c> quando há erros.</param>
/// <param name="Erros">Mensagens para o usuário, uma por problema (vazia quando os dados são válidos).</param>
public sealed record ResultadoValidacaoTickerManual(Ticker_Model? Ticker, IReadOnlyList<string> Erros)
{
    /// <summary>
    /// Verdadeiro quando não há nenhum erro.
    /// </summary>
    public bool Valido => Erros.Count == 0;
}

/// <summary>
/// O que aconteceu ao gravar o ticker digitado.
/// </summary>
public enum ResultadoGravacaoTickerManual
{
    /// <summary>
    /// O ticker não existia e foi criado.
    /// </summary>
    Criado,

    /// <summary>
    /// O ticker já existia e foi atualizado com os dados informados.
    /// </summary>
    Atualizado,

    /// <summary>
    /// O ticker já existe e nada foi gravado porque a substituição não foi autorizada.
    /// </summary>
    JaExiste
}

/// <summary>
/// Regras do cadastro manual de ticker (aba Tickers, botão "Adicionar manualmente"): validação dos dados digitados
/// e gravação no banco (criando o ticker ou atualizando um que já existe). Sem dependência de telas.
/// </summary>
public static class CadastroManualDeTicker
{
    /// <summary>
    /// Menor tamanho aceito para o código de negociação.
    /// </summary>
    public const int TamanhoMinimoTicker = 3;

    /// <summary>
    /// Maior tamanho aceito para o código de negociação.
    /// </summary>
    public const int TamanhoMaximoTicker = 12;

    /// <summary>
    /// Código de negociação: só letras e números.
    /// </summary>
    private static readonly Regex PadraoTicker = new("^[A-Z0-9]+$", RegexOptions.Compiled);

    /// <summary>Se o código (já sem espaços e em maiúsculas) tem um formato aceito.</summary>
    public static bool CodigoValido(string codigo) =>
        codigo.Length is >= TamanhoMinimoTicker and <= TamanhoMaximoTicker && PadraoTicker.IsMatch(codigo);

    /// <summary>
    /// Valida os dados digitados e monta o ticker. O código é padronizado (sem espaços e em maiúsculas);
    /// campos numéricos em branco ficam sem valor. Todos os problemas são reportados de uma vez.
    /// </summary>
    /// <param name="dados">Dados digitados pelo usuário.</param>
    /// <returns>O ticker montado ou a lista de erros.</returns>
    public static ResultadoValidacaoTickerManual Validar(DadosTickerManual dados)
    {
        var erros = new List<string>();

        var codigo = (dados.Ticker ?? string.Empty).Trim().ToUpperInvariant();
        if (!CodigoValido(codigo))
            erros.Add($"Ticker: informe de {TamanhoMinimoTicker} a {TamanhoMaximoTicker} letras ou números, sem espaços (ex.: PETR4).");

        var empresa = (dados.Empresa ?? string.Empty).Trim();
        if (empresa.Length == 0)
            erros.Add("Empresa: informe o nome da empresa ou do fundo.");

        var preco = LerNumero(dados.PrecoAtual, "Preço atual", erros, naoNegativo: true);
        var liquidez = LerNumero(dados.LiquidezDiaria, "Liquidez diária", erros, naoNegativo: true);
        var margem = LerNumero(dados.MargemEbit, "Margem EBIT", erros, naoNegativo: false);
        var evEbit = LerNumero(dados.EvEbit, "EV/EBIT", erros, naoNegativo: false);

        if (erros.Count > 0)
            return new ResultadoValidacaoTickerManual(null, erros);

        var ticker = new Ticker_Model
        {
            Ticker = codigo,
            Empresa = empresa,
            TipoAtivoId = dados.TipoAtivoId,
            Tipo_Setor = (dados.TipoSetor ?? string.Empty).Trim(),
            PrecoAtual = preco,
            Liquidez_Diaria = liquidez,
            EFICIENCIA_Margem_EBIT = margem,
            VALUATION_EV_EBIT = evEbit
        };

        return new ResultadoValidacaoTickerManual(ticker, erros);
    }

    /// <summary>
    /// Grava o ticker no banco. Se o código ainda não existe, cria o registro. Se já existe, só atualiza quando
    /// <paramref name="substituirExistente"/> for verdadeiro: empresa, tipo do ativo e os números informados são
    /// substituídos; Tipo/Setor e números em branco mantêm o valor que já estava gravado, assim como os demais
    /// indicadores. Em ambos os casos, <see cref="Ticker_Model.AtualizadoEm"/> recebe a data e a hora atuais
    /// e <see cref="Ticker_Model.Fonte"/> passa a ser <see cref="FonteTicker.Manual"/>.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="novo">Ticker validado por <see cref="Validar"/>.</param>
    /// <param name="substituirExistente">Autoriza atualizar um ticker que já existe.</param>
    /// <param name="agora">Data e hora a gravar; <c>null</c> usa o relógio do sistema (parâmetro para testes).</param>
    /// <returns>Se o ticker foi criado, atualizado ou se já existia (e nada foi gravado).</returns>
    public static ResultadoGravacaoTickerManual Gravar(
        GerenciadorDeInvestimentos_DBContext contexto, Ticker_Model novo, bool substituirExistente, DateTime? agora = null)
    {
        var momento = agora ?? DateTime.Now;
        var existente = contexto.Ticker_Model.FirstOrDefault(t => t.Ticker.ToUpper() == novo.Ticker);

        if (existente is null)
        {
            novo.Fonte = FonteTicker.Manual;
            novo.AtualizadoEm = momento;
            contexto.Ticker_Model.Add(novo);
            contexto.SaveChanges();
            return ResultadoGravacaoTickerManual.Criado;
        }

        if (!substituirExistente)
            return ResultadoGravacaoTickerManual.JaExiste;

        existente.Empresa = novo.Empresa;
        existente.TipoAtivoId = novo.TipoAtivoId;
        if (novo.Tipo_Setor.Length > 0)
            existente.Tipo_Setor = novo.Tipo_Setor;
        existente.PrecoAtual = novo.PrecoAtual ?? existente.PrecoAtual;
        existente.Liquidez_Diaria = novo.Liquidez_Diaria ?? existente.Liquidez_Diaria;
        existente.EFICIENCIA_Margem_EBIT = novo.EFICIENCIA_Margem_EBIT ?? existente.EFICIENCIA_Margem_EBIT;
        existente.VALUATION_EV_EBIT = novo.VALUATION_EV_EBIT ?? existente.VALUATION_EV_EBIT;
        existente.Fonte = FonteTicker.Manual;
        existente.AtualizadoEm = momento;
        contexto.SaveChanges();
        return ResultadoGravacaoTickerManual.Atualizado;
    }

    /// <summary>
    /// Uso: grava um ticker consultado em uma fonte, com as regras de <see cref="GravacaoDeFonte"/>, mas mantendo
    /// o nome já gravado: o da consulta pode ser a razão social, mais longa que o da lista importada.
    /// Parâmetros: contexto, lido, fonte, substituirExistente, agora.
    /// Retorno: o que aconteceu.
    /// </summary>
    /// <param name="contexto">Contexto do banco de dados.</param>
    /// <param name="lido">Ticker lido da fonte.</param>
    /// <param name="fonte">Fonte consultada.</param>
    /// <param name="substituirExistente">Autoriza atualizar um ticker que já existe.</param>
    /// <param name="agora">Data e hora a gravar; <c>null</c> usa o relógio do sistema (parâmetro para testes).</param>
    /// <returns>Se o ticker foi criado, atualizado ou se já existia (e nada foi gravado).</returns>
    public static ResultadoGravacaoTickerManual GravarDaFonte(
        GerenciadorDeInvestimentos_DBContext contexto, Ticker_Model lido, IFonteDeTickers fonte,
        bool substituirExistente, DateTime? agora = null)
    {
        var existente = contexto.Ticker_Model.FirstOrDefault(t => t.Ticker.ToUpper() == lido.Ticker);

        if (existente is not null && !substituirExistente)
            return ResultadoGravacaoTickerManual.JaExiste;

        GravacaoDeFonte.Aplicar(contexto, existente, lido, fonte, agora ?? DateTime.Now, manterNome: true);
        contexto.SaveChanges();
        return existente is null ? ResultadoGravacaoTickerManual.Criado : ResultadoGravacaoTickerManual.Atualizado;
    }

    /// <summary>
    /// Converte um texto numérico no formato brasileiro. Texto em branco vira <c>null</c> (sem valor);
    /// texto que não é número, ou número negativo onde só se aceita zero ou positivo, gera um erro.
    /// </summary>
    /// <param name="texto">Texto digitado.</param>
    /// <param name="nome">Nome do campo, usado na mensagem de erro.</param>
    /// <param name="erros">Lista que recebe a mensagem de erro, se houver.</param>
    /// <param name="naoNegativo">Verdadeiro quando o campo não aceita valores negativos.</param>
    /// <returns>O número, ou <c>null</c> se o campo está em branco ou inválido.</returns>
    private static decimal? LerNumero(string? texto, string nome, List<string> erros, bool naoNegativo)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        var valor = NumeroBrasileiroHelper.ParaDecimal(texto);
        if (valor is null)
        {
            erros.Add($"{nome}: valor inválido. Use o formato brasileiro (ex.: 1.500.000,00).");
            return null;
        }

        if (naoNegativo && valor < 0m)
        {
            erros.Add($"{nome}: não pode ser negativo.");
            return null;
        }

        return valor;
    }
}
