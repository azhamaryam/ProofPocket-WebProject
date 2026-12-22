using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace ProofPocket.Services
{
    /// <summary>
    /// Demonstrates both in-process IMemoryCache and IDistributedCache.
    /// Distributed memory is used by default; Redis can be configured for multi-server deployments.
    /// </summary>
    public class CacheService
    {
        private readonly IMemoryCache _memory;
        private readonly IDistributedCache _distributed;

        public CacheService(IMemoryCache memory, IDistributedCache distributed)
        {
            _memory = memory;
            _distributed = distributed;
        }

        public T GetOrCreateMemory<T>(string key, Func<T> factory, TimeSpan lifetime)
        {
            return _memory.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = lifetime;
                return factory();
            })!;
        }

        public async Task SetDistributedAsync<T>(string key, T value, TimeSpan lifetime)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = lifetime
            };
            await _distributed.SetStringAsync(key, JsonSerializer.Serialize(value), options);
        }

        public async Task<T?> GetDistributedAsync<T>(string key)
        {
            var json = await _distributed.GetStringAsync(key);
            return json is null ? default : JsonSerializer.Deserialize<T>(json);
        }

        public Task RemoveDistributedAsync(string key) => _distributed.RemoveAsync(key);
    }
}
