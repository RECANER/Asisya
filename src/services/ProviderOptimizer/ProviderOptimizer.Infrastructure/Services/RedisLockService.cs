using Asisya.ProviderOptimizer.Application.Interfaces;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Asisya.ProviderOptimizer.Infrastructure.Services;

public class RedisLockService : IRedisLockService
{
    private readonly IConnectionMultiplexer? _redis;
    private readonly ILogger<RedisLockService> _logger;

    public RedisLockService(IConnectionMultiplexer? redis, ILogger<RedisLockService> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    public async Task<bool> AcquireLockAsync(string resourceKey, string lockValue, TimeSpan expiry)
    {
        if (_redis == null || !_redis.IsConnected)
        {
            _logger.LogWarning("Redis is not connected. Fallback to in-memory/DB lock for resource {ResourceKey}", resourceKey);
            return true; // Fallback to DB Optimistic Concurrency Token
        }

        try
        {
            var db = _redis.GetDatabase();
            var acquired = await db.StringSetAsync(resourceKey, lockValue, expiry, When.NotExists);
            if (acquired)
            {
                _logger.LogInformation("Redis Distributed Lock acquired for resource {ResourceKey} with TTL {Expiry}s", resourceKey, expiry.TotalSeconds);
            }
            else
            {
                _logger.LogWarning("Failed to acquire Redis Distributed Lock for resource {ResourceKey}. Resource is locked.", resourceKey);
            }
            return acquired;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error acquiring Redis Distributed Lock for {ResourceKey}", resourceKey);
            return true; // Graceful degradation to DB locking
        }
    }

    public async Task<bool> ReleaseLockAsync(string resourceKey, string lockValue)
    {
        if (_redis == null || !_redis.IsConnected)
            return true;

        try
        {
            var db = _redis.GetDatabase();
            const string luaScript = @"
                if redis.call('get', KEYS[1]) == ARGV[1] then
                    return redis.call('del', KEYS[1])
                else
                    return 0
                end";

            var result = await db.ScriptEvaluateAsync(luaScript, new RedisKey[] { resourceKey }, new RedisValue[] { lockValue });
            var released = (long)result == 1;
            if (released)
            {
                _logger.LogInformation("Redis Distributed Lock released for resource {ResourceKey}", resourceKey);
            }
            return released;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error releasing Redis Distributed Lock for {ResourceKey}", resourceKey);
            return false;
        }
    }
}
