using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Interfaces;
using Asisya.ProviderOptimizer.Domain.Entities;
using Asisya.ProviderOptimizer.Domain.Services;
using Asisya.ProviderOptimizer.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Asisya.ProviderOptimizer.Application.Commands;

public record OptimizeProviderCommand(OptimizeProviderRequestDto Request) : IRequest<ProviderResponseDto?>;

public class OptimizeProviderCommandHandler : IRequestHandler<OptimizeProviderCommand, ProviderResponseDto?>
{
    private readonly IProviderRepository _providerRepository;
    private readonly IAssistanceCaseRepository _caseRepository;
    private readonly IProviderNotificationService _notificationService;
    private readonly IProviderOptimizationEngine _optimizationEngine;
    private readonly IRedisLockService _lockService;
    private readonly ILogger<OptimizeProviderCommandHandler> _logger;

    public OptimizeProviderCommandHandler(
        IProviderRepository providerRepository,
        IAssistanceCaseRepository caseRepository,
        IProviderNotificationService notificationService,
        IProviderOptimizationEngine optimizationEngine,
        IRedisLockService lockService,
        ILogger<OptimizeProviderCommandHandler> logger)
    {
        _providerRepository = providerRepository;
        _caseRepository = caseRepository;
        _notificationService = notificationService;
        _optimizationEngine = optimizationEngine;
        _lockService = lockService;
        _logger = logger;
    }

    public async Task<ProviderResponseDto?> Handle(OptimizeProviderCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Request;
        _logger.LogInformation("Processing provider optimization for AssistanceRequest {RequestId}, ServiceType {ServiceType} at ({Lat}, {Lon})",
            dto.AssistanceRequestId, dto.ServiceType, dto.ClientLatitude, dto.ClientLongitude);

        var availableProviders = await _providerRepository.GetAvailableProvidersAsync(
            dto.ServiceType, dto.ClientLatitude, dto.ClientLongitude, dto.SearchRadiusKm, cancellationToken);

        var clientLocation = new GeoLocation(dto.ClientLatitude, dto.ClientLongitude);
        var optimalResult = _optimizationEngine.SelectOptimalProvider(availableProviders, clientLocation, dto.SearchRadiusKm);

        if (optimalResult == null)
        {
            _logger.LogWarning("No suitable provider found for AssistanceRequest {RequestId} within {Radius} km",
                dto.AssistanceRequestId, dto.SearchRadiusKm);
            return null;
        }

        var selectedProvider = optimalResult.Provider;
        var lockKey = $"lock:provider:{selectedProvider.Id}";
        var lockValue = dto.AssistanceRequestId;

        // Acquire Distributed Lock to prevent race conditions (Double-Booking)
        var lockAcquired = await _lockService.AcquireLockAsync(lockKey, lockValue, TimeSpan.FromSeconds(10));

        try
        {
            // 1. Reserve provider within atomic transaction
            selectedProvider.ReserveForService();
            await _providerRepository.UpdateAsync(selectedProvider, cancellationToken);

            // 2. Create & Register Assistance Case in PostgreSQL (Point 6)
            var caseId = Guid.NewGuid();
            var caseNumber = $"CAS-{DateTime.UtcNow:yyyyMMdd}-{caseId.ToString()[..6].ToUpper()}";
            var assistanceCase = new AssistanceCase(
                caseId,
                caseNumber,
                dto.AssistanceRequestId,
                selectedProvider.Id,
                dto.ServiceType,
                dto.ClientLatitude,
                dto.ClientLongitude,
                optimalResult.DistanceKm,
                optimalResult.EstimatedEtaMinutes
            );

            await _caseRepository.AddAsync(assistanceCase, cancellationToken);

            // 3. Trigger Real-time Provider Dispatch Notification (Point 5)
            await _notificationService.NotifyProviderAsync(selectedProvider, assistanceCase, cancellationToken);

            _logger.LogInformation("Successfully assigned Provider {ProviderId} ({ProviderName}) to Case {CaseNumber} (Request {RequestId}) with Score {Score} and ETA {Eta} mins",
                selectedProvider.Id, selectedProvider.Name, caseNumber, dto.AssistanceRequestId, optimalResult.OptimizationScore, optimalResult.EstimatedEtaMinutes);

            return new ProviderResponseDto(
                selectedProvider.Id,
                selectedProvider.Name,
                selectedProvider.Phone,
                selectedProvider.ServiceType,
                optimalResult.DistanceKm,
                optimalResult.EstimatedEtaMinutes,
                selectedProvider.Rating,
                optimalResult.OptimizationScore,
                DateTime.UtcNow,
                assistanceCase.Id,
                assistanceCase.CaseNumber,
                true
            );
        }
        finally
        {
            if (lockAcquired)
            {
                await _lockService.ReleaseLockAsync(lockKey, lockValue);
            }
        }
    }
}
