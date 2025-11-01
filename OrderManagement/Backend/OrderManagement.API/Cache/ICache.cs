using Microsoft.Extensions.Caching.Memory;

namespace OrderManagement.API.Cache;

public interface ICache
{
    T? Get<T>(string key);
    void Set<T>(string key, T value, TimeSpan ttl);
}

public class MemoryCacheService : ICache
{
    private readonly IMemoryCache _cache;
    public MemoryCacheService(IMemoryCache cache) { _cache = cache; }
    public T? Get<T>(string key) => _cache.TryGetValue(key, out T? value) ? value : default;
    public void Set<T>(string key, T value, TimeSpan ttl) => _cache.Set(key, value, ttl);
}


