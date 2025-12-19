using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Domain.Entities.OrderEntities;
using Domain.Exceptions;
using Services.Abstraction;
using Services.Specification;
using Shared.OrderModels;
using System.Dynamic;
using ShippingAddress = Domain.Entities.OrderEntities.Address;

namespace Services
{
    public class OrderService(IMapper _mapper, IBasketRepsitory _basketRepsitory, IUnitOfWork unitOfWork) : IOrderService
    {
        public async Task<OrderResult> CreateOrderAsync(OrderRequest request, string userEmail)
        {
            // Address [shipping Address]
            var shippingAddress = _mapper.Map<ShippingAddress>(request.ShippingAddress); // Address

            // orderItem ==> basket [basketId] ==> basketItem ==> orderitem
            var basket = await _basketRepsitory.GetBasketAsync(request.BasketId) ?? throw new BasketNotFoundException(request.BasketId);
            var orderItems = new List<OrderItem>();
            foreach (var item in basket.Items)
            {
                var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id)
                    ?? throw new ProductNotFoundException(item.Id);
                // علشان ال orderItem ==> complex من جوا هنكريت ميثود [CreateOrderItem]
                orderItems.Add(CreateOrderItem(item, product));
            }

            // DeliveryMethod
            var deliveryMethod = await unitOfWork.GetRepository<DeliveryMethod,int>().GetByIdAsync(request.DeliveryMethodId)
                ?? throw new DeliveryMethodNotFoundException(request.DeliveryMethodId);

            // SubTotal
            var orderRepo = unitOfWork.GetRepository<Order, Guid>();
            var existingOrder = await orderRepo.GetByIdAsync(new OrderWithPaymentIntentIdSpecifications(basket.PaymentIntentId));
            if (existingOrder != null)
            {
                orderRepo.Delete(existingOrder);
            }
            var subTotal=orderItems.Sum(item=>item.Price*item.Quantity);

            // create order
            var order=new Order(userEmail, shippingAddress, orderItems,deliveryMethod,subTotal,basket.PaymentIntentId);
            
            // save db
            await orderRepo.AddAsync(order);
            await unitOfWork.SaveChangesAsync();

            // map , return
            return _mapper.Map<OrderResult>(order);

            
        }

        private OrderItem CreateOrderItem(BasketItem item, Product product)
        => new OrderItem(new ProductInOrderItem(product.Id, product.Name, product.PictureUrl),
             item.Quantity, product.Price);


        public async Task<IEnumerable<DeliveryMethodResult>> GetDeliveryMethodsAsync()
        {
            var methods=await unitOfWork.GetRepository<DeliveryMethod,int>().GetAllAsync();
            return _mapper.Map<IEnumerable<DeliveryMethodResult>>(methods);
        }

        public async Task<OrderResult> GetOrderByIdAsync(Guid id)
        {
            var order=await unitOfWork.GetRepository<Order,Guid>().GetByIdAsync(new OrderWithIncludesSpecifications(id)) ?? throw new OrderNotFoundException(id);
            return _mapper.Map<OrderResult>(order);
        }
        public async Task<IEnumerable<OrderResult>> GetAllOrdersByEmailAsync(string userEmail)
        {
            var order = await unitOfWork.GetRepository<Order, Guid>().GetAllAsync(new OrderWithIncludesSpecifications(userEmail));
            return _mapper.Map<IEnumerable<OrderResult>>(order);
        }




    }
}
