using StackExchange.Redis;
using System;

namespace Framework.Handlers
{
    public class RedisCache
    {
        private static readonly ConnectionMultiplexer redis = ConnectionMultiplexer.Connect("127.0.0.1:6379");

        private readonly IDatabase database;

        public RedisCache()
        {
            database = redis.GetDatabase();
        }

        public void Set(string key, string value)
        {
            database.StringSet(key, value, TimeSpan.FromSeconds(5));
        }

        public string Get(string key)
        {
            return database.StringGet(key);
        }

        public void Delete(string key)
        {
            database.KeyDelete(key);
        }
    }
}