using Microsoft.AspNetCore.Mvc;
using Services.Abstraction;
using Shared;
using Shared.DTOs;
using Shared.ErrorModels;
using System.Net;
namespace Presentaion
{
    [ApiController]
    [Route("[controller]")]

    public class ProductsController(IServiceManager _serviceManager) : ControllerBase
    {
        #region GetAllProducts
        [RadisCache]
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<ProductResultDto>>> GetAllProducts([FromQuery]ProductsSpecificationParameters Parameters)
        {
            // parameters ==> BrandId , TypeId , Sort , PageSize , PageIndex
            var products = await _serviceManager.ProductService.GetAllProductsAsync(Parameters);

            return Ok(products);
        }

        #endregion

        #region GetAllBrands

        [HttpGet("Brands")]

        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBrands()
        {
            var brands = await _serviceManager.ProductService.GetAllBrandsAsync();
            return Ok(brands);
        }

        #endregion

        #region GetAllTypes

        [HttpGet("Types")]
        public async Task<ActionResult<IEnumerable<TypeResultDto>>> GetAllTypes()
        {
            var types = await _serviceManager.ProductService.GetAllTypesAsync();
            return Ok(types);
        }
        #endregion

        #region GetProductById
        [ProducesResponseType(typeof(ErrorDetails),(int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(ErrorDetails),(int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType(typeof(ValidationErrorResponse),(int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ProductResultDto),(int)HttpStatusCode.OK)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResultDto>> GetProduct(int id)
        {
            var product = await _serviceManager.ProductService.GetProductByIdAsync(id);

            return Ok(product);
        }
        #endregion


    }
}
