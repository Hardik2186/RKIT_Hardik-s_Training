using System;
using Framework.Models.DTO;

namespace Framework.Handlers
{
    public class RedisCacheHandler
    {
        private readonly RedisCache redisCache = new RedisCache();

        public CacheDataResponse GetData()
        {
            string key = "expense-cache";

            string cachedData = redisCache.Get(key);

            if (!string.IsNullOrEmpty(cachedData))
            {
                string[] values = cachedData.Split('|');

                return new CacheDataResponse
                {
                    id = int.Parse(values[0]),
                    message = values[1],
                    generatedAt = values[2],
                    source = "Redis Cache HIT"
                };
            }

            CacheDataResponse data = new CacheDataResponse
            {
                id = 1,
                message = "Data came from server.",
                generatedAt = DateTime.Now.ToString("HH:mm:ss"),
                source = "Server"
            };

            string value = data.id + "|" + data.message + "|" + data.generatedAt;

            redisCache.Set(key, value);

            return data;
        }

        public void ClearCache()
        {
            redisCache.Delete("expense-cache");
        }
    }
}