using ShippingAddress = Domain.Entities.OrderEntities.Address;

namespace Domain.Entities.OrderEntities
{
    public class Order : BaseEntity<Guid>
    {
        public Order()
        {
            
        }
        public Order(string userEmail,
            ShippingAddress shippingAddress,
            ICollection<OrderItem> orderItems,
            DeliveryMethod deliveryMethod,
            decimal subTotal,
            // paymnet module
            string paymentIntentId)
        {
            UserEmail = userEmail;
            ShippingAddress = shippingAddress;
            this.orderItems = orderItems;
            DeliveryMethod = deliveryMethod;
            SubTotal = subTotal;
            //payment module
            PaymentIntentId = paymentIntentId;
        }

        public string UserEmail { get; set; }
        public ShippingAddress ShippingAddress { get; set; }
        //order ==> sandwich [orderItem1] - coffee[orderItem2] - chocolate[orderItem3] 
        public ICollection<OrderItem> orderItems { get; set; } = new List<OrderItem>();
        public OrderPaymentStatus PaymentStatus { get; set; } = OrderPaymentStatus.Pending;
        public DeliveryMethod DeliveryMethod { get; set; }
        public int? DeliveryMethodId { get; set; }
        public decimal SubTotal { get; set; } // orderItem.Price * orderItem.Quantity // Total ==> SubTotal + ShippingPrice
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
    

        // payment module
        public string PaymentIntentId { get; set; }

    }
}
