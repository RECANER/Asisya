using Asisya.ProviderOptimizer.Domain.Entities;
using Asisya.ProviderOptimizer.Domain.Services;
using Asisya.ProviderOptimizer.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Asisya.ProviderOptimizer.UnitTests;

public class ProviderOptimizerEngineTests
{
    private readonly ProviderOptimizationEngine _engine;

    public ProviderOptimizerEngineTests()
    {
        _engine = new ProviderOptimizationEngine();
    }

    [Fact]
    public void SelectOptimalProvider_ShouldSelectClosestAndHighestRatedProvider()
    {
        // Arrange: Client location at Bogotá Center (4.6500, -74.0500)
        var clientLocation = new GeoLocation(4.6500, -74.0500);

        var providers = new List<Provider>
        {
            // Provider 1: Very close (Chapinero), rating 4.8
            new(Guid.NewGuid(), "Grúa Chapinero", "+573001111111", "TowTruck", 4.6533, -74.0628, 4.8),
            // Provider 2: Further away (Suba), rating 4.5
            new(Guid.NewGuid(), "Grúa Suba", "+573002222222", "TowTruck", 4.7400, -74.0850, 4.5),
            // Provider 3: Unavailable
            new(Guid.NewGuid(), "Grúa Ocupada", "+573003333333", "TowTruck", 4.6510, -74.0510, 5.0)
        };
        providers[2].ReserveForService(); // Mark as unavailable

        // Act
        var result = _engine.SelectOptimalProvider(providers, clientLocation, maxSearchRadiusKm: 20.0);

        // Assert
        result.Should().NotBeNull();
        result!.Provider.Name.Should().Be("Grúa Chapinero");
        result.DistanceKm.Should().BeLessThan(3.0);
        result.EstimatedEtaMinutes.Should().BeGreaterThan(0);
        result.OptimizationScore.Should().BeGreaterThan(0);
    }

    [Fact]
    public void SelectOptimalProvider_ShouldReturnNull_WhenNoProvidersWithinRadius()
    {
        // Arrange: Client at Medellín (6.2442, -75.5812) while providers are in Bogotá
        var clientLocation = new GeoLocation(6.2442, -75.5812);

        var providers = new List<Provider>
        {
            new(Guid.NewGuid(), "Grúa Bogotá", "+573001111111", "TowTruck", 4.6533, -74.0628, 4.8)
        };

        // Act
        var result = _engine.SelectOptimalProvider(providers, clientLocation, maxSearchRadiusKm: 15.0);

        // Assert
        result.Should().BeNull();
    }
}
