using AutoMapper;
using Domain.Entities;
using Shared.DTOs;

namespace Services.Mapping_Profile
{
    public class BasketProfile : Profile
    {
        public BasketProfile() 
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            //Map BasketItem ==> BasketItemDto

            CreateMap<BasketItem, BasketItemDto>().ReverseMap();
        
        }
    }
}
   
