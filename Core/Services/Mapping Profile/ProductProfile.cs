using AutoMapper;
using Domain.Entities;
using Shared.DTOs;

namespace Services.Mapping_Profile
{
    class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // Create Mapping Profile For Product => ProductResultDto
            CreateMap<Product, ProductResultDto>()
                   .ForMember(D => D.BrandName, options => options.MapFrom(S =>
                    S.ProductBrand.Name))
                    .ForMember(D => D.TypeName, options => options.MapFrom(S =>
                    S.ProductType.Name))
                .ForMember(d => d.PictureUrl, options => options.MapFrom<PictureUrlResolver>());
            // Create Mapping Profile For ProductBrand => BrandResultDto
            CreateMap<ProductBrand, BrandResultDto>();
            // Create Mapping Profile For ProductType => TypeResultDto
            CreateMap<ProductType, TypeResultDto>();
        }
    }

}
