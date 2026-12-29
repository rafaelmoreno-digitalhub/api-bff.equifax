using BFF_Winforce.Application.DTOs;

namespace BFF_Winforce.Application.Interfaces;

public interface IWinforceOrchestratorClient
{
    Task<WinforceTransaction?> ConsultaEquifaxAsync(
        string documento,
        string tipoDocumento,
        CancellationToken cancellationToken = default);

    Task<ConsultaModeloResponse?> ConsultaModeloAsync(
        WinforceTransaction request,
        CancellationToken cancellationToken = default);
}
