using Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistance.Repositories
{
    public class BasketRepository(IConnectionMultiplexer connectionMultiplexer) : IBasketRepsitory
    {
        private readonly IDatabase _database= connectionMultiplexer.GetDatabase();
        public async Task<bool> DeleteBasketAsync(string id)
        =>await _database.KeyDeleteAsync(id);

        public async Task<CustomerBasket?> GetBasketAsync(string id)
        {
            var value = await _database.StringGetAsync(id); //JSON
            if (value.IsNullOrEmpty) return null;
            return JsonSerializer.Deserialize<CustomerBasket?>(value); // retrive ==> C# OBJECT [DESIRIALIZE]
        }

        public async Task<CustomerBasket?> UpdateBasket(CustomerBasket basket, TimeSpan? TimeToLive = null)
        {
            // add , update ==> JSON [SERIALIZE]
            var JsonBasket = JsonSerializer.Serialize(basket);
            var isCreatedOrUpdated= await _database.StringSetAsync(basket.Id,JsonBasket,TimeToLive ?? TimeSpan.FromDays(30));
            return isCreatedOrUpdated ? await GetBasketAsync(basket.Id) : null;
        }
    }
}
