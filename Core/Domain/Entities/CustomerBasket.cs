using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class CustomerBasket //Cart ==> Id , Items : Products
    {
        public string Id { get; set; }
        public IEnumerable<BasketItem> Items { get; set; }
       
        // Payment Module
        public string? PaymentIntentId { get; set; }
        public string? ClientSecret { get; set; }
        public decimal? ShippingPrice { get; set; }
        public int? DeliveryMethodId { get; set; }
    }
}
