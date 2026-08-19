using Asisya.ProviderOptimizer.Domain.Entities;
using Asisya.ProviderOptimizer.Domain.ValueObjects;

namespace Asisya.ProviderOptimizer.Domain.Services;

public record ProviderCandidateResult(
    Provider Provider,
    double DistanceKm,
    int EstimatedEtaMinutes,
    double OptimizationScore
);

public interface IProviderOptimizationEngine
{
    ProviderCandidateResult? SelectOptimalProvider(
        IEnumerable<Provider> availableProviders,
        GeoLocation clientLocation,
        double maxSearchRadiusKm);
}
