using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Services.Abstraction;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IProductService> _productService;
        private readonly Lazy<IBasketService> _basketService;
        private readonly Lazy<IAuthenticationService> _authenticationService;
        private readonly Lazy<IOrderService> _orderService;
        private readonly Lazy<IPaymentService> _paymentService;
        private readonly Lazy<ICacheService> _iCacheService;
        public ServiceManager(IUnitOfWork unitOfWork, IMapper mapper, IBasketRepsitory _basketRepository, UserManager<User> _userManager, IOptions<JwtOptions> options,IConfiguration configuration,ICacheRepository cacheRepository)
        {
            _productService = new Lazy<IProductService>(() => new ProductService(unitOfWork, mapper));
            _basketService = new Lazy<IBasketService>(() => new BasketService(_basketRepository, mapper));
            _authenticationService = new Lazy<IAuthenticationService>(() => new AuthenticationService(_userManager, options,mapper));
            _orderService=new Lazy<IOrderService>(()=>new OrderService( mapper,_basketRepository,unitOfWork));
            _paymentService=new Lazy<IPaymentService>(()=>new PaymentService(_basketRepository,unitOfWork,mapper,configuration));
            _iCacheService=new Lazy<ICacheService>(()=>new CasheService(cacheRepository));
        }
        public IProductService ProductService => _productService.Value;
        public IBasketService BasketService => _basketService.Value;
        public IAuthenticationService AuthenticationService => _authenticationService.Value;
        public IOrderService OrderService => _orderService.Value;
        public IPaymentService PaymentService=> _paymentService.Value;
        public ICacheService CacheService => _iCacheService.Value;
    }
}
