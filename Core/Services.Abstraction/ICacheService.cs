namespace Services.Abstraction
{
    public interface ICacheService
    {
        public Task SetCacheValueAsync(string key, object value, TimeSpan Duration);
        public Task<string?> GetCacheValueAsync(string key);
    }
}
