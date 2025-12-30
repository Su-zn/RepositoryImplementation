using Microsoft.Extensions.Caching.Distributed;
using Repositories_Implementation.Services.RedisCashing;
using StackExchange.Redis;
using System.Text.Json;

namespace Repositories_Implementation.Services.RedisCaching
{
    public class RedisCachingServices : IRedisCaching
    {
        private readonly IDistributedCache _cacheDb;
        public RedisCachingServices(IDistributedCache? redis )
        {
            _cacheDb = redis;
        }
        public async Task<T?> GetEmployeeData<T>(string key)
        {
            var data = await _cacheDb.GetStringAsync(key);
            if (data is null)
            {
                return default;
            }
            var Results = JsonSerializer.Deserialize<T>(data);
            return Results;

        }

        public async Task SetData<T>(string key , T data)
        {
            var options = new DistributedCacheEntryOptions()
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
            };

            var Serializer = JsonSerializer.Serialize(data);

            await _cacheDb.SetStringAsync(key, Serializer , options);
        }
    }
}
