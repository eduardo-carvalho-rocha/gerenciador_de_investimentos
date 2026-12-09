using System.Text.Json;
using System.Text.Json.Serialization;
using GerenciadorDeInvestimentos.Model;

namespace GerenciadorDeInvestimentos.Configuracao;

/// <summary>
/// Lê e grava o filtro de tipo de ativo da configuração como o id do tipo. Arquivos antigos guardavam o nome
/// do enum que existia antes ("ACAO" ou "FII"); eles continuam sendo lidos.
/// </summary>
public sealed class ConversorDeFiltroDeTipo : JsonConverter<int?>
{
    /// <summary>
    /// Lê o filtro, aceitando o id, o nome antigo do enum ou <c>null</c>.
    /// </summary>
    /// <param name="reader">Leitor do JSON, posicionado no valor.</param>
    /// <param name="typeToConvert">Tipo pedido (<c>int?</c>).</param>
    /// <param name="options">Opções do serializador.</param>
    /// <returns>O id do tipo, ou <c>null</c> se o valor é nulo ou não é reconhecido.</returns>
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Number:
                return reader.TryGetInt32(out var id) ? id : null;

            case JsonTokenType.String:
                return reader.GetString()?.ToUpperInvariant() switch
                {
                    "ACAO" => Tipo_Ativo_Model.IdAcao,
                    "FII" => Tipo_Ativo_Model.IdFii,
                    _ => null
                };

            default:
                reader.Skip();
                return null;
        }
    }

    /// <summary>
    /// Grava o filtro como número, ou como <c>null</c> quando não há filtro.
    /// </summary>
    /// <param name="writer">Escritor do JSON.</param>
    /// <param name="value">O id do tipo filtrado, ou <c>null</c>.</param>
    /// <param name="options">Opções do serializador.</param>
    public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
    {
        if (value is { } id)
            writer.WriteNumberValue(id);
        else
            writer.WriteNullValue();
    }
}
