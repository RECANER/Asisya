using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Interfaces;
using MediatR;

namespace Asisya.ProviderOptimizer.Application.Queries;

public record GetAllProvidersQuery() : IRequest<IEnumerable<ProviderDetailResponseDto>>;

public record GetProviderByIdQuery(Guid ProviderId) : IRequest<ProviderDetailResponseDto?>;

public class GetProvidersQueriesHandler :
    IRequestHandler<GetAllProvidersQuery, IEnumerable<ProviderDetailResponseDto>>,
    IRequestHandler<GetProviderByIdQuery, ProviderDetailResponseDto?>
{
    private readonly IProviderRepository _repository;

    public GetProvidersQueriesHandler(IProviderRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProviderDetailResponseDto>> Handle(GetAllProvidersQuery request, CancellationToken cancellationToken)
    {
        var providers = await _repository.GetAllProvidersAsync(cancellationToken);
        return providers.Select(p => new ProviderDetailResponseDto(
            p.Id,
            p.Name,
            p.Phone,
            p.ServiceType,
            p.Latitude,
            p.Longitude,
            p.IsAvailable,
            p.Rating,
            p.CreatedAt,
            p.LastAssignedAt
        ));
    }

    public async Task<ProviderDetailResponseDto?> Handle(GetProviderByIdQuery request, CancellationToken cancellationToken)
    {
        var p = await _repository.GetByIdAsync(request.ProviderId, cancellationToken);
        if (p == null) return null;

        return new ProviderDetailResponseDto(
            p.Id,
            p.Name,
            p.Phone,
            p.ServiceType,
            p.Latitude,
            p.Longitude,
            p.IsAvailable,
            p.Rating,
            p.CreatedAt,
            p.LastAssignedAt
        );
    }
}
