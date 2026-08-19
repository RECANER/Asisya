using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Interfaces;
using MediatR;

namespace Asisya.ProviderOptimizer.Application.Queries;

public record GetAllAssistanceCasesQuery() : IRequest<IEnumerable<AssistanceCaseResponseDto>>;

public record GetAssistanceCaseByIdQuery(Guid CaseId) : IRequest<AssistanceCaseResponseDto?>;

public class GetAssistanceCasesQueriesHandler :
    IRequestHandler<GetAllAssistanceCasesQuery, IEnumerable<AssistanceCaseResponseDto>>,
    IRequestHandler<GetAssistanceCaseByIdQuery, AssistanceCaseResponseDto?>
{
    private readonly IAssistanceCaseRepository _caseRepository;

    public GetAssistanceCasesQueriesHandler(IAssistanceCaseRepository caseRepository)
    {
        _caseRepository = caseRepository;
    }

    public async Task<IEnumerable<AssistanceCaseResponseDto>> Handle(GetAllAssistanceCasesQuery request, CancellationToken cancellationToken)
    {
        var cases = await _caseRepository.GetAllAsync(cancellationToken);
        return cases.Select(MapToDto);
    }

    public async Task<AssistanceCaseResponseDto?> Handle(GetAssistanceCaseByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await _caseRepository.GetByIdAsync(request.CaseId, cancellationToken);
        if (item == null) return null;
        return MapToDto(item);
    }

    private static AssistanceCaseResponseDto MapToDto(Domain.Entities.AssistanceCase item)
    {
        return new AssistanceCaseResponseDto(
            item.Id,
            item.CaseNumber,
            item.AssistanceRequestId,
            item.ProviderId,
            item.Provider?.Name ?? "Proveedor",
            item.Provider?.Phone ?? "+57300",
            item.ServiceType,
            item.ClientLatitude,
            item.ClientLongitude,
            item.DistanceKm,
            item.EstimatedEtaMinutes,
            item.Status,
            item.NotificationSent,
            item.NotificationSentAt,
            item.CreatedAt,
            item.UpdatedAt,
            item.CompletedAt,
            item.StatusLogs.Select(l => new CaseStatusLogDto(l.Id, l.Status, l.Notes, l.Timestamp))
        );
    }
}
