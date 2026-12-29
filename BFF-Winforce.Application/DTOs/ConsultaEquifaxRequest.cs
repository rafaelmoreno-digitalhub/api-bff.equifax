using System.Text.Json.Serialization;

namespace BFF_Winforce.Application.DTOs;

/// <summary>Solicitud de consulta de score Equifax.</summary>
/// <param name="Documento">Número de documento del cliente.</param>
/// <param name="TipoDocumento">Tipo de documento (1:DNI, 3:CE, 6:RUC).</param>
public sealed record ConsultaEquifaxRequest(
    [property: JsonPropertyName("documento")] string Documento,
    [property: JsonPropertyName("tipodocumento")] string TipoDocumento);
