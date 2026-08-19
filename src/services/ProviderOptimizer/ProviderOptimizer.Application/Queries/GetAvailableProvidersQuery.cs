using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Interfaces;
using MediatR;

namespace Asisya.ProviderOptimizer.Application.Queries;

public record GetAvailableProvidersQuery(
    string? ServiceType,
    double? Latitude,
    double? Longitude,
    double? RadiusKm
) : IRequest<IEnumerable<AvailableProviderDto>>;

public class GetAvailableProvidersQueryHandler : IRequestHandler<GetAvailableProvidersQuery, IEnumerable<AvailableProviderDto>>
{
    private readonly IProviderRepository _providerRepository;

    public GetAvailableProvidersQueryHandler(IProviderRepository providerRepository)
    {
        _providerRepository = providerRepository;
    }

    public async Task<IEnumerable<AvailableProviderDto>> Handle(GetAvailableProvidersQuery request, CancellationToken cancellationToken)
    {
        var providers = await _providerRepository.GetAvailableProvidersAsync(
            request.ServiceType, request.Latitude, request.Longitude, request.RadiusKm, cancellationToken);

        return providers.Select(p => new AvailableProviderDto(
            p.Id,
            p.Name,
            p.Phone,
            p.ServiceType,
            p.Latitude,
            p.Longitude,
            p.IsAvailable,
            p.Rating
        ));
    }
}
