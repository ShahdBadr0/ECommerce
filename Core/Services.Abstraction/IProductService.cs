using Shared;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction
{
    public interface IProductService
    {
        //GetAllProducts
        public Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductsSpecificationParameters Parameters);
        //GetAllBrands
        public Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();

        //GetAllTypes
        public Task<IEnumerable<TypeResultDto>> GetAllTypesAsync();

        //GetProductById
        public Task<ProductResultDto> GetProductByIdAsync(int id);
    }
}
