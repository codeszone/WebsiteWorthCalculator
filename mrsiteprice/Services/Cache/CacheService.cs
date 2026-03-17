namespace mrsiteprice.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Caching;
    using System.Threading.Tasks;

    public sealed class CacheService : ICacheService
    {
        private readonly MemoryCache memoryCache;

        #region Constructors

        public CacheService()
        {
            this.memoryCache = MemoryCache.Default;
        }

        public CacheService(MemoryCache memoryCache)
        {
            this.memoryCache = memoryCache;
        } 

        #endregion

        #region Public Properties

        public long Count
        {
            get { return this.memoryCache.GetCount(); }
        } 

        #endregion

        #region Public Methods

        public void AddOrUpdate<T>(
            string key,
            T value,
            Action<string, T> afterItemRemoved = null,
            Action<string, T> beforeItemRemoved = null) where T : class
        {
            this.AddOrUpdate(key, value, null, null, afterItemRemoved, beforeItemRemoved);
        }

        public void AddOrUpdate<T>(
            string key,
            T value,
            DateTimeOffset absoluteExpiration,
            Action<string, T> afterItemRemoved = null,
            Action<string, T> beforeItemRemoved = null) where T : class
        {
            this.AddOrUpdate(key, value, absoluteExpiration, null, afterItemRemoved, beforeItemRemoved);
        }

        public void AddOrUpdate<T>(
            string key,
            T value,
            TimeSpan slidingExpiration,
            Action<string, T> afterItemRemoved = null,
            Action<string, T> beforeItemRemoved = null) where T : class
        {
            this.AddOrUpdate(key, value, null, slidingExpiration, afterItemRemoved, beforeItemRemoved);
        }

        public void Clear()
        {
            foreach (KeyValuePair<string, object> item in this.memoryCache.ToArray())
            {
                this.memoryCache.Remove(item.Key);
            }
        }

        public bool Contains(string key)
        {
            return this.memoryCache.Contains(key);
        }

        public T Get<T>(string key) where T : class
        {
            return (T)this.memoryCache.Get(key);
        }

        public T GetOrAdd<T>(
            string key,
            Func<T> value,
            Action<string, T> afterItemRemoved = null,
            Action<string, T> beforeItemRemoved = null) where T : class
        {
            return this.GetOrAdd(key, value, null, null, afterItemRemoved, beforeItemRemoved);
        }

        public T GetOrAdd<T>(
            string key,
            Func<T> value,
            DateTimeOffset absoluteExpiration,
            Action<string, T> afterItemRemoved = null,
            Action<string, T> beforeItemRemoved = null) where T : class
        {
            return this.GetOrAdd(key, value, absoluteExpiration, null, afterItemRemoved, beforeItemRemoved);
        }

        public T GetOrAdd<T>(
            string key,
            Func<T> value,
            TimeSpan slidingExpiration,
            Action<string, T> afterItemRemoved = null,
            Action<string, T> beforeItemRemoved = null) where T : class
        {
            return this.GetOrAdd(key, value, null, slidingExpiration, afterItemRemoved, beforeItemRemoved);
        }

        public Task<T> GetOrAddAsync<T>(
            string key,
            Func<Task<T>> value,
            Action<string, T> afterItemRemoved = null,
            Action<string, T> beforeItemRemoved = null) where T : class
        {
            return this.GetOrAddAsync(key, value, null, null, afterItemRemoved, beforeItemRemoved);
        }

        public Task<T> GetOrAddAsync<T>(
            string key,
            Func<Task<T>> value,
            DateTimeOffset absoluteExpiration,
            Action<string, T> afterItemRemoved = null,
            Action<string, T> beforeItemRemoved = null) where T : class
        {
            return this.GetOrAddAsync(key, value, absoluteExpiration, null, afterItemRemoved, beforeItemRemoved);
        }

        public Task<T> GetOrAddAsync<T>(
            string key,
            Func<Task<T>> value,
            TimeSpan slidingExpiration,
            Action<string, T> afterItemRemoved = null,
            Action<string, T> beforeItemRemoved = null) where T : class
        {
            return this.GetOrAddAsync(key, value, null, slidingExpiration, afterItemRemoved, beforeItemRemoved);
        }

        public void Remove(string key)
        {
            this.memoryCache.Remove(key);
        }

        #endregion

        #region Private Methods

        private T GetOrAdd<T>(
            string key,
            Func<T> getValue,
            DateTimeOffset? absoluteExpiration,
            TimeSpan? slidingExpiration,
            Action<string, T> afterItemRemoved,
            Action<string, T> beforeItemRemoved) where T : class
        {
            T value = this.Get<T>(key);

            if (value == null)
            {
                value = getValue();
                this.AddOrUpdate(
                    key,
                    value,
                    absoluteExpiration,
                    slidingExpiration,
                    afterItemRemoved,
                    beforeItemRemoved);
            }

            return value;
        }

        private async Task<T> GetOrAddAsync<T>(
            string key,
            Func<Task<T>> getValue,
            DateTimeOffset? absoluteExpiration,
            TimeSpan? slidingExpiration,
            Action<string, T> afterItemRemoved,
            Action<string, T> beforeItemRemoved) where T : class
        {
            T value = this.Get<T>(key);

            if (value == null)
            {
                value = await getValue();
                this.AddOrUpdate(
                    key,
                    value,
                    absoluteExpiration,
                    slidingExpiration,
                    afterItemRemoved,
                    beforeItemRemoved);
            }

            return value;
        }

        private void AddOrUpdate<T>(
            string key,
            T value,
            DateTimeOffset? absoluteExpiration,
            TimeSpan? slidingExpiration,
            Action<string, T> afterItemRemoved,
            Action<string, T> beforeItemRemoved) where T : class
        {
            CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();

            if (absoluteExpiration.HasValue)
            {
                cacheItemPolicy.AbsoluteExpiration = absoluteExpiration.Value;
            }

            if (slidingExpiration.HasValue)
            {
                cacheItemPolicy.SlidingExpiration = slidingExpiration.Value;
            }

            if (afterItemRemoved != null)
            {
                cacheItemPolicy.RemovedCallback = x => afterItemRemoved(
                    x.CacheItem.Key,
                    (T)x.CacheItem.Value);
            }

            if (beforeItemRemoved != null)
            {
                cacheItemPolicy.UpdateCallback = x => beforeItemRemoved(
                    x.UpdatedCacheItem.Key,
                    (T)x.UpdatedCacheItem.Value);
            }

            this.memoryCache.Set(key, value, cacheItemPolicy);
        }

        #endregion
    }
}