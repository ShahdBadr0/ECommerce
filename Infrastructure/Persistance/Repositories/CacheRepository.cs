using StackExchange.Redis;

namespace Persistance.Repositories
{
    public class CacheRepository(IConnectionMultiplexer connectionMultiplexer) : ICacheRepository
    {
        private readonly IDatabase _database = connectionMultiplexer.GetDatabase();
        public async Task<string?> GetAsync(string key)
        {
            var value = await _database.StringGetAsync(key);
            return value.IsNullOrEmpty ? default : value;
        }

        public async Task SetAsync(string key, object value, TimeSpan Duration)
        {
            var serilizedObject = JsonSerializer.Serialize(value);
            await _database.StringSetAsync(key, serilizedObject, Duration);

        }
    }
}
