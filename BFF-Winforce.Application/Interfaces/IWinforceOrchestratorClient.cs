using BFF_Winforce.Application.DTOs;

namespace BFF_Winforce.Application.Interfaces;

public interface IWinforceOrchestratorClient
{
    Task<WinforceTransaction?> ConsultaEquifaxAsync(
        ConsultaEquifaxRequest request,
        CancellationToken cancellationToken = default);

    Task<ConsultaModeloResponse?> ConsultaModeloAsync(
        WinforceTransaction request,
        CancellationToken cancellationToken = default);
}
