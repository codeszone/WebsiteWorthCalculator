using Microsoft.Extensions.Caching.Memory;

namespace MrSitePrice.Net8.Services.Cache
{
    public interface ICacheService
    {
        long Count { get; }
        void AddOrUpdate<T>(string key, T value) where T : class;
        void AddOrUpdate<T>(string key, T value, DateTimeOffset absoluteExpiration) where T : class;
        void AddOrUpdate<T>(string key, T value, TimeSpan slidingExpiration) where T : class;
        void Clear();
        bool Contains(string key);
        T? Get<T>(string key) where T : class;
        T GetOrAdd<T>(string key, Func<T> value) where T : class;
        T GetOrAdd<T>(string key, Func<T> value, DateTimeOffset absoluteExpiration) where T : class;
        T GetOrAdd<T>(string key, Func<T> value, TimeSpan slidingExpiration) where T : class;
        Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> value) where T : class;
        Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> value, DateTimeOffset absoluteExpiration) where T : class;
        Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> value, TimeSpan slidingExpiration) where T : class;
        void Remove(string key);
    }

    public sealed class CacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly HashSet<string> _keys = new HashSet<string>();

        public CacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public long Count => _keys.Count;

        public void AddOrUpdate<T>(string key, T value) where T : class
        {
            _memoryCache.Set(key, value);
            _keys.Add(key);
        }

        public void AddOrUpdate<T>(string key, T value, DateTimeOffset absoluteExpiration) where T : class
        {
            _memoryCache.Set(key, value, absoluteExpiration);
            _keys.Add(key);
        }

        public void AddOrUpdate<T>(string key, T value, TimeSpan slidingExpiration) where T : class
        {
            _memoryCache.Set(key, value, slidingExpiration);
            _keys.Add(key);
        }

        public void Clear()
        {
            foreach (var key in _keys)
            {
                _memoryCache.Remove(key);
            }
            _keys.Clear();
        }

        public bool Contains(string key)
        {
            return _memoryCache.TryGetValue(key, out _);
        }

        public T? Get<T>(string key) where T : class
        {
            return _memoryCache.Get<T>(key);
        }

        public T GetOrAdd<T>(string key, Func<T> value) where T : class
        {
            return _memoryCache.GetOrCreate(key, entry =>
            {
                _keys.Add(key);
                return value();
            })!;
        }

        public T GetOrAdd<T>(string key, Func<T> value, DateTimeOffset absoluteExpiration) where T : class
        {
            return _memoryCache.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpiration = absoluteExpiration;
                _keys.Add(key);
                return value();
            })!;
        }

        public T GetOrAdd<T>(string key, Func<T> value, TimeSpan slidingExpiration) where T : class
        {
            return _memoryCache.GetOrCreate(key, entry =>
            {
                entry.SlidingExpiration = slidingExpiration;
                _keys.Add(key);
                return value();
            })!;
        }

        public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> value) where T : class
        {
            return (await _memoryCache.GetOrCreateAsync(key, async entry =>
            {
                _keys.Add(key);
                return await value();
            }))!;
        }

        public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> value, DateTimeOffset absoluteExpiration) where T : class
        {
            return (await _memoryCache.GetOrCreateAsync(key, async entry =>
            {
                entry.AbsoluteExpiration = absoluteExpiration;
                _keys.Add(key);
                return await value();
            }))!;
        }

        public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> value, TimeSpan slidingExpiration) where T : class
        {
            return (await _memoryCache.GetOrCreateAsync(key, async entry =>
            {
                entry.SlidingExpiration = slidingExpiration;
                _keys.Add(key);
                return await value();
            }))!;
        }

        public void Remove(string key)
        {
            _memoryCache.Remove(key);
            _keys.Remove(key);
        }
    }
}