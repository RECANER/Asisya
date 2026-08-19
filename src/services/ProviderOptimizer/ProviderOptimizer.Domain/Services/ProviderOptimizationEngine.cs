using Asisya.ProviderOptimizer.Domain.Entities;
using Asisya.ProviderOptimizer.Domain.ValueObjects;

namespace Asisya.ProviderOptimizer.Domain.Services;

public class ProviderOptimizationEngine : IProviderOptimizationEngine
{
    private const double DefaultAverageSpeedKmH = 35.0; // Urban traffic average speed in km/h
    private const int BaseDispatchTimeMinutes = 5;      // Base dispatch preparation time

    public ProviderCandidateResult? SelectOptimalProvider(
        IEnumerable<Provider> availableProviders,
        GeoLocation clientLocation,
        double maxSearchRadiusKm)
    {
        if (availableProviders == null || !availableProviders.Any())
            return null;

        var candidates = availableProviders
            .Where(p => p.IsAvailable)
            .Select(provider =>
            {
                var distanceKm = clientLocation.DistanceToKm(provider.Location);
                var etaMinutes = CalculateEstimatedEta(distanceKm);
                
                // Normalized Multi-criteria Score (0.0 to 10.0 scale):
                // - Rating contribution: up to 4.0 pts (Rating / 5.0 * 4.0)
                // - ETA contribution: up to 4.0 pts (Max 60 mins -> (60 - ETA) / 60 * 4.0)
                // - Distance contribution: up to 2.0 pts (Max 50 km -> (50 - Distance) / 50 * 2.0)
                var normalizedRatingScore = (provider.Rating / 5.0) * 4.0;
                var normalizedEtaScore = Math.Max(0, (60.0 - etaMinutes) / 60.0) * 4.0;
                var normalizedDistanceScore = Math.Max(0, (50.0 - distanceKm) / 50.0) * 2.0;

                var score = normalizedRatingScore + normalizedEtaScore + normalizedDistanceScore;
                
                return new
                {
                    Provider = provider,
                    DistanceKm = Math.Round(distanceKm, 2),
                    EtaMinutes = etaMinutes,
                    Score = Math.Round(score, 2)
                };
            })
            .Where(x => x.DistanceKm <= maxSearchRadiusKm)
            .OrderByDescending(x => x.Score)
            .ToList();

        if (!candidates.Any())
            return null;

        var best = candidates.First();
        return new ProviderCandidateResult(best.Provider, best.DistanceKm, best.EtaMinutes, best.Score);
    }

    private static int CalculateEstimatedEta(double distanceKm)
    {
        var travelTimeMinutes = (distanceKm / DefaultAverageSpeedKmH) * 60.0;
        return (int)Math.Ceiling(travelTimeMinutes) + BaseDispatchTimeMinutes;
    }
}
