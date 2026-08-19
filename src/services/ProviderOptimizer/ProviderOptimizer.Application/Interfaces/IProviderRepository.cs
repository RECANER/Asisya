using Asisya.ProviderOptimizer.Domain.Entities;

namespace Asisya.ProviderOptimizer.Application.Interfaces;

public interface IProviderRepository
{
    Task<IEnumerable<Provider>> GetAvailableProvidersAsync(
        string? serviceType,
        double? latitude,
        double? longitude,
        double? radiusKm,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Provider>> GetAllProvidersAsync(CancellationToken cancellationToken = default);

    Task<Provider?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(Provider provider, CancellationToken cancellationToken = default);

    Task UpdateAsync(Provider provider, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task SeedInitialDataAsync(CancellationToken cancellationToken = default);
}
