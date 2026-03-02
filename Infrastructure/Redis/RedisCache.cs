using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace Infrastructure.Redis;

public class RedisCache : IRedisCache
{
    private readonly IDistributedCache _cache;

    public RedisCache(IDistributedCache cache)
    {
        _cache = cache;
    }
    
    public async Task<T?> GetDataAsync<T>(string key, CancellationToken token = default)
    {
        var json = await _cache.GetStringAsync(key, token);
        return json != null 
            ? JsonSerializer.Deserialize<T>(json)
            : default;
    }

    public async Task SetDataAsync<T>(string key, T value, int timeSpan = 10, CancellationToken token = default)
    {
        var option = new DistributedCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(timeSpan));
        
        var json = JsonSerializer.Serialize(value);
        await _cache.SetStringAsync(key, json, option, token);
    }

    public async Task RemoveDataAsync(string key, CancellationToken token = default)
    {
        await _cache.RemoveAsync(key, token);
    }
}