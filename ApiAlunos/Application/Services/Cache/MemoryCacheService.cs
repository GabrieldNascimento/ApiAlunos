using ApiAlunos.Application.Services.Cache.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace ApiAlunos.Application.Services.Cache
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _cache;
        private readonly HashSet<string> _allKeys = new(); // guarda todas as chaves

        public MemoryCacheService(IMemoryCache cache) {
            _cache = cache;
        }

        public Task<T?> GetAsync<T>(string key) {
            _cache.TryGetValue(key, out T? value);
            return Task.FromResult(value);
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(5)
            }
            // callback para remover a chave da lista se expirar
            .RegisterPostEvictionCallback((k, _, _, _) =>
            {
                _allKeys.Remove((string)k);
            });

            _cache.Set(key, value, options);
            _allKeys.Add(key); // adiciona à lista de chaves

            return Task.CompletedTask;
        }

        public void Remove(string key) {
            _cache.Remove(key);
            _allKeys.Remove(key);
        }

        public void RemoveByPrefix(string prefix) {
            var keysToRemove = _allKeys.Where(k => k.StartsWith(prefix)).ToList();
            foreach (var key in keysToRemove) {
                _cache.Remove(key);
                _allKeys.Remove(key);
            }
        }


        public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null) {
            var cached = await GetAsync<T>(key);
            if (cached != null) return cached;

            var value = await factory();
            await SetAsync(key, value, expiration);
            return value;
        }

    }
}
