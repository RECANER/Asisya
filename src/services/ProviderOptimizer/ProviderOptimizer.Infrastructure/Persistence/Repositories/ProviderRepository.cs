using Asisya.ProviderOptimizer.Application.Interfaces;
using Asisya.ProviderOptimizer.Domain.Entities;
using Asisya.ProviderOptimizer.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Asisya.ProviderOptimizer.Infrastructure.Persistence.Repositories;

public class ProviderRepository : IProviderRepository
{
    private readonly ProviderDbContext _context;
    private readonly ILogger<ProviderRepository> _logger;

    public ProviderRepository(ProviderDbContext context, ILogger<ProviderRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Provider>> GetAvailableProvidersAsync(
        string? serviceType,
        double? latitude,
        double? longitude,
        double? radiusKm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Providers.AsNoTracking().Where(p => p.IsAvailable);

        if (!string.IsNullOrWhiteSpace(serviceType))
        {
            query = query.Where(p => p.ServiceType.ToLower() == serviceType.ToLower());
        }

        var providers = await query.ToListAsync(cancellationToken);

        if (latitude.HasValue && longitude.HasValue && radiusKm.HasValue)
        {
            var clientLoc = new GeoLocation(latitude.Value, longitude.Value);
            providers = providers
                .Where(p => clientLoc.DistanceToKm(p.Location) <= radiusKm.Value)
                .ToList();
        }

        return providers;
    }

    public async Task<IEnumerable<Provider>> GetAllProvidersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Providers.AsNoTracking().OrderByDescending(p => p.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<Provider?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Providers.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task AddAsync(Provider provider, CancellationToken cancellationToken = default)
    {
        await _context.Providers.AddAsync(provider, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Provider provider, CancellationToken cancellationToken = default)
    {
        if (_context.Entry(provider).State == EntityState.Detached)
        {
            _context.Providers.Update(provider);
        }
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex, "Concurrency conflict detected when updating Provider {ProviderId}", provider.Id);
            throw new InvalidOperationException($"Provider {provider.Name} was updated by another concurrent request.", ex);
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var provider = await GetByIdAsync(id, cancellationToken);
        if (provider != null)
        {
            _context.Providers.Remove(provider);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task SeedInitialDataAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Providers.AnyAsync(cancellationToken))
            return;

        _logger.LogInformation("Seeding initial providers data for ASISYA (Bogotá Region)...");

        // Coordinates around Bogotá, Colombia for realistic distance/ETA testing
        var initialProviders = new List<Provider>
        {
            // Grúas (TowTruck)
            new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Grúas Express Norte", "+573001234567", "TowTruck", 4.7110, -74.0721, 4.8),
            new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Asistencia Vial Chapinero", "+573002345678", "TowTruck", 4.6533, -74.0628, 4.5),
            new(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Grúas Rápido Teusaquillo", "+573003456789", "TowTruck", 4.6300, -74.0800, 4.9),
            new(Guid.Parse("44444444-4444-4444-4444-444444444444"), "Grúas del Sur Kennedy", "+573004567890", "TowTruck", 4.6250, -74.1500, 4.2),

            // Cerrajería Vehicular (Locksmith)
            new(Guid.Parse("55555555-5555-5555-5555-555555555555"), "Cerrajería Móvil 24/7 Zona Rosa", "+573005678901", "Locksmith", 4.6660, -74.0550, 4.7),
            new(Guid.Parse("66666666-6666-6666-6666-666666666666"), "Llaves y Auxilio Suba", "+573006789012", "Locksmith", 4.7400, -74.0850, 4.6),

            // Auxilio de Batería (BatteryAux)
            new(Guid.Parse("77777777-7777-7777-7777-777777777777"), "Baterías Ya! Usaquén", "+573007890123", "BatteryAux", 4.6980, -74.0300, 4.9),
            new(Guid.Parse("88888888-8888-8888-8888-888888888888"), "Auxilio Eléctrico Fontibón", "+573008901234", "BatteryAux", 4.6700, -74.1400, 4.4)
        };

        await _context.Providers.AddRangeAsync(initialProviders, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Seeded {Count} initial providers successfully.", initialProviders.Count);
    }
}
