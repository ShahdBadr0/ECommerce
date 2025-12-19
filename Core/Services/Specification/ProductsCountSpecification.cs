using Domain;
using Domain.Entities;
using Shared;

namespace Services.Specification
{
    class ProductsCountSpecification : Specification<Product>
    {
        public ProductsCountSpecification(ProductsSpecificationParameters Parameters)
    : base(product =>
    (!Parameters.BrandId.HasValue || product.BrandId == Parameters.BrandId.Value)
    &&
    (!Parameters.TypeId.HasValue || product.TypeId == Parameters.TypeId.Value)
     &&
    (string.IsNullOrWhiteSpace(Parameters.Search) || product.Name.ToLower().Contains(Parameters.Search.ToLower().Trim()))
    )
        {


        }

    }
}
