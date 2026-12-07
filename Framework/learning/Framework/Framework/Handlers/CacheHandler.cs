using System;
using Framework.Models.DTO;
using System.Runtime.Caching;

namespace Framework.Handlers
{
    public class CacheHandler
    {
        private readonly MemoryCache cache = MemoryCache.Default; // it store data in RAM
        public CacheDataResponse GetCacheData()
        {
            return new CacheDataResponse
            {
                id = 1,
                message = "This response is cacheable.",
                generatedAt = DateTime.Now.ToString("HH:mm:ss")
            };
        }

        public CacheDataResponse GetETagData()
        {
            return new CacheDataResponse
            {
                id = 1,
                message = "This response uses ETag.",
                generatedAt = "10:00:00"
            };
        }

        public CacheDataResponse GetServerCacheData()
        {
            string key = "expense-cache";

            CacheDataResponse cachedData = cache.Get(key) as CacheDataResponse;

            if (cachedData != null)
            {
                return cachedData;
            }

            CacheDataResponse data = new CacheDataResponse
            {
                id = 1,
                message = "Data came from server.",
                generatedAt = DateTime.Now.ToString("HH:mm:ss")
            };

            cache.Set(
                key,
                data,
                DateTimeOffset.Now.AddSeconds(60) //it include UTC offset
            );
            var test = cache.Get(key);

            return data;
        }

        public CacheDataResponse GetCachedData()
        {
            return cache.Get("expense-cache") as CacheDataResponse;
        }
    }
}