using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface ICacheRepository
    {
        // Get & Set Cache Response

        // SET [Key, Value, Time To Live [Expire Time]] 
        public Task SetAsync(string key, object value,TimeSpan Duration);

        //Get
        public Task<string?> GetAsync(string key);
    }
}
