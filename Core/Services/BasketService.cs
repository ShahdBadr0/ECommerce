using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Domain.Exceptions;
using Services.Abstraction;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    class BasketService(IBasketRepsitory _basketRepsitory, IMapper _mapper) : IBasketService
    {
        public async Task<bool> DeleteBasketAsync(string id)
        => await _basketRepsitory.DeleteBasketAsync(id);

        public async Task<BasketDto?> GetBasketAsync(string id)
        {
           // GetBasket , Basket is null
           var basket = await _basketRepsitory.GetBasketAsync(id);
            return basket is null ? throw new BasketNotFoundException(id) : _mapper.Map<BasketDto>(basket);
        }

        public async Task<BasketDto?> UpdateBasketAsync(BasketDto? basket)
        {
            var customerBasket=await _basketRepsitory.UpdateBasket(_mapper.Map<CustomerBasket>(basket));
            return customerBasket is null ? throw new Exception ("Can Not Update The Basket Now !!") : _mapper.Map<BasketDto>(customerBasket);
        }
    }
}
