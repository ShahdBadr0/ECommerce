using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
   public interface IBasketRepsitory
    {
        //GetBasket
        Task<CustomerBasket?> GetBasketAsync(string id);

        //DeleteBasket
        Task<bool> DeleteBasketAsync(string id);

        //UpdateOrCreateBasket
        Task<CustomerBasket?> UpdateBasket(CustomerBasket basket , TimeSpan? TimeToLive = null);
    }
}
