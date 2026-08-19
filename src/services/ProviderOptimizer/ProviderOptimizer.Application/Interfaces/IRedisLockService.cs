namespace Asisya.ProviderOptimizer.Application.Interfaces;

public interface IRedisLockService
{
    Task<bool> AcquireLockAsync(string resourceKey, string lockValue, TimeSpan expiry);
    Task<bool> ReleaseLockAsync(string resourceKey, string lockValue);
}
