using BFF_Winforce.Application.DTOs;
using BFF_Winforce.Application.Interfaces;

namespace BFF_Winforce.Infrastructure.Http;

public sealed class WinforceOrchestratorHttpService : HttpServiceBase, IWinforceOrchestratorClient
{
    private readonly string _consultaEquifaxPath;
    private readonly string _consultaModeloPath;

    public WinforceOrchestratorHttpService(
        string baseUrl,
        string consultaEquifaxPath,
        string consultaModeloPath)
        : base(baseUrl)
    {
        _consultaEquifaxPath = consultaEquifaxPath;
        _consultaModeloPath = consultaModeloPath;
    }

    public Task<WinforceTransaction?> ConsultaEquifaxAsync(
        string documento,
        string tipoDocumento,
        CancellationToken cancellationToken = default) =>
        GetAsync<WinforceTransaction>(
            $"{_consultaEquifaxPath}?documento={Uri.EscapeDataString(documento)}" +
            $"&tipoDocumento={Uri.EscapeDataString(tipoDocumento)}",
            cancellationToken);

    public Task<ConsultaModeloResponse?> ConsultaModeloAsync(
        WinforceTransaction request,
        CancellationToken cancellationToken = default) =>
        PostAsync<WinforceTransaction, ConsultaModeloResponse>(
            _consultaModeloPath,
            request,
            cancellationToken);
}
