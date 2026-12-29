using System.Text.Json.Serialization;

namespace BFF_Winforce.Application.DTOs;

/// <summary>Respuesta de la consulta del modelo de decisión.</summary>
/// <param name="Decision">Decisión calculada por el modelo.</param>
public sealed record ConsultaModeloResponse(
    [property: JsonPropertyName("decision")] string Decision);
