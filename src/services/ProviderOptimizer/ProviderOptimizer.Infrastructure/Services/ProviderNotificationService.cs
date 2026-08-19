using Asisya.ProviderOptimizer.Application.Interfaces;
using Asisya.ProviderOptimizer.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Asisya.ProviderOptimizer.Infrastructure.Services;

public class ProviderNotificationService : IProviderNotificationService
{
    private readonly ILogger<ProviderNotificationService> _logger;

    public ProviderNotificationService(ILogger<ProviderNotificationService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> NotifyProviderAsync(Provider provider, AssistanceCase assistanceCase, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "📩 [DESPACHO AUTOMÁTICO] Enviando notificación en tiempo real a proveedor '{ProviderName}' ({Phone}) para el Caso '{CaseNumber}' (Servicio: {ServiceType}, Distancia: {DistanceKm} km, ETA: {Eta} min)...",
            provider.Name, provider.Phone, assistanceCase.CaseNumber, assistanceCase.ServiceType, assistanceCase.DistanceKm, assistanceCase.EstimatedEtaMinutes);

        // Simulate asynchronous Webhook/SMS dispatch delivery delay (50ms)
        await Task.Delay(50, cancellationToken);

        _logger.LogInformation(
            "✅ [NOTIFICACIÓN ENTREGADA] El proveedor '{ProviderName}' ha recibido el mensaje de despacho para el caso {CaseNumber}.",
            provider.Name, assistanceCase.CaseNumber);

        return true;
    }
}
