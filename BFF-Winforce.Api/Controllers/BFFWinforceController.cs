using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using BFF_Winforce.Application.DTOs;
using BFF_Winforce.Application.Interfaces;

namespace BFF_Winforce.Api.Controllers;

/// <summary>
/// Controller BFF para operaciones de integración con el orquestador Winforce.
/// Expone endpoints que reenvían solicitudes al orquestador y devuelven su respuesta.
/// </summary>
[ApiController]
[Route("bff-winforce/api/v{version:apiVersion}")]
[ApiVersion(1.0)]
public sealed class BFFWinforceController : ControllerBase
{
    private readonly IWinforceOrchestratorClient? _orchestratorClient;

    /// <summary>
    /// Constructor del controller.
    /// </summary>
    /// <param name="orchestratorClient">
    /// Cliente del orquestador Winforce. Es opcional: si la URL del orquestador
    /// no está configurada en ExternalServices, los endpoints responden 503.
    /// </param>
    public BFFWinforceController(IWinforceOrchestratorClient? orchestratorClient = null)
    {
        _orchestratorClient = orchestratorClient;
    }

    /// <summary>
    /// Verifica el score crediticio de un cliente consultando Equifax a través del orquestador Winforce.
    /// </summary>
    /// <remarks>
    /// Este endpoint actúa como BFF: recibe la solicitud del cliente y la reenvía
    /// al orquestador Winforce, que a su vez consulta la API de Equifax.
    ///
    /// El proceso incluye:
    /// 1. Recepción del documento y tipo de documento del cliente.
    /// 2. Reenvío de la solicitud al endpoint de consulta Equifax del orquestador.
    /// 3. Retorno de la transacción devuelta por el orquestador.
    /// </remarks>
    /// <param name="documento">Número de documento del cliente.</param>
    /// <param name="tipoDocumento">Tipo de documento (1:DNI, 3:CE, 6:RUC).</param>
    /// <param name="cancellationToken">Token de cancelación para la operación asíncrona.</param>
    /// <returns>Transacción de Winforce con la respuesta de Equifax o mensaje de error.</returns>
    /// <response code="200">Respuesta de Equifax con la transacción y los atributos del score crediticio.</response>
    /// <response code="502">No fue posible obtener respuesta del orquestador para Equifax.</response>
    /// <response code="503">El servicio del orquestador no está configurado.</response>
    [HttpGet("verificar-score-crediticio")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(WinforceTransaction), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> VerificarScoreCrediticio(
        [FromQuery(Name = "documento")] string documento,
        [FromQuery(Name = "tipoDocumento")] string tipoDocumento,
        CancellationToken cancellationToken)
    {
        if (_orchestratorClient is null)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "El servicio del orquestador no está configurado." });
        }

        try
        {
            var response = await _orchestratorClient.ConsultaEquifaxAsync(documento, tipoDocumento, cancellationToken);
            return response is null
                ? StatusCode(StatusCodes.Status502BadGateway,
                    new { message = "El orquestador no devolvió una respuesta válida para Equifax." })
                : Ok(response);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "No fue posible obtener respuesta del orquestador para Equifax." });
        }
    }

    /// <summary>
    /// Calcula la decisión del modelo a partir de la respuesta de Equifax recibida.
    /// </summary>
    /// <remarks>
    /// Reenvía la transacción de Winforce al orquestador, que evalúa el modelo
    /// de decisión y retorna el resultado.
    /// </remarks>
    /// <param name="request">Transacción de Winforce para la consulta del modelo.</param>
    /// <returns>Decisión calculada por el modelo o mensaje de error.</returns>
    /// <response code="200">Decisión calculada por el modelo.</response>
    /// <response code="502">No fue posible obtener respuesta del orquestador para el modelo.</response>
    /// <response code="503">El servicio del orquestador no está configurado.</response>
    [HttpPost("calcular-decision")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ConsultaModeloResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ConsultaModelo(
        [FromBody] WinforceTransaction request,
        CancellationToken cancellationToken)
    {
        if (_orchestratorClient is null)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "El servicio del orquestador no está configurado." });
        }

        try
        {
            var response = await _orchestratorClient.ConsultaModeloAsync(request, cancellationToken);
            return response is null
                ? StatusCode(StatusCodes.Status502BadGateway,
                    new { message = "El orquestador no devolvió una respuesta válida para el modelo." })
                : Ok(response);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "No fue posible obtener respuesta del orquestador para el modelo." });
        }
    }
}
