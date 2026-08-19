using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Asisya.ProviderOptimizer.Application.Commands;

public record UpdateCaseStatusCommand(Guid CaseId, UpdateCaseStatusRequestDto Request) : IRequest<AssistanceCaseResponseDto>;

public class UpdateCaseStatusCommandValidator : AbstractValidator<UpdateCaseStatusCommand>
{
    public UpdateCaseStatusCommandValidator()
    {
        RuleFor(x => x.CaseId).NotEmpty();
        RuleFor(x => x.Request.Status).NotEmpty().Must(s => new[] { "Assigned", "EnRoute", "Arrived", "Completed", "Cancelled" }.Contains(s))
            .WithMessage("Invalid status. Allowed values: Assigned, EnRoute, Arrived, Completed, Cancelled.");
    }
}

public class UpdateCaseStatusCommandHandler : IRequestHandler<UpdateCaseStatusCommand, AssistanceCaseResponseDto>
{
    private readonly IAssistanceCaseRepository _caseRepository;
    private readonly IProviderRepository _providerRepository;
    private readonly ILogger<UpdateCaseStatusCommandHandler> _logger;

    public UpdateCaseStatusCommandHandler(
        IAssistanceCaseRepository caseRepository,
        IProviderRepository providerRepository,
        ILogger<UpdateCaseStatusCommandHandler> logger)
    {
        _caseRepository = caseRepository;
        _providerRepository = providerRepository;
        _logger = logger;
    }

    public async Task<AssistanceCaseResponseDto> Handle(UpdateCaseStatusCommand request, CancellationToken cancellationToken)
    {
        var caseItem = await _caseRepository.GetByIdAsync(request.CaseId, cancellationToken);
        if (caseItem == null)
        {
            throw new KeyNotFoundException($"El caso de asistencia {request.CaseId} no fue encontrado en PostgreSQL.");
        }

        var newStatus = request.Request.Status;
        caseItem.UpdateStatus(newStatus, request.Request.Notes);

        await _caseRepository.UpdateAsync(caseItem, cancellationToken);
        _logger.LogInformation("Assistance Case {CaseNumber} status updated to {NewStatus}", caseItem.CaseNumber, newStatus);

        // If service is Completed or Cancelled, release the provider back to Available pool!
        if (newStatus == "Completed" || newStatus == "Cancelled")
        {
            var provider = await _providerRepository.GetByIdAsync(caseItem.ProviderId, cancellationToken);
            if (provider != null)
            {
                provider.MakeAvailable();
                await _providerRepository.UpdateAsync(provider, cancellationToken);
                _logger.LogInformation("Provider {ProviderName} released back to Available status after case completion.", provider.Name);
            }
        }

        return new AssistanceCaseResponseDto(
            caseItem.Id,
            caseItem.CaseNumber,
            caseItem.AssistanceRequestId,
            caseItem.ProviderId,
            caseItem.Provider?.Name ?? "Provider",
            caseItem.Provider?.Phone ?? "+57300",
            caseItem.ServiceType,
            caseItem.ClientLatitude,
            caseItem.ClientLongitude,
            caseItem.DistanceKm,
            caseItem.EstimatedEtaMinutes,
            caseItem.Status,
            caseItem.NotificationSent,
            caseItem.NotificationSentAt,
            caseItem.CreatedAt,
            caseItem.UpdatedAt,
            caseItem.CompletedAt,
            caseItem.StatusLogs.Select(l => new CaseStatusLogDto(l.Id, l.Status, l.Notes, l.Timestamp))
        );
    }
}
