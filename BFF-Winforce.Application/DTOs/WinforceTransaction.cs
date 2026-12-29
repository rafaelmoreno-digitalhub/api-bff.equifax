using System.Text.Json;
using System.Text.Json.Serialization;

namespace BFF_Winforce.Application.DTOs;

/// <summary>Transacción devuelta por el orquestador Winforce.</summary>
/// <param name="TransactionId">Identificador único de la transacción.</param>
/// <param name="Status">Estado de la transacción.</param>
/// <param name="InterconnectResponse">Respuesta del interconnect con la información del cliente.</param>
/// <param name="OriginalTransactionId">Identificador de la transacción original.</param>
public sealed record WinforceTransaction(
    [property: JsonPropertyName("idTransaccion")] string TransactionId,
    [property: JsonPropertyName("estado")] string Status,
    [property: JsonPropertyName("respuestaInterconexion")] InterconnectResponse InterconnectResponse,
    [property: JsonPropertyName("idTransaccionOriginal")] string OriginalTransactionId);

/// <summary>Respuesta del interconnect.</summary>
/// <param name="PersonalInformation">Información personal del cliente.</param>
/// <param name="Atributos">Atributos adicionales devueltos por el interconnect.</param>
public sealed record InterconnectResponse(
    [property: JsonPropertyName("informacionPersonal")] PersonalInformation PersonalInformation,
    [property: JsonPropertyName("atributos")] Dictionary<string, JsonElement> Atributos);

/// <summary>Información personal del cliente.</summary>
/// <param name="Documento">Número de documento del cliente.</param>
/// <param name="TipoDocumento">Tipo de documento.</param>
/// <param name="Nombres">Nombres del cliente.</param>
public sealed record PersonalInformation(
    [property: JsonPropertyName("documento")] string Documento,
    [property: JsonPropertyName("tipoDocumento")] string TipoDocumento,
    [property: JsonPropertyName("nombres")] string Nombres);
