using Domain;
using Domain.Entities;
using Shared;

namespace Services.Specification
{
    public class ProductWithBrandAndTypeSpecifications : Specification<Product>
    {
        // This CTOR Will Be Used For Creating An Object, That Will Be Use To Get Product By Id
        // use to retrive product by id [where [id] , include [brand - type]]
        public ProductWithBrandAndTypeSpecifications(int id) : base(P => P.Id == id)
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);
        }
        
        // This CTOR Will Be Used For Creating An Object, That Will Be Use To Get ALL Products
        // use to retrive all products [include [brands - types]]
        public ProductWithBrandAndTypeSpecifications(ProductsSpecificationParameters Parameters)
            : base(product =>
            (!Parameters.BrandId.HasValue || product.BrandId == Parameters.BrandId.Value)
            &&
            (!Parameters.TypeId.HasValue || product.TypeId == Parameters.TypeId.Value)
            &&
            (string.IsNullOrWhiteSpace(Parameters.Search)|| product.Name.ToLower().Contains(Parameters.Search.ToLower().Trim()))
            )
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);

            if (Parameters.Sort is not null)
            {
                // sorting
                switch (Parameters.Sort)
                {
                    case ProductSortOptions.PriceAsc:
                        SetOrderBy(P => P.Price);
                        break;
                    case ProductSortOptions.PriceDesc:
                        SetOrderByDescending(P => P.Price);
                        break;
                    case ProductSortOptions.NameDesc:
                        SetOrderByDescending(P => P.Name);
                        break;
                    default:
                        SetOrderBy(P => P.Name);
                        break;


                }

            }

            ApplyPagination(Parameters.PageIndex, Parameters.PageSize);
        }
    }
}
