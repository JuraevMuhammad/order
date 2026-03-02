namespace Infrastructure.Redis;

public interface IRedisCache
{
    Task<T?> GetDataAsync<T>(string key, CancellationToken token = default);
    Task SetDataAsync<T>(string key, T value, int timeSpan = 10, CancellationToken token = default);
    Task RemoveDataAsync(string key, CancellationToken token = default);
}