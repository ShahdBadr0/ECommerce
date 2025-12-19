using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Domain.Exceptions;
using Services.Abstraction;
using Services.Specification;
using Shared;
using Shared.DTOs;
using System;

namespace Services
{
    // primary constructor
    public class ProductService(IUnitOfWork _unitOfWork,IMapper _mapper) : IProductService
    {
        //private readonly IUnityOfWork _unitOfWork;
        //public ProductService(IUnityOfWork unitOfWork)
        //{
        //    _unitOfWork = unitOfWork;
        //}
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync()  
        {
            // 1. Retriving all prpducts => unitofwork
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();

            // 2. mapping to productresultdto => auto mapper
            var brandResult = _mapper.Map<IEnumerable<BrandResultDto>>(brands);
            // 3. return product
            return brandResult;
        }

        public async Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductsSpecificationParameters Parameters)
        {
            // 1. Retriving all prpducts => unitofwork
            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync( new ProductWithBrandAndTypeSpecifications(Parameters));
            var TotalCount  = await _unitOfWork.GetRepository<Product, int>().CountAsync(new  ProductsCountSpecification (Parameters));
          
            // 2. mapping to productresultdto => auto mapper
            var productResult=_mapper.Map<IEnumerable<ProductResultDto>>(products);

            var Result = new PaginatedResult<ProductResultDto>(
               productResult.Count(),
               Parameters.PageIndex,
               TotalCount,
               productResult   // دا ال  IEnumerable بتاعي في التيبل الجديد 
               );
            // 3. return product
            return Result;
        }

        public async Task<IEnumerable<TypeResultDto>> GetAllTypesAsync()
        {
            // 1. Retriving all prpducts => unitofwork
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();

            // 2. mapping to productresultdto => auto mapper
            var typeResult = _mapper.Map<IEnumerable<TypeResultDto>>(types);
            // 3. return product
            return typeResult;
        }

        public async Task<ProductResultDto> GetProductByIdAsync(int id)
        {
            // 1. Retriving all prpducts => unitofwork
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(new ProductWithBrandAndTypeSpecifications(id));

            // 2. mapping to productresultdto => auto mapper
           // var productResult = _mapper.Map<ProductResultDto>(product);
            // 3. return product
           // return productResult;

            return product is null ? throw new ProductNotFoundException(id) : _mapper.Map<ProductResultDto>(product);
        }
    }
}
